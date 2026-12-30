using System.Data;
using MySqlConnector;
using ENC.API.Data;
using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Repositories.Master
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MaterialRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public async Task<StoredProcedureResult<int>> InsertAsync(int userId, string materialName, string? remark, string? category, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_Material_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_MaterialName", MySqlDbType.VarChar, 200) { Value = materialName });
            command.Parameters.Add(new MySqlParameter("p_Remark", MySqlDbType.Text) { Value = (object?)remark ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_Category", MySqlDbType.VarChar, 100) { Value = (object?)category ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_IsActive", MySqlDbType.Bool) { Value = isActive });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var materialId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = materialId > 0,
                    Message = materialId > 0 ? "Material created successfully." : "Failed to create material.",
                    Data = materialId
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50003))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex),
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> UpdateAsync(int materialId, int userId, string materialName, string? remark, string? category, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_Material_Update", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_MaterialID", MySqlDbType.Int32) { Value = materialId });
            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_MaterialName", MySqlDbType.VarChar, 200) { Value = materialName });
            command.Parameters.Add(new MySqlParameter("p_Remark", MySqlDbType.Text) { Value = (object?)remark ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_Category", MySqlDbType.VarChar, 100) { Value = (object?)category ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_IsActive", MySqlDbType.Bool) { Value = isActive });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var updatedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = updatedId > 0,
                    Message = updatedId > 0 ? "Material updated successfully." : "Material not found or access denied.",
                    Data = updatedId
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50004))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex),
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> DeleteAsync(int materialId, int userId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_Material_Delete", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_MaterialID", MySqlDbType.Int32) { Value = materialId });
            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var deletedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = deletedId > 0,
                    Message = deletedId > 0 ? "Material deleted successfully." : "Material not found or access denied.",
                    Data = deletedId
                };
            }
            catch (MySqlException ex) when (EncDbErrors.HasCode(ex, 50005))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Material is already in use and cannot be deleted.",
                    Data = 0
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50004))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex),
                    Data = 0
                };
            }
        }

        public async Task<IEnumerable<Material>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_Material_SelectAll_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var materials = new List<Material>();

            while (await reader.ReadAsync(cancellationToken))
            {
                materials.Add(new Material
                {
                    MaterialID = reader.GetInt32(reader.GetOrdinal("MaterialID")),
                    MaterialName = reader.GetString(reader.GetOrdinal("MaterialName")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Remark")) ? null : reader.GetString(reader.GetOrdinal("Remark")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalCount")))
                });
            }

            return materials;
        }

        public async Task<IEnumerable<Material>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_Material_Search_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SearchText", MySqlDbType.VarChar, 200) { Value = searchText ?? string.Empty });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var materials = new List<Material>();

            while (await reader.ReadAsync(cancellationToken))
            {
                materials.Add(new Material
                {
                    MaterialID = reader.GetInt32(reader.GetOrdinal("MaterialID")),
                    MaterialName = reader.GetString(reader.GetOrdinal("MaterialName")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Remark")) ? null : reader.GetString(reader.GetOrdinal("Remark")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalCount")))
                });
            }

            return materials;
        }

        public async Task<(IEnumerable<DTOs.Common.MaterialListItem> Items, int TotalCount)> SelectListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_Material_SelectList_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SearchText", MySqlDbType.VarChar, 200) { Value = (object?)searchText ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var items = new List<DTOs.Common.MaterialListItem>();
            var totalCount = 0;

            while (await reader.ReadAsync(cancellationToken))
            {
                totalCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalCount")));
                items.Add(new DTOs.Common.MaterialListItem(
                    reader.GetInt32(reader.GetOrdinal("MaterialID")),
                    reader.GetString(reader.GetOrdinal("MaterialName"))
                ));
            }

            return (items, totalCount);
        }
    }
}