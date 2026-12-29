using System.Data;
using Microsoft.Data.SqlClient;
using UniversityManagmentSystem.Application.IRepositories;
using UniversityManagmentSystem.Domain.Entities;
namespace UniversityManagmentSystem.Infrastructure;
    public sealed class CourseRepository:ICourseRepository
    {
        private readonly string _connectionString;
    public CourseRepository(IConfiguration configuration)
    {
        _connectionString=configuration.GetConnectionString("DefaultConnection")??
        throw new InvalidOperationException("connection missing");
    }
    public async Task<Course?> CreateCourse(Course course, CancellationToken cancellationToken)
    {
        const string sql="""
        INSERT INTO Courses(CourseName,CreditHours)
        OUTPUT INSERTED.CourseCode
        VALUES(@CourseName,@CreditHours);
        """;
        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        command.Parameters.Add("@CourseName",SqlDbType.NVarChar,50).Value=course.CourseName;
        command.Parameters.Add("@CreditHours",SqlDbType.Int).Value=course.CreditHours;

        var scalar=await command.ExecuteScalarAsync(cancellationToken);
        if(scalar is null or DBNull) 
        return null;

        var generatedCourseCode=Convert.ToInt32(scalar);
        return Course.Create(
        generatedCourseCode,
        course.CourseName,
        course.CreditHours
        );
    }
    public async Task<Course?> GetCourseById(int CourseCode,CancellationToken cancellationToken)
    {
        const string sql="""
        SELECT * FROM Courses WHERE CourseCode=@CourseCode;
        """;
        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        command.Parameters.Add("@CourseCode",SqlDbType.Int).Value=CourseCode;

        await using var reader=await command.ExecuteReaderAsync(CommandBehavior.SingleRow,cancellationToken);
        if(!await reader.ReadAsync(cancellationToken)) return null;
        return MapCourse(reader);
    }
    public async Task<IReadOnlyCollection<Course>> GetAll(CancellationToken cancellationToken)
    {
        var courses=new List<Course>();
        const string sql="""
        SELECT * FROM Courses
        """;

        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        await using var reader =await command.ExecuteReaderAsync(cancellationToken);

        while(await reader.ReadAsync(cancellationToken))
        {
            courses.Add(MapCourse(reader));
        }
        return courses;
    }
    public async Task<bool> UpdateCourse(Course course, CancellationToken cancellationToken)
    {
        const string sql="""
        UPDATE Courses 
        SET CourseName=@CourseName,
        CreditHours=@CreditHours
        WHERE CourseCode=@CourseCode;
        """;
        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        command.Parameters.Add("@CourseCode", SqlDbType.Int).Value = course.CourseCode;
        command.Parameters.Add("@CourseName", SqlDbType.NVarChar,50).Value=course.CourseName;
        command.Parameters.Add("@CreditHours", SqlDbType.Int).Value=course.CreditHours;

        var rowsAffected=await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected>0;
    }
    public async Task<bool> Delete(int courseCode, CancellationToken cancellationToken)
    {
         const string sql="""
        DELETE FROM Courses WHERE CourseCode=@courseCode;
        """;
        await using var connection=new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,connection);
        command.Parameters.Add("@CourseCode",SqlDbType.Int).Value=courseCode;

        var rowsAffected=await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected>0;
    }
    public static Course MapCourse(SqlDataReader reader)
    {
        int courseCode=reader.GetOrdinal("CourseCode");
        int courseName=reader.GetOrdinal("CourseName");
        int CreditHours=reader.GetOrdinal("CreditHours");

        return Course.Create(
            reader.GetInt32(courseCode),
            reader.GetString(courseName),
            reader.GetInt32(CreditHours)
        );
    }
    }
