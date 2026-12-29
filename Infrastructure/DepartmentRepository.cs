using UniversityManagmentSystem.Application.IRepositories;
using Microsoft.Data.SqlClient;
using UniversityManagmentSystem.Domain.Entities;
using UniversityManagmentSystem.Application;
using System.Data;
namespace UniversityManagmentSystem.Infrastructure;
    public sealed class DepartmentRepository:IDepartmentRepository
    {
        private readonly string _connectionString;
        public DepartmentRepository(IConfiguration configuration)
    {
        _connectionString=configuration.GetConnectionString("DefaultConnection")??
        throw new InvalidOperationException("connection missing");
    }
    public async Task<Department?> CreateNewDepartment(Department department, CancellationToken cancellationToken)
    {
        const string sql="""
        INSERT INTO Departments(DepartmentName,DepartmentDescription)
        OUTPUT INSERTED.DepartmentId
        VALUES(@DepartmentName,@DepartmentDescription);
        """;
        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);

        command.Parameters.Add("@DepartmentName",SqlDbType.NVarChar,50).Value=department.DepartmentName;
        command.Parameters.Add("@DepartmentDescription",SqlDbType.NVarChar,100).Value=department.DepartmentDescription;
        
        var scalar=await command.ExecuteScalarAsync(cancellationToken);
        if(scalar is null or DBNull)
        return null;

        var generatedId=Convert.ToInt32(scalar);
        return Department.Create(
            generatedId,
            department.DepartmentName,
            department.DepartmentDescription
        );
    }
    public async Task<IReadOnlyCollection<Department>> GetAll(CancellationToken cancellationToken)
    {
        var departments=new List<Department>();
        const string sql="""
        SELECT * FROM Departments;
        """;
        await using var con= new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        await using var reader=await command.ExecuteReaderAsync(cancellationToken);
        while(await reader.ReadAsync(cancellationToken))
        {
            departments.Add(MapDepartment(reader));
        }
        return departments;        
    }
    public async Task<bool> UpdateDepartment(Department department, CancellationToken cancellationToken)
    {
        const string sql="""
        UPDATE Departments
        SET DepartmentName=@DepartmentName,
            DepartmentDescription=@DepartmentDescription

            WHERE DepartmentId=@id;
        """;
        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        command.Parameters.Add("@id",SqlDbType.Int).Value=department.DepartmentId;
        command.Parameters.Add("@DepartmentName",SqlDbType.NVarChar,50).Value=department.DepartmentName;
        command.Parameters.Add("@DepartmentDescription",SqlDbType.NVarChar,100).Value=department.DepartmentDescription;

        var rowsAffected=await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected>0;
    }
    public async Task<bool> Delete(int deptId,CancellationToken cancellationToken)
    {
        const string sql="""
        DELETE FROM Departments
        WHERE DepartmentId=@deptId;
        """;
        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql,con);
        command.Parameters.Add("@deptId",SqlDbType.Int).Value=deptId;
       try{
        var rowsAffected=await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected>0;
          }
        catch (SqlException ex) when(ex.Number==547)
        {
          throw new InvalidOperationException(
          $"Cannot delete department {deptId} because it still has students assigned to it.",ex);
        } 
    }
    public async Task<IReadOnlyCollection<Student>> GetAllStudents(int deptId, CancellationToken cancellationToken)
    {
        var students=new List<Student>();
        const string sql="""
        SELECT 
        s.[StudentId],
        s.[StudentName],
        s.[StudentEmail],
        s.[DateOfBirth],
        s.[CreatedAt],
        s.[DeptId]
        FROM [dbo].[Departments] d
        LEFT JOIN [dbo].[Students] s ON s.[DeptId]=d.[DepartmentId]
        WHERE d.[DepartmentId]=@DeptId;
        """;
        await using var con=new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        command.Parameters.Add("@DeptId",SqlDbType.Int).Value=deptId;
        await using var reader=await command.ExecuteReaderAsync(cancellationToken);
        int studentIdOrdinal=reader.GetOrdinal("StudentId");
        while (await reader.ReadAsync(cancellationToken))
        {
            if (await reader.IsDBNullAsync(studentIdOrdinal, cancellationToken))
            continue;
            students.Add(StudentRepository.MapStudent(reader));
        }
        return students;
    }
    public async Task<Department?> GetDepartmentById(int Id, CancellationToken cancellationToken)
    {
        const string sql="""
        SELECT * FROM Departments WHERE DepartmentId=@DepartmentId;
        """; 
        await using var con= new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        command.Parameters.Add("@DepartmentId",SqlDbType.Int).Value=Id;

        await using var reader =await command.ExecuteReaderAsync(CommandBehavior.SingleRow,cancellationToken);
        if(!await reader.ReadAsync(cancellationToken))return null;
        return MapDepartment(reader);
        
    }
    public async Task<IReadOnlyCollection<DepartmentsAndStudentCountDTO>>GetDepartmentsAndStudentCount(CancellationToken cancellationToken)
    {
        var departments=new List<DepartmentsAndStudentCountDTO>();
        const string sql="""
        SELECT
          d.DepartmentId,
          d.DepartmentName,
          d.DepartmentDescription,
          COUNT(s.StudentId) AS StudentCount
          FROM dbo.Departments AS d
          LEFT JOIN dbo.Students AS s
          ON s.DeptId = d.DepartmentId
          GROUP BY
          d.DepartmentId,
          d.DepartmentName,
          d.DepartmentDescription
          ORDER BY
          d.DepartmentId;
        
        """;
        await using var con= new SqlConnection(_connectionString);
        await con.OpenAsync(cancellationToken);

        await using var command=new SqlCommand(sql,con);
        await using var reader=await command.ExecuteReaderAsync(cancellationToken);

        var idOrd = reader.GetOrdinal("DepartmentId");
        var nameOrd = reader.GetOrdinal("DepartmentName");
        var descOrd = reader.GetOrdinal("DepartmentDescription");
        var countOrd = reader.GetOrdinal("StudentCount");

        while (await reader.ReadAsync(cancellationToken))
       {
        departments.Add(new DepartmentsAndStudentCountDTO(
            reader.GetInt32(idOrd),
            reader.GetString(nameOrd),
            reader.IsDBNull(descOrd) ? string.Empty : reader.GetString(descOrd),
            reader.GetInt32(countOrd)
        ));
       }

    return departments;
    }

    public static Department MapDepartment(SqlDataReader reader)
    {
        int Id=reader.GetOrdinal("DepartmentId");
        int Name=reader.GetOrdinal("DepartmentName");
        int Description=reader.GetOrdinal("DepartmentDescription");
      
        return Department.Create(
            reader.GetInt32(Id),
            reader.GetString(Name),
            reader.GetString(Description)
        );
    }
    }
