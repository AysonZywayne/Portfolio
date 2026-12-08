using Portfolio.Models;
using Npgsql;

namespace Portfolio.Data;
// Every SQL statement about books lives in this one class.
public class CourseRepository
{

    private readonly NpgsqlDataSource _dataSource;
    // ASP.NET Core hands in the data source that Program.cs registered.
    public CourseRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    // Copies the current row of the reader into a Course.
    // The positions 0 to 3 match the column order in both SELECTs above.
    // Copies the current row of the reader into a Course.
    // The positions 0 to 4 match the column order in the SELECT statements.
    private static Course ReadCourse(NpgsqlDataReader reader)
    {
        return new Course
        {
            CourseId = reader.GetInt64(0),
            CourseCode = reader.GetString(1),
            CourseTitle = reader.GetString(2),
            Units = reader.GetInt32(3),
            TermTaken = reader.GetString(4)
        };
    }

    // READ: every course, sorted by course code.
    public async Task<List<Course>> GetAllAsync()
    {
        const string sql = "SELECT course_id, course_code, course_title, units, term_taken FROM portfolio.course ORDER BY course_code;";
        var courses = new List<Course>();

        // The command borrows a connection; 'await using' gives it back when the method ends.
        await using var command = _dataSource.CreateCommand(sql);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) // once for each row
        {
            courses.Add(ReadCourse(reader));
        }
        return courses;
    }

    // CREATE: insert a new course. The database chooses its course_id.
    public async Task AddAsync(Course course)
    {
        const string sql = "INSERT INTO portfolio.course (course_code, course_title, units, term_taken) " +
                           "VALUES (@course_code, @course_title, @units, @term_taken);";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("course_code", course.CourseCode);
        command.Parameters.AddWithValue("course_title", course.CourseTitle);
        command.Parameters.AddWithValue("units", course.Units);
        command.Parameters.AddWithValue("term_taken", course.TermTaken);

        await command.ExecuteNonQueryAsync(); // runs SQL that returns no rows
    }

    // READ: one course, or null when no course has that id.
    public async Task<Course?> GetByIdAsync(long id)
    {
        const string sql = "SELECT course_id, course_code, course_title, units, term_taken " +
                           "FROM portfolio.course WHERE course_id = @id;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("id", id); // @id in the SQL receives this value
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadCourse(reader) : null;
    }
    // UPDATE: change every column of one course.
    public async Task UpdateAsync(Course course)
    {
        const string sql = "UPDATE portfolio.course " +
                           "SET course_code = @course_code, course_title = @course_title, " +
                           "units = @units, term_taken = @term_taken " +
                           "WHERE course_id = @id;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("course_code", course.CourseCode);
        command.Parameters.AddWithValue("course_title", course.CourseTitle);
        command.Parameters.AddWithValue("units", course.Units);
        command.Parameters.AddWithValue("term_taken", course.TermTaken);
        command.Parameters.AddWithValue("id", course.CourseId);

        await command.ExecuteNonQueryAsync();
    }

    // DELETE: remove one course.
    public async Task DeleteAsync(long id)
    {
        const string sql = "DELETE FROM portfolio.course WHERE course_id = @id;";

        await using var command = _dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync();
    }

}

