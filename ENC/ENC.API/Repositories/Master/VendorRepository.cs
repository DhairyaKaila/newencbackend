using System.Data;
using Microsoft.Data.SqlClient;
using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Master;
using ENC.API.DTOs.Common;

namespace ENC.API.Repositories.Master
{
    public class VendorRepository : IVendorRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public VendorRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public async Task<StoredProcedureResult<int>> InsertAsync(int userId, string vendorName, string contactPerson, string contactNumber, string email, string address, string city, string state, string pincode, string gstNumber, string panNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Vendor_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@VendorName", SqlDbType.NVarChar, 200) { Value = vendorName });
            command.Parameters.Add(new SqlParameter("@ContactPerson", SqlDbType.NVarChar, 100) { Value = contactPerson });
            command.Parameters.Add(new SqlParameter("@ContactNumber", SqlDbType.NVarChar, 20) { Value = contactNumber });
            command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email });
            command.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, -1) { Value = address });
            command.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 100) { Value = city });
            command.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 100) { Value = state });
            command.Parameters.Add(new SqlParameter("@Pincode", SqlDbType.NVarChar, 10) { Value = pincode });
            command.Parameters.Add(new SqlParameter("@GSTNumber", SqlDbType.NVarChar, 15) { Value = gstNumber });
            command.Parameters.Add(new SqlParameter("@PANNumber", SqlDbType.NVarChar, 20) { Value = panNumber });
            command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive });
            command.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 4000) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var vendorId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = vendorId > 0,
                    Message = vendorId > 0 ? "Vendor created successfully." : "Failed to create vendor.",
                    Data = vendorId
                };
            }
            catch (SqlException ex) when (ex.Number == 50025)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Duplicate GST number or unique value.",
                    Data = 0
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50023)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> UpdateAsync(int vendorId, int userId, string vendorName, string contactPerson, string contactNumber, string email, string address, string city, string state, string pincode, string gstNumber, string panNumber, string? remarks, bool isActive, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Vendor_Update", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@VendorID", SqlDbType.Int) { Value = vendorId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@VendorName", SqlDbType.NVarChar, 200) { Value = vendorName });
            command.Parameters.Add(new SqlParameter("@ContactPerson", SqlDbType.NVarChar, 100) { Value = contactPerson });
            command.Parameters.Add(new SqlParameter("@ContactNumber", SqlDbType.NVarChar, 20) { Value = contactNumber });
            command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = email });
            command.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, -1) { Value = address });
            command.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 100) { Value = city });
            command.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 100) { Value = state });
            command.Parameters.Add(new SqlParameter("@Pincode", SqlDbType.NVarChar, 10) { Value = pincode });
            command.Parameters.Add(new SqlParameter("@GSTNumber", SqlDbType.NVarChar, 15) { Value = gstNumber });
            command.Parameters.Add(new SqlParameter("@PANNumber", SqlDbType.NVarChar, 20) { Value = panNumber });
            command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive });
            command.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 4000) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var updatedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = updatedId > 0,
                    Message = updatedId > 0 ? "Vendor updated successfully." : "Vendor not found or access denied.",
                    Data = updatedId
                };
            }
            catch (SqlException ex) when (ex.Number == 50025)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Duplicate GST number or unique value.",
                    Data = 0
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50024)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<StoredProcedureResult<int>> DeleteAsync(int vendorId, int userId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Vendor_Delete", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@VendorID", SqlDbType.Int) { Value = vendorId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var deletedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = deletedId > 0,
                    Message = deletedId > 0 ? "Vendor deleted successfully." : "Vendor not found or access denied.",
                    Data = deletedId
                };
            }
            catch (SqlException ex) when (ex.Number == 50026)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Vendor is in use and cannot be deleted.",
                    Data = 0
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50024)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<IEnumerable<Vendor>> SelectAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Vendor_SelectAll_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var vendors = new List<Vendor>();

            while (await reader.ReadAsync(cancellationToken))
            {
                vendors.Add(new Vendor
                {
                    VendorID = reader.GetInt32(reader.GetOrdinal("VendorID")),
                    VendorName = reader.GetString(reader.GetOrdinal("VendorName")),
                    Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                    City = reader.IsDBNull(reader.GetOrdinal("City")) ? null : reader.GetString(reader.GetOrdinal("City")),
                    State = reader.IsDBNull(reader.GetOrdinal("State")) ? null : reader.GetString(reader.GetOrdinal("State")),
                    Pincode = reader.IsDBNull(reader.GetOrdinal("Pincode")) ? null : reader.GetString(reader.GetOrdinal("Pincode")),
                    GSTNumber = reader.IsDBNull(reader.GetOrdinal("GSTNumber")) ? null : reader.GetString(reader.GetOrdinal("GSTNumber")),
                    PANNumber = reader.IsDBNull(reader.GetOrdinal("PANNumber")) ? null : reader.GetString(reader.GetOrdinal("PANNumber")),
                    ContactPerson = reader.IsDBNull(reader.GetOrdinal("ContactPerson")) ? null : reader.GetString(reader.GetOrdinal("ContactPerson")),
                    ContactNumber = reader.IsDBNull(reader.GetOrdinal("ContactNumber")) ? null : reader.GetString(reader.GetOrdinal("ContactNumber")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
                });
            }

            return vendors;
        }

        public async Task<IEnumerable<Vendor>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Vendor_Search_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 200) { Value = searchText ?? string.Empty });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var vendors = new List<Vendor>();

            while (await reader.ReadAsync(cancellationToken))
            {
                vendors.Add(new Vendor
                {
                    VendorID = reader.GetInt32(reader.GetOrdinal("VendorID")),
                    VendorName = reader.GetString(reader.GetOrdinal("VendorName")),
                    Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                    City = reader.IsDBNull(reader.GetOrdinal("City")) ? null : reader.GetString(reader.GetOrdinal("City")),
                    State = reader.IsDBNull(reader.GetOrdinal("State")) ? null : reader.GetString(reader.GetOrdinal("State")),
                    Pincode = reader.IsDBNull(reader.GetOrdinal("Pincode")) ? null : reader.GetString(reader.GetOrdinal("Pincode")),
                    GSTNumber = reader.IsDBNull(reader.GetOrdinal("GSTNumber")) ? null : reader.GetString(reader.GetOrdinal("GSTNumber")),
                    PANNumber = reader.IsDBNull(reader.GetOrdinal("PANNumber")) ? null : reader.GetString(reader.GetOrdinal("PANNumber")),
                    ContactPerson = reader.IsDBNull(reader.GetOrdinal("ContactPerson")) ? null : reader.GetString(reader.GetOrdinal("ContactPerson")),
                    ContactNumber = reader.IsDBNull(reader.GetOrdinal("ContactNumber")) ? null : reader.GetString(reader.GetOrdinal("ContactNumber")),
                    Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                    Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks")),
                    IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ? null : reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
                });
            }

            return vendors;
        }

        public async Task<(IEnumerable<DTOs.Common.VendorListItem> Items, int TotalCount)> SelectListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_MST_Vendor_SelectList_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 200) { Value = (object?)searchText ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var items = new List<DTOs.Common.VendorListItem>();
            var totalCount = 0;

            while (await reader.ReadAsync(cancellationToken))
            {
                totalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"));
                items.Add(new DTOs.Common.VendorListItem(
                    reader.GetInt32(reader.GetOrdinal("VendorID")),
                    reader.GetString(reader.GetOrdinal("VendorName"))
                ));
            }

            return (items, totalCount);
        }
    }
}