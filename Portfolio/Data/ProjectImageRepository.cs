using Npgsql;
using Portfolio.Models;

namespace Portfolio.Data;

public class ProjectImageRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ProjectImageRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    private static ProjectImage ReadProjectImage(NpgsqlDataReader reader)
    {
        return new ProjectImage
        {
            ProjectId = reader.GetInt64(0),
            ImageUrl = reader.GetString(1)
        };
    }

    // READ: All images
    public async Task<List<ProjectImage>> GetAllAsync()
    {
        const string sql = "SELECT project_id, image_url FROM portfolio.project_image ORDER BY project_id, image_url;";
        var images = new List<ProjectImage>();

        await using var command = _dataSource.CreateCommand(sql);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            images.Add(ReadProjectImage(reader));
        }
        return images;
    }

    // READ: All images for one project
    public async Task<List<ProjectImage>> GetByProjectIdAsync(long projectId)
    {
        const string sql = "SELECT project_id, image_url FROM portfolio.project_image " +
                           "WHERE project_id = @project_id ORDER BY image_url;";
        var images = new List<ProjectImage>();

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("project_id", projectId);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            images.Add(ReadProjectImage(reader));
        }
        return images;
    }

    // READ: One specific image by composite key
    public async Task<ProjectImage?> GetOneAsync(long projectId, string imageUrl)
    {
        const string sql = "SELECT project_id, image_url FROM portfolio.project_image " +
                           "WHERE project_id = @project_id AND image_url = @image_url;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("project_id", projectId);
        command.Parameters.AddWithValue("image_url", imageUrl);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadProjectImage(reader) : null;
    }

    // ADD: Insert one image
    public async Task AddAsync(ProjectImage image)
    {
        const string sql = "INSERT INTO portfolio.project_image (project_id, image_url) VALUES (@project_id, @image_url);";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("project_id", image.ProjectId);
        command.Parameters.AddWithValue("image_url", image.ImageUrl);
        await command.ExecuteNonQueryAsync();
    }

    // EDIT: Update one image URL
    public async Task UpdateAsync(long projectId, string oldImageUrl, string newImageUrl)
    {
        const string sql = "UPDATE portfolio.project_image SET image_url = @new_image_url " +
                           "WHERE project_id = @project_id AND image_url = @old_image_url;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("new_image_url", newImageUrl);
        command.Parameters.AddWithValue("project_id", projectId);
        command.Parameters.AddWithValue("old_image_url", oldImageUrl);
        await command.ExecuteNonQueryAsync();
    }

    // DELETE: Remove one image
    public async Task DeleteAsync(long projectId, string imageUrl)
    {
        const string sql = "DELETE FROM portfolio.project_image " +
                           "WHERE project_id = @project_id AND image_url = @image_url;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("project_id", projectId);
        command.Parameters.AddWithValue("image_url", imageUrl);
        await command.ExecuteNonQueryAsync();
    }
}
