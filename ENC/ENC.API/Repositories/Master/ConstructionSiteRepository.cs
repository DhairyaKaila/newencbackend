using System.Data;
using MySqlConnector;
using Dapper;
using ENC.API.Data;
using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Repositories.Master
{
    public class ConstructionSiteRepository : IConstructionSiteRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ConstructionSiteRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public async Task<StoredProcedureResult<int>> InsertAsync(int userId, string siteName, string address, string city, string state, string pincode, string contactPerson, string contactNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_ConstructionSite_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteName", MySqlDbType.VarChar, 200) { Value = siteName });
            command.Parameters.Add(new MySqlParameter("p_Address", MySqlDbType.Text) { Value = address });
            command.Parameters.Add(new MySqlParameter("p_City", MySqlDbType.VarChar, 100) { Value = city });
            command.Parameters.Add(new MySqlParameter("p_State", MySqlDbType.VarChar, 100) { Value = state });
            command.Parameters.Add(new MySqlParameter("p_Pincode", MySqlDbType.Text) { Value = pincode });
            command.Parameters.Add(new MySqlParameter("p_ContactPerson", MySqlDbType.VarChar, 100) { Value = contactPerson });
            command.Parameters.Add(new MySqlParameter("p_ContactNumber", MySqlDbType.VarChar, 20) { Value = contactNumber });
            command.Parameters.Add(new MySqlParameter("p_IsActive", MySqlDbType.Bool) { Value = isActive });
            command.Parameters.Add(new MySqlParameter("p_Remarks", MySqlDbType.VarChar, 4000) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var siteId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = siteId > 0,
                    Message = siteId > 0 ? "Site created successfully." : "Failed to create site.",
                    Data = siteId
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50012))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex),
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> UpdateAsync(int siteId, int userId, string siteName, string address, string city, string state, string pincode, string contactPerson, string contactNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_ConstructionSite_Update", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteName", MySqlDbType.VarChar, 200) { Value = siteName });
            command.Parameters.Add(new MySqlParameter("p_Address", MySqlDbType.Text) { Value = address });
            command.Parameters.Add(new MySqlParameter("p_City", MySqlDbType.VarChar, 100) { Value = city });
            command.Parameters.Add(new MySqlParameter("p_State", MySqlDbType.VarChar, 100) { Value = state });
            command.Parameters.Add(new MySqlParameter("p_Pincode", MySqlDbType.Text) { Value = pincode });
            command.Parameters.Add(new MySqlParameter("p_ContactPerson", MySqlDbType.VarChar, 100) { Value = contactPerson });
            command.Parameters.Add(new MySqlParameter("p_ContactNumber", MySqlDbType.VarChar, 20) { Value = contactNumber });
            command.Parameters.Add(new MySqlParameter("p_IsActive", MySqlDbType.Bool) { Value = isActive });
            command.Parameters.Add(new MySqlParameter("p_Remarks", MySqlDbType.VarChar, 4000) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var updatedSiteId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = updatedSiteId > 0,
                    Message = updatedSiteId > 0 ? "Site updated successfully." : "Site not found or access denied.",
                    Data = updatedSiteId
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50012))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex),
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> DeleteAsync(int siteId, int userId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_ConstructionSite_Delete", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var deletedSiteId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = deletedSiteId > 0,
                    Message = deletedSiteId > 0 ? "Site deleted successfully." : "Site not found or access denied.",
                    Data = deletedSiteId
                };
            }
            catch (MySqlException ex) when (EncDbErrors.HasCode(ex, 50011))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Site is already in use and cannot be deleted.",
                    Data = 0
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50010))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex),
                    Data = 0
                };
            }
        }

        public async Task<IEnumerable<ConstructionSite>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_ConstructionSite_SelectAll_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var sites = new List<ConstructionSite>();

            while (await reader.ReadAsync(cancellationToken))
            {
                sites.Add(MapConstructionSite(reader));
            }

            return sites;
        }

        public async Task<IEnumerable<ConstructionSite>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_MST_ConstructionSite_Search_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SearchText", MySqlDbType.VarChar, 200) { Value = searchText ?? string.Empty });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var sites = new List<ConstructionSite>();

            while (await reader.ReadAsync(cancellationToken))
            {
                sites.Add(MapConstructionSite(reader));
            }

            return sites;
        }

        private static ConstructionSite MapConstructionSite(MySqlDataReader reader)
        {
            return new ConstructionSite
            {
                SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                City = reader.IsDBNull(reader.GetOrdinal("City")) ? null : reader.GetString(reader.GetOrdinal("City")),
                State = reader.IsDBNull(reader.GetOrdinal("State")) ? null : reader.GetString(reader.GetOrdinal("State")),
                Pincode = reader.IsDBNull(reader.GetOrdinal("Pincode")) ? null : reader.GetString(reader.GetOrdinal("Pincode")),
                ContactPerson = reader.IsDBNull(reader.GetOrdinal("ContactPerson")) ? null : reader.GetString(reader.GetOrdinal("ContactPerson")),
                ContactNumber = reader.IsDBNull(reader.GetOrdinal("ContactNumber")) ? null : reader.GetString(reader.GetOrdinal("ContactNumber")),
                Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks")),
                IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                TotalCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalCount")))
            };
        }
    }
}