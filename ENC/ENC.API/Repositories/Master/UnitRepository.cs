using System.Data;
using Microsoft.Data.SqlClient;
using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Repositories.Master
{
    public class UnitRepository : IUnitRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UnitRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public async Task<StoredProcedureResult<int>> InsertAsync(int userId, string unitName, string unitSymbol, string? description, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Unit_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@UnitName", SqlDbType.NVarChar, 50) { Value = unitName });
            command.Parameters.Add(new SqlParameter("@UnitSymbol", SqlDbType.NVarChar, 10) { Value = unitSymbol });
            command.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 200) { Value = (object?)description ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var unitId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = unitId > 0,
                    Message = unitId > 0 ? "Unit created successfully." : "Failed to create unit.",
                    Data = unitId
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50004)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> UpdateAsync(int unitId, int userId, string unitName, string unitSymbol, string? description, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Unit_Update", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UnitID", SqlDbType.Int) { Value = unitId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@UnitName", SqlDbType.NVarChar, 50) { Value = unitName });
            command.Parameters.Add(new SqlParameter("@UnitSymbol", SqlDbType.NVarChar, 10) { Value = unitSymbol });
            command.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 200) { Value = (object?)description ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var updatedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = updatedId > 0,
                    Message = updatedId > 0 ? "Unit updated successfully." : "Unit not found or access denied.",
                    Data = updatedId
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50005)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> DeleteAsync(int unitId, int userId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Unit_Delete", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UnitID", SqlDbType.Int) { Value = unitId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var deletedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = deletedId > 0,
                    Message = deletedId > 0 ? "Unit deleted successfully." : "Unit not found or access denied.",
                    Data = deletedId
                };
            }
            catch (SqlException ex) when (ex.Number == 50006)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Unit is already in use and cannot be deleted.",
                    Data = 0
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50005)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<IEnumerable<Unit>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Unit_SelectAll_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var units = new List<Unit>();

            while (await reader.ReadAsync(cancellationToken))
            {
                units.Add(new Unit
                {
                    UnitID = reader.GetInt32(reader.GetOrdinal("UnitID")),
                    UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                    UnitSymbol = reader.GetString(reader.GetOrdinal("UnitSymbol")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
                });
            }

            return units;
        }

        public async Task<IEnumerable<Unit>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Unit_Search_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 50) { Value = searchText ?? string.Empty });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var units = new List<Unit>();

            while (await reader.ReadAsync(cancellationToken))
            {
                units.Add(new Unit
                {
                    UnitID = reader.GetInt32(reader.GetOrdinal("UnitID")),
                    UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                    UnitSymbol = reader.GetString(reader.GetOrdinal("UnitSymbol")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
                });
            }

            return units;
        }

        public async Task<(IEnumerable<DTOs.Common.UnitListItem> Items, int TotalCount)> SelectListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Unit_SelectList_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 50) { Value = (object?)searchText ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var items = new List<DTOs.Common.UnitListItem>();
            var totalCount = 0;

            while (await reader.ReadAsync(cancellationToken))
            {
                totalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"));
                items.Add(new DTOs.Common.UnitListItem(
                    reader.GetInt32(reader.GetOrdinal("UnitID")),
                    reader.GetString(reader.GetOrdinal("UnitName")),
                    reader.GetString(reader.GetOrdinal("UnitSymbol"))
                ));
            }

            return (items, totalCount);
        }
    }
}