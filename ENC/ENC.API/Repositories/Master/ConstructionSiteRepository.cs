using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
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
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_ConstructionSite_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SiteName", SqlDbType.NVarChar, 200) { Value = siteName });
            command.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, -1) { Value = address });
            command.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 100) { Value = city });
            command.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 100) { Value = state });
            command.Parameters.Add(new SqlParameter("@Pincode", SqlDbType.NVarChar, -1) { Value = pincode });
            command.Parameters.Add(new SqlParameter("@ContactPerson", SqlDbType.NVarChar, 100) { Value = contactPerson });
            command.Parameters.Add(new SqlParameter("@ContactNumber", SqlDbType.NVarChar, 20) { Value = contactNumber });
            command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive });
            command.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 4000) { Value = (object?)remarks ?? DBNull.Value });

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
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50012)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> UpdateAsync(int siteId, int userId, string siteName, string address, string city, string state, string pincode, string contactPerson, string contactNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_ConstructionSite_Update", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@SiteID", SqlDbType.Int) { Value = siteId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SiteName", SqlDbType.NVarChar, 200) { Value = siteName });
            command.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, -1) { Value = address });
            command.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 100) { Value = city });
            command.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 100) { Value = state });
            command.Parameters.Add(new SqlParameter("@Pincode", SqlDbType.NVarChar, -1) { Value = pincode });
            command.Parameters.Add(new SqlParameter("@ContactPerson", SqlDbType.NVarChar, 100) { Value = contactPerson });
            command.Parameters.Add(new SqlParameter("@ContactNumber", SqlDbType.NVarChar, 20) { Value = contactNumber });
            command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive });
            command.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 4000) { Value = (object?)remarks ?? DBNull.Value });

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
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50012)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> DeleteAsync(int siteId, int userId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_ConstructionSite_Delete", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@SiteID", SqlDbType.Int) { Value = siteId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });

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
            catch (SqlException ex) when (ex.Number == 50011)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Site is already in use and cannot be deleted.",
                    Data = 0
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50010)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<IEnumerable<ConstructionSite>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_ConstructionSite_SelectAll_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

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
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_ConstructionSite_Search_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 200) { Value = searchText ?? string.Empty });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var sites = new List<ConstructionSite>();

            while (await reader.ReadAsync(cancellationToken))
            {
                sites.Add(MapConstructionSite(reader));
            }

            return sites;
        }

        private static ConstructionSite MapConstructionSite(SqlDataReader reader)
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
                TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
            };
        }
    }
}