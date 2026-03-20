using Dapper;
using Npgsql;
using System.Data;

namespace AcademyPortal.Services
{
    public interface ISqlService
    {
        Task<DataTable> GetData(string query, List<NpgsqlParameter> parameters);
        Task<int> ExecuteCommand(string query, List<NpgsqlParameter> parameters);
        Task<T?> GetValueAsync<T>(string query, List<NpgsqlParameter> parameters);
        Task<IEnumerable<T>> GetDapperData<T>(string query, object? parameters = null);
    }

    public class SqlService(NpgsqlDataSource dataSource) : ISqlService
    {
        private readonly NpgsqlDataSource _dataSource = dataSource;

        public async Task<DataTable> GetData(string query, List<NpgsqlParameter> parameters)
        {
            using var conn = await _dataSource.OpenConnectionAsync();

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddRange(parameters.ToArray());
            using var reader = await cmd.ExecuteReaderAsync();

            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public async Task<IEnumerable<T>> GetDapperData<T>(
            string query,
            object? parameters = null)
        {
            using var conn = await _dataSource.OpenConnectionAsync();

            return await conn.QueryAsync<T>(query, parameters);
        }

        public async Task<T?> GetValueAsync<T>(string query, List<NpgsqlParameter> parameters)
        {
            using var conn = await _dataSource.OpenConnectionAsync();

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddRange(parameters.ToArray());

            object? result = await cmd.ExecuteScalarAsync();
            if (result is DBNull || result is null) return default;

            return (T)Convert.ChangeType(result, typeof(T));
        }

        public async Task<int> ExecuteCommand(string query, List<NpgsqlParameter> parameters)
        {
            using var conn = await _dataSource.OpenConnectionAsync();

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddRange(parameters.ToArray());

            return await cmd.ExecuteNonQueryAsync();
        }
    }
}
