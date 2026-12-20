using UniversityManagmentSystem.Application.IRepositories;
using UniversityManagmentSystem.Domain.Entities;
using Microsoft.Data.SqlClient;
using System.Data;
namespace UniversityManagmentSystem.Infrastructure;
    public sealed class StudentRepository:IStudentRepository
    {
        private readonly string _connectionString;
        public StudentRepository(IConfiguration configuration)
    {
        _connectionString=configuration.GetConnectionString("DefaultConnection")??
        throw new InvalidOperationException("connection missing");
    }

    public async Task<Student?>CreateStudent(Student student, CancellationToken cancellationToken)
    {

        const string sql="""
        INSERT INTO Students(StudentName,StudentEmail,
        DateOfBirth,CreatedAt,DeptId) 
        OUTPUT INSERTED.StudentId 
        VALUES (@StudentName,@StudentEmail,@DateOfBirth,
               @CreatedAt,@DeptId);
        """;
        await using var connection=new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql, connection);

        command.Parameters.Add("@StudentName",SqlDbType.NVarChar,50).Value=student.StudentName;
        command.Parameters.Add("@StudentEmail",SqlDbType.NVarChar,50).Value=student.StudentEmail;
        command.Parameters.Add("@DateOfBirth",SqlDbType.Date).Value=student.StudentDateOfBirth;
        command.Parameters.Add("@CreatedAt",SqlDbType.DateTime).Value=student.StudentCreatedAt;
        command.Parameters.Add("@DeptId",SqlDbType.Int).Value=student.DepartmentId;

        var scalar=await command.ExecuteScalarAsync(cancellationToken);
        if(scalar is null or DBNull)
        return null;

        var generatedId=Convert.ToInt32(scalar);

         return Student.Create
        (
            generatedId,
            student.StudentName,
            student.StudentEmail,
            student.StudentDateOfBirth,
            student.StudentCreatedAt,
            student.DepartmentId
        );
    }

    public async Task<IReadOnlyCollection<Student>> GetAll(CancellationToken cancellationToken)
    {
      var students=new List<Student>();
       //1. prepare the sql command
        const string sql="""
        SELECT * FROM Students;
        """;
        //2. initiate a connection with the database
        await using var connection=new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        //3. passing method parameters 
        await using var command=new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while(await reader.ReadAsync(cancellationToken))
        {
            students.Add(MapStudent(reader));
        }
        return students;
    }
    public async Task<Student?> GetStudent(int id, CancellationToken cancellationToken)
    {
        //1. prepare the sql command
        const string sql="""
        SELECT * FROM Students WHERE StudentId=@StudentId;
        """;
        //2. initiate a connection with the database
        await using var connection=new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        //3. passing method parameters 
        await using var command=new SqlCommand(sql, connection);
        command.Parameters.Add("@StudentId", System.Data.SqlDbType.Int).Value=id;
        //4. initiating reader 
        await using var reader=await command.ExecuteReaderAsync(System.Data.CommandBehavior.SingleRow,cancellationToken);
        if(!await reader.ReadAsync(cancellationToken)) return null;
        return MapStudent(reader);
    }
  
  public async Task<bool> UpdateStudent(Student student, CancellationToken cancellationToken)
    {
        const string sql="""
        UPDATE Students
        SET StudentName = @StudentName,
            StudentEmail = @StudentEmail,
            DateOfBirth = @DateOfBirth,
            CreatedAt = @CreatedAt,
            DeptId = @DeptId
        WHERE StudentId = @id;
        """;
        await using var connection=new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = student.StudentId;
        command.Parameters.Add("@StudentName", SqlDbType.NVarChar, 50).Value = student.StudentName;
        command.Parameters.Add("@StudentEmail", SqlDbType.NVarChar, 50).Value = student.StudentEmail;
        command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = student.StudentDateOfBirth.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = student.StudentCreatedAt;
        command.Parameters.Add("@DeptId", SqlDbType.Int).Value = student.DepartmentId;

        var rowsAffected=await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected>0;
    }
   
   public async Task<bool> DeleteStudent(int id, CancellationToken cancellationToken)
    {
         const string sql="""
        DELETE * FROM Students WHERE StudentId=@id;
        """;
        await using var connection=new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,connection);
        command.Parameters.Add("@id",System.Data.SqlDbType.Int).Value=id;

        await using var reader=await command.ExecuteReaderAsync(System.Data.CommandBehavior.SingleRow,cancellationToken);
       if(!await reader.ReadAsync(cancellationToken))return false;
        else return true;
    }
    //helper method to create a new object from returned record
        public static Student MapStudent(SqlDataReader reader)
    {
        int Id=reader.GetOrdinal("StudentId");
        int Name=reader.GetOrdinal("StudentName");
        int Email=reader.GetOrdinal("StudentEmail");
        int Birth=reader.GetOrdinal("DateOfBirth");
        int CreatedAt=reader.GetOrdinal("CreatedAt");
        int Dept=reader.GetOrdinal("DeptId");

        return Student.Create
        (
            reader.GetInt32(Id),
            reader.GetString(Name),
            reader.GetString(Email),
            reader.GetFieldValue<DateOnly>(Birth),
            reader.GetDateTime(CreatedAt),
            reader.GetInt32(Dept)
        );
    }
    }
            
    
