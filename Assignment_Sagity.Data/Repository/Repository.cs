using Assignment_Sagity.Core.BaseModel;
using Assignment_Sagity.Core.IRepository;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Sagity.Data.Repository
{
    public class Repository<TEntity> : IRepositoryForms<TEntity> where TEntity : class
    {
        private readonly DbConnectionService _dbConnectionService;
        private IConfiguration configuration;
        public Repository(DbConnectionService dbConnectionService ,IConfiguration _configuration)
        {
            _dbConnectionService = dbConnectionService;
            configuration = _configuration;
        }

        public async Task<DataTable> ExecuteProcedureWithDatatable(string procedurename)
        {
            string _connectionString = _dbConnectionService.GetConnectionString();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(procedurename, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();

            using var adapter = new SqlDataAdapter(command);
            var dataTable = new DataTable();
            await Task.Run(() => adapter.Fill(dataTable));

            return dataTable;
        }
        public async Task<DataSet> ExecuteProcedureWithDataSetAsync(string procedureName)
        {
            string _connectionString = _dbConnectionService.GetConnectionString();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            await connection.OpenAsync();

            using var adapter = new SqlDataAdapter(command);
            var dataSet = new DataSet();

            // Fill all result sets into the DataSet
            await Task.Run(() => adapter.Fill(dataSet));

            return dataSet;
        }

        public async Task<int> ExecuteProcedureWithParametersAsync(string procedureName, Dictionary<string, object> parameters)
        {
            string _connectionString = _dbConnectionService.GetConnectionString();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Add parameters
            foreach (var param in parameters)
            {
                command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }

            await connection.OpenAsync();
            var result = await command.ExecuteNonQueryAsync();
            return result;
        }

    }
}
