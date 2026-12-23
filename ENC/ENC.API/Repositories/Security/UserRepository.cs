using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Security;

namespace ENC.API.Repositories.Security
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UserRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public async Task<int> InsertAsync(string username, string passwordHash, string fullName, string email, string mobile, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_SEC_User_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username });
            command.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash });
            command.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = fullName });
            command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email });
            command.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NVarChar, 20) { Value = mobile });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (SqlException ex) when (ex.Number == 50001 || ex.Number == 50002 || ex.Number == 50003)
            {
                // Unique constraint violations (username, email, mobile)
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        public async Task<User?> LoginAsync(string loginIdentifier, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_SEC_User_Login", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@LoginIdentifier", SqlDbType.NVarChar, 100) { Value = loginIdentifier });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                return new User
                {
                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Mobile = reader.GetString(reader.GetOrdinal("Mobile")),
                    Role = reader.GetString(reader.GetOrdinal("Role")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                };
            }

            return null;
        }

        public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_SEC_User_SelectByUsername", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                return new User
                {
                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                    Username = reader.GetString(reader.GetOrdinal("Username")),
                    FullName = reader.IsDBNull(reader.GetOrdinal("FullName")) ? string.Empty : reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? string.Empty : reader.GetString(reader.GetOrdinal("Email")),
                    Mobile = reader.IsDBNull(reader.GetOrdinal("Mobile")) ? string.Empty : reader.GetString(reader.GetOrdinal("Mobile")),
                    Role = reader.IsDBNull(reader.GetOrdinal("Role")) ? string.Empty : reader.GetString(reader.GetOrdinal("Role")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate"))
                };
            }

            return null;
        }

        public async Task<bool> AdminExistsAsync(CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            const string query = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.SEC_User WHERE Role = 'Admin' AND IsActive = 1
                ) THEN 1 ELSE 0 END";

            using var command = new SqlCommand(query, sqlConnection)
            {
                CommandType = CommandType.Text,
                CommandTimeout = 10
            };

            var result = await command.ExecuteScalarAsync(cancellationToken);
            return result is int count && count > 0;
        }
    }
}