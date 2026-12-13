using System.Data;
using Microsoft.Data.SqlClient;
using ENC.API.Interfaces.Data;
using ENC.API.Interfaces.Repositories;
using ENC.API.Models.Operations;
using ENC.API.DTOs.Common;

namespace ENC.API.Repositories.Operations
{
    public class MaterialReceiptRepository : IMaterialReceiptRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MaterialReceiptRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public async Task<MaterialReceiptInsertResult> InsertAsync(int userId, string receiptNumber, DateOnly receiptDate, int siteId, int vendorId, int materialId, int unitId, decimal quantity, decimal rate, decimal gst, string? invoiceNumber, DateOnly? invoiceDate, string vehicleNumber, string receivedByPerson, string challanNumber, DateOnly challanDate, string? challanPhoto, string? remarks, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_OPE_MaterialReceipt_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@ReceiptNumber", SqlDbType.NVarChar, 50) { Value = receiptNumber });
            command.Parameters.Add(new SqlParameter("@ReceiptDate", SqlDbType.Date) { Value = receiptDate });
            command.Parameters.Add(new SqlParameter("@SiteID", SqlDbType.Int) { Value = siteId });
            command.Parameters.Add(new SqlParameter("@VendorID", SqlDbType.Int) { Value = vendorId });
            command.Parameters.Add(new SqlParameter("@MaterialID", SqlDbType.Int) { Value = materialId });
            command.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Value = quantity, Precision = 18, Scale = 2 });
            command.Parameters.Add(new SqlParameter("@UnitID", SqlDbType.Int) { Value = unitId });
            command.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal) { Value = rate, Precision = 18, Scale = 2 });
            command.Parameters.Add(new SqlParameter("@GST", SqlDbType.Decimal) { Value = gst, Precision = 18, Scale = 2 });
            command.Parameters.Add(new SqlParameter("@InvoiceNumber", SqlDbType.NVarChar, 50) { Value = (object?)invoiceNumber ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@InvoiceDate", SqlDbType.Date) { Value = (object?)invoiceDate ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@VehicleNumber", SqlDbType.NVarChar, 20) { Value = vehicleNumber });
            command.Parameters.Add(new SqlParameter("@ReceivedByPerson", SqlDbType.NVarChar, 100) { Value = receivedByPerson });
            command.Parameters.Add(new SqlParameter("@ChallanNumber", SqlDbType.NVarChar, 50) { Value = challanNumber });
            command.Parameters.Add(new SqlParameter("@ChallanDate", SqlDbType.Date) { Value = challanDate });
            command.Parameters.Add(new SqlParameter("@ChallanPhoto", SqlDbType.NVarChar, 200) { Value = (object?)challanPhoto ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, -1) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    return new MaterialReceiptInsertResult
                    {
                        Success = reader.GetBoolean(reader.GetOrdinal("Success")),
                        Message = reader.GetString(reader.GetOrdinal("Message")),
                        ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
                        ReceiptNumber = reader.GetString(reader.GetOrdinal("ReceiptNumber")),
                        Amount = reader.GetDecimal(reader.GetOrdinal("Amount"))
                    };
                }

                return new MaterialReceiptInsertResult
                {
                    Success = false,
                    Message = "Failed to create material receipt."
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50018)
            {
                return new MaterialReceiptInsertResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<MaterialReceiptUpdateResult> UpdateAsync(int receiptId, int userId, string receiptNumber, DateOnly receiptDate, int siteId, int vendorId, int materialId, int unitId, decimal quantity, decimal rate, decimal gst, string? invoiceNumber, DateOnly? invoiceDate, string vehicleNumber, string receivedByPerson, string challanNumber, DateOnly challanDate, string? challanPhoto, string? remarks, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_OPE_MaterialReceipt_Update", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@ReceiptID", SqlDbType.Int) { Value = receiptId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@ReceiptNumber", SqlDbType.NVarChar, 50) { Value = receiptNumber });
            command.Parameters.Add(new SqlParameter("@ReceiptDate", SqlDbType.Date) { Value = receiptDate });
            command.Parameters.Add(new SqlParameter("@SiteID", SqlDbType.Int) { Value = siteId });
            command.Parameters.Add(new SqlParameter("@VendorID", SqlDbType.Int) { Value = vendorId });
            command.Parameters.Add(new SqlParameter("@MaterialID", SqlDbType.Int) { Value = materialId });
            command.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Value = quantity, Precision = 18, Scale = 2 });
            command.Parameters.Add(new SqlParameter("@UnitID", SqlDbType.Int) { Value = unitId });
            command.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal) { Value = rate, Precision = 18, Scale = 2 });
            command.Parameters.Add(new SqlParameter("@GST", SqlDbType.Decimal) { Value = gst, Precision = 18, Scale = 2 });
            command.Parameters.Add(new SqlParameter("@InvoiceNumber", SqlDbType.NVarChar, 50) { Value = (object?)invoiceNumber ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@InvoiceDate", SqlDbType.Date) { Value = (object?)invoiceDate ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@VehicleNumber", SqlDbType.NVarChar, 20) { Value = vehicleNumber });
            command.Parameters.Add(new SqlParameter("@ReceivedByPerson", SqlDbType.NVarChar, 100) { Value = receivedByPerson });
            command.Parameters.Add(new SqlParameter("@ChallanNumber", SqlDbType.NVarChar, 50) { Value = challanNumber });
            command.Parameters.Add(new SqlParameter("@ChallanDate", SqlDbType.Date) { Value = challanDate });
            command.Parameters.Add(new SqlParameter("@ChallanPhoto", SqlDbType.NVarChar, 200) { Value = (object?)challanPhoto ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, -1) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    return new MaterialReceiptUpdateResult
                    {
                        Success = reader.GetBoolean(reader.GetOrdinal("Success")),
                        Message = reader.GetString(reader.GetOrdinal("Message")),
                        ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
                        ReceiptNumber = reader.GetString(reader.GetOrdinal("ReceiptNumber")),
                        Amount = reader.GetDecimal(reader.GetOrdinal("Amount"))
                    };
                }

                return new MaterialReceiptUpdateResult
                {
                    Success = false,
                    Message = "Failed to update material receipt."
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50018)
            {
                return new MaterialReceiptUpdateResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<StoredProcedureResult<int>> DeleteAsync(int receiptId, int userId, int siteId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_OPE_MaterialReceipt_Delete", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@ReceiptID", SqlDbType.Int) { Value = receiptId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SiteID", SqlDbType.Int) { Value = siteId });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var deletedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = deletedId > 0,
                    Message = deletedId > 0 ? "Material receipt deleted successfully." : "Receipt not found, approved or access denied.",
                    Data = deletedId
                };
            }
            catch (SqlException ex) when (ex.Number == 50015)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Material receipt is already in use.",
                    Data = 0
                };
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50014)
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = 0
                };
            }
        }

        public async Task<MaterialReceipt?> SelectByIdAsync(int receiptId, int userId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_OPE_MaterialReceipt_SelectById", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@ReceiptID", SqlDbType.Int) { Value = receiptId });
            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new MaterialReceipt
            {
                ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
                ReceiptNumber = reader.GetString(reader.GetOrdinal("ReceiptNumber")),
                ReceiptDate = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ReceiptDate"))),
                SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                SiteName = reader.IsDBNull(reader.GetOrdinal("SiteName")) ? null : reader.GetString(reader.GetOrdinal("SiteName")),
                VendorID = reader.GetInt32(reader.GetOrdinal("VendorID")),
                VendorName = reader.IsDBNull(reader.GetOrdinal("VendorName")) ? null : reader.GetString(reader.GetOrdinal("VendorName")),
                MaterialID = reader.GetInt32(reader.GetOrdinal("MaterialID")),
                MaterialName = reader.IsDBNull(reader.GetOrdinal("MaterialName")) ? null : reader.GetString(reader.GetOrdinal("MaterialName")),
                Quantity = reader.GetDecimal(reader.GetOrdinal("Quantity")),
                UnitID = reader.GetInt32(reader.GetOrdinal("UnitID")),
                UnitName = reader.IsDBNull(reader.GetOrdinal("UnitName")) ? null : reader.GetString(reader.GetOrdinal("UnitName")),
                UnitSymbol = reader.IsDBNull(reader.GetOrdinal("UnitSymbol")) ? null : reader.GetString(reader.GetOrdinal("UnitSymbol")),
                Rate = reader.GetDecimal(reader.GetOrdinal("Rate")),
                GST = reader.GetDecimal(reader.GetOrdinal("GST")),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                InvoiceNumber = reader.IsDBNull(reader.GetOrdinal("InvoiceNumber")) ? null : reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                InvoiceDate = reader.IsDBNull(reader.GetOrdinal("InvoiceDate")) ? null : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("InvoiceDate"))),
                VehicleNumber = reader.IsDBNull(reader.GetOrdinal("VehicleNumber")) ? null : reader.GetString(reader.GetOrdinal("VehicleNumber")),
                ReceivedByPerson = reader.IsDBNull(reader.GetOrdinal("ReceivedByPerson")) ? null : reader.GetString(reader.GetOrdinal("ReceivedByPerson")),
                ChallanNumber = reader.IsDBNull(reader.GetOrdinal("ChallanNumber")) ? null : reader.GetString(reader.GetOrdinal("ChallanNumber")),
                ChallanDate = reader.IsDBNull(reader.GetOrdinal("ChallanDate")) ? null : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ChallanDate"))),
                ChallanPhoto = reader.IsDBNull(reader.GetOrdinal("ChallanPhoto")) ? null : reader.GetString(reader.GetOrdinal("ChallanPhoto")),
                Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks")),
                IsApproved = reader.IsDBNull(reader.GetOrdinal("IsApproved")) ? null : reader.GetBoolean(reader.GetOrdinal("IsApproved")),
                ApprovedByUserID = reader.IsDBNull(reader.GetOrdinal("ApprovedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ApprovedByUserID")),
                ApprovedDate = reader.IsDBNull(reader.GetOrdinal("ApprovedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ApprovedDate")),
                CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate"))
            };
        }

        public async Task<IEnumerable<MaterialReceipt>> SelectAllAsync(int userId, int siteId, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_OPE_MaterialReceipt_SelectAll_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SiteID", SqlDbType.Int) { Value = siteId });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var receipts = new List<MaterialReceipt>();

            while (await reader.ReadAsync(cancellationToken))
            {
                receipts.Add(new MaterialReceipt
                {
                    ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
                    ReceiptNumber = reader.GetString(reader.GetOrdinal("ReceiptNumber")),
                    ReceiptDate = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ReceiptDate"))),
                    SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                    SiteName = reader.IsDBNull(reader.GetOrdinal("SiteName")) ? null : reader.GetString(reader.GetOrdinal("SiteName")),
                    VendorID = reader.GetInt32(reader.GetOrdinal("VendorID")),
                    VendorName = reader.IsDBNull(reader.GetOrdinal("VendorName")) ? null : reader.GetString(reader.GetOrdinal("VendorName")),
                    MaterialID = reader.GetInt32(reader.GetOrdinal("MaterialID")),
                    MaterialName = reader.IsDBNull(reader.GetOrdinal("MaterialName")) ? null : reader.GetString(reader.GetOrdinal("MaterialName")),
                    Quantity = reader.GetDecimal(reader.GetOrdinal("Quantity")),
                    UnitID = reader.GetInt32(reader.GetOrdinal("UnitID")),
                    UnitName = reader.IsDBNull(reader.GetOrdinal("UnitName")) ? null : reader.GetString(reader.GetOrdinal("UnitName")),
                    UnitSymbol = reader.IsDBNull(reader.GetOrdinal("UnitSymbol")) ? null : reader.GetString(reader.GetOrdinal("UnitSymbol")),
                    Rate = reader.GetDecimal(reader.GetOrdinal("Rate")),
                    GST = reader.GetDecimal(reader.GetOrdinal("GST")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    InvoiceNumber = reader.IsDBNull(reader.GetOrdinal("InvoiceNumber")) ? null : reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                    InvoiceDate = reader.IsDBNull(reader.GetOrdinal("InvoiceDate")) ? null : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("InvoiceDate"))),
                    VehicleNumber = reader.IsDBNull(reader.GetOrdinal("VehicleNumber")) ? null : reader.GetString(reader.GetOrdinal("VehicleNumber")),
                    ReceivedByPerson = reader.IsDBNull(reader.GetOrdinal("ReceivedByPerson")) ? null : reader.GetString(reader.GetOrdinal("ReceivedByPerson")),
                    ChallanNumber = reader.IsDBNull(reader.GetOrdinal("ChallanNumber")) ? null : reader.GetString(reader.GetOrdinal("ChallanNumber")),
                    ChallanDate = reader.IsDBNull(reader.GetOrdinal("ChallanDate")) ? null : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ChallanDate"))),
                    ChallanPhoto = reader.IsDBNull(reader.GetOrdinal("ChallanPhoto")) ? null : reader.GetString(reader.GetOrdinal("ChallanPhoto")),
                    Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks")),
                    IsApproved = reader.IsDBNull(reader.GetOrdinal("IsApproved")) ? null : reader.GetBoolean(reader.GetOrdinal("IsApproved")),
                    ApprovedByUserID = reader.IsDBNull(reader.GetOrdinal("ApprovedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ApprovedByUserID")),
                    ApprovedDate = reader.IsDBNull(reader.GetOrdinal("ApprovedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ApprovedDate")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
                });
            }

            return receipts;
        }

        public async Task<IEnumerable<MaterialReceipt>> SearchAsync(int userId, int siteId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (SqlConnection)connection;

            using var command = new SqlCommand("dbo.SP_OPE_MaterialReceipt_Search_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userId });
            command.Parameters.Add(new SqlParameter("@SiteID", SqlDbType.Int) { Value = siteId });
            command.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 200) { Value = searchText ?? string.Empty });
            command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var receipts = new List<MaterialReceipt>();

            while (await reader.ReadAsync(cancellationToken))
            {
                receipts.Add(new MaterialReceipt
                {
                    ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
                    ReceiptNumber = reader.GetString(reader.GetOrdinal("ReceiptNumber")),
                    ReceiptDate = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ReceiptDate"))),
                    SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                    SiteName = reader.IsDBNull(reader.GetOrdinal("SiteName")) ? null : reader.GetString(reader.GetOrdinal("SiteName")),
                    VendorID = reader.GetInt32(reader.GetOrdinal("VendorID")),
                    VendorName = reader.IsDBNull(reader.GetOrdinal("VendorName")) ? null : reader.GetString(reader.GetOrdinal("VendorName")),
                    MaterialID = reader.GetInt32(reader.GetOrdinal("MaterialID")),
                    MaterialName = reader.IsDBNull(reader.GetOrdinal("MaterialName")) ? null : reader.GetString(reader.GetOrdinal("MaterialName")),
                    Quantity = reader.GetDecimal(reader.GetOrdinal("Quantity")),
                    UnitID = reader.GetInt32(reader.GetOrdinal("UnitID")),
                    UnitName = reader.IsDBNull(reader.GetOrdinal("UnitName")) ? null : reader.GetString(reader.GetOrdinal("UnitName")),
                    UnitSymbol = reader.IsDBNull(reader.GetOrdinal("UnitSymbol")) ? null : reader.GetString(reader.GetOrdinal("UnitSymbol")),
                    Rate = reader.GetDecimal(reader.GetOrdinal("Rate")),
                    GST = reader.GetDecimal(reader.GetOrdinal("GST")),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    InvoiceNumber = reader.IsDBNull(reader.GetOrdinal("InvoiceNumber")) ? null : reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                    InvoiceDate = reader.IsDBNull(reader.GetOrdinal("InvoiceDate")) ? null : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("InvoiceDate"))),
                    VehicleNumber = reader.IsDBNull(reader.GetOrdinal("VehicleNumber")) ? null : reader.GetString(reader.GetOrdinal("VehicleNumber")),
                    ReceivedByPerson = reader.IsDBNull(reader.GetOrdinal("ReceivedByPerson")) ? null : reader.GetString(reader.GetOrdinal("ReceivedByPerson")),
                    ChallanNumber = reader.IsDBNull(reader.GetOrdinal("ChallanNumber")) ? null : reader.GetString(reader.GetOrdinal("ChallanNumber")),
                    ChallanDate = reader.IsDBNull(reader.GetOrdinal("ChallanDate")) ? null : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ChallanDate"))),
                    ChallanPhoto = reader.IsDBNull(reader.GetOrdinal("ChallanPhoto")) ? null : reader.GetString(reader.GetOrdinal("ChallanPhoto")),
                    Remarks = reader.IsDBNull(reader.GetOrdinal("Remarks")) ? null : reader.GetString(reader.GetOrdinal("Remarks")),
                    IsApproved = reader.IsDBNull(reader.GetOrdinal("IsApproved")) ? null : reader.GetBoolean(reader.GetOrdinal("IsApproved")),
                    ApprovedByUserID = reader.IsDBNull(reader.GetOrdinal("ApprovedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ApprovedByUserID")),
                    ApprovedDate = reader.IsDBNull(reader.GetOrdinal("ApprovedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ApprovedDate")),
                    CreatedByUserID = reader.IsDBNull(reader.GetOrdinal("CreatedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("CreatedByUserID")),
                    ModifiedByUserID = reader.IsDBNull(reader.GetOrdinal("ModifiedByUserID")) ? null : reader.GetInt32(reader.GetOrdinal("ModifiedByUserID")),
                    CreatedDate = reader.IsDBNull(reader.GetOrdinal("CreatedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                    TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
                });
            }

            return receipts;
        }
    }
}