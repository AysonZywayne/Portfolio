using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    // Helper: maps one database row into a Project object
    private static Project ReadProject(NpgsqlDataReader reader)
    {
        return new Project
        {
            ProjectId = reader.GetInt64(0),
            CourseId = reader.GetInt64(1),
            Title = reader.GetString(2),
            Description = reader.GetString(3),
            VideoUrl = reader.IsDBNull(4) ? null : reader.GetString(4)
        };
    }

    // READ (List & Single)
    public async Task<List<Project>> GetAllAsync()
    {
        const string sql = "SELECT project_id, course_id, title, description, video_url " +
                           "FROM portfolio.project ORDER BY title;";
        var projects = new List<Project>();

        await using var command = _dataSource.CreateCommand(sql);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            projects.Add(ReadProject(reader));
        }
        return projects;
    }

    public async Task<Project?> GetByIdAsync(long id)
    {
        const string sql = "SELECT project_id, course_id, title, description, video_url " +
                           "FROM portfolio.project WHERE project_id = @id;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadProject(reader) : null;
    }

    // ADD (Create Project + Images in one transaction)
    public async Task AddWithImagesAsync(Project project, List<string> imageUrls)
    {
        await using var conn = await _dataSource.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            const string insertProjectSql =
                "INSERT INTO portfolio.project (course_id, title, description, video_url) " +
                "VALUES (@course_id, @title, @description, @video_url) RETURNING project_id;";

            long newProjectId;
            await using (var cmd = new NpgsqlCommand(insertProjectSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("course_id", project.CourseId);
                cmd.Parameters.AddWithValue("title", project.Title);
                cmd.Parameters.AddWithValue("description", project.Description);
                cmd.Parameters.AddWithValue("video_url", (object?)project.VideoUrl ?? DBNull.Value);
                newProjectId = (long)(await cmd.ExecuteScalarAsync())!;
            }

            const string insertImageSql =
                "INSERT INTO portfolio.project_image (project_id, image_url) VALUES (@project_id, @image_url);";

            foreach (var url in imageUrls)
            {
                await using var imgCmd = new NpgsqlCommand(insertImageSql, conn, tx);
                imgCmd.Parameters.AddWithValue("project_id", newProjectId);
                imgCmd.Parameters.AddWithValue("image_url", url);
                await imgCmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw; // Rethrow so the controller catches PostgresException (e.g. 23505)
        }
    }

    // EDIT (Update Project + Replace Images in one transaction)
    public async Task UpdateWithImagesAsync(Project project, List<string> imageUrls)
    {
        await using var conn = await _dataSource.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            const string updateSql =
                "UPDATE portfolio.project SET course_id = @course_id, title = @title, " +
                "description = @description, video_url = @video_url WHERE project_id = @id;";

            await using (var cmd = new NpgsqlCommand(updateSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("course_id", project.CourseId);
                cmd.Parameters.AddWithValue("title", project.Title);
                cmd.Parameters.AddWithValue("description", project.Description);
                cmd.Parameters.AddWithValue("video_url", (object?)project.VideoUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("id", project.ProjectId);
                await cmd.ExecuteNonQueryAsync();
            }

            // Delete existing images before re-inserting the edited list
            await using (var delCmd = new NpgsqlCommand("DELETE FROM portfolio.project_image WHERE project_id = @id;", conn, tx))
            {
                delCmd.Parameters.AddWithValue("id", project.ProjectId);
                await delCmd.ExecuteNonQueryAsync();
            }

            const string insertImageSql =
                "INSERT INTO portfolio.project_image (project_id, image_url) VALUES (@project_id, @image_url);";

            foreach (var url in imageUrls)
            {
                await using var imgCmd = new NpgsqlCommand(insertImageSql, conn, tx);
                imgCmd.Parameters.AddWithValue("project_id", project.ProjectId);
                imgCmd.Parameters.AddWithValue("image_url", url);
                await imgCmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    // DELETE (Remove Project; ON DELETE CASCADE removes its images)
    public async Task DeleteAsync(long id)
    {
        const string sql = "DELETE FROM portfolio.project WHERE project_id = @id;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync();
    }
}
