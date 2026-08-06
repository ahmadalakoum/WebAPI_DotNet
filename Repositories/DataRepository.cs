using Dapper;
using Microsoft.Data.SqlClient;
using task2.Models;

namespace task2.Repositories;

public class DataRepository : IDataRepository
{
    private readonly IConfiguration _configuration;
    public DataRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<IEnumerable<DataItem>> GetAllAsync()
    {
        string connectionString = _configuration.GetConnectionString("DefaultConnection");

        using SqlConnection connection = new SqlConnection(connectionString);
        string sql = @"
        SELECT 
            s.student_id AS Id,
            s.first_name + ' ' + s.last_name AS Name,

            CONCAT(
                'Major: ',
                m.major_name
            ) AS Description

        FROM Students s

        JOIN Majors m
        ON s.major_id = m.major_id;
        ";

        var result = connection.QueryAsync<DataItem>(sql);
        return  await result;
    }
}