using System.Data;
using MySqlConnector;
using ENC.API.Data;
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

        public async Task<MaterialReceiptInsertResult> InsertAsync(int userId, int siteId, int vendorId, int materialId, int unitId, decimal quantity, decimal rate, decimal gst, string? invoiceNumber, DateOnly? invoiceDate, string vehicleNumber, string receivedByPerson, string challanNumber, DateOnly challanDate, string? challanPhoto, string? remarks, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_OPE_MaterialReceipt_Insert", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_VendorID", MySqlDbType.Int32) { Value = vendorId });
            command.Parameters.Add(new MySqlParameter("p_MaterialID", MySqlDbType.Int32) { Value = materialId });
            command.Parameters.Add(new MySqlParameter("p_Quantity", MySqlDbType.Decimal) { Value = quantity, Precision = 18, Scale = 2 });
            command.Parameters.Add(new MySqlParameter("p_UnitID", MySqlDbType.Int32) { Value = unitId });
            command.Parameters.Add(new MySqlParameter("p_Rate", MySqlDbType.Decimal) { Value = rate, Precision = 18, Scale = 2 });
            command.Parameters.Add(new MySqlParameter("p_GST", MySqlDbType.Decimal) { Value = gst, Precision = 18, Scale = 2 });
            command.Parameters.Add(new MySqlParameter("p_InvoiceNumber", MySqlDbType.VarChar, 50) { Value = (object?)invoiceNumber ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_InvoiceDate", MySqlDbType.Date) { Value = (object?)invoiceDate ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_VehicleNumber", MySqlDbType.VarChar, 20) { Value = vehicleNumber });
            command.Parameters.Add(new MySqlParameter("p_ReceivedByPerson", MySqlDbType.VarChar, 100) { Value = receivedByPerson });
            command.Parameters.Add(new MySqlParameter("p_ChallanNumber", MySqlDbType.VarChar, 50) { Value = challanNumber });
            command.Parameters.Add(new MySqlParameter("p_ChallanDate", MySqlDbType.Date) { Value = challanDate });
            command.Parameters.Add(new MySqlParameter("p_ChallanPhoto", MySqlDbType.VarChar, 200) { Value = (object?)challanPhoto ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_Remarks", MySqlDbType.Text) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    return new MaterialReceiptInsertResult
                    {
                        Success = Convert.ToBoolean(reader.GetValue(reader.GetOrdinal("Success"))),
                        Message = reader.GetString(reader.GetOrdinal("Message")),
                        ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
                        Amount = reader.GetDecimal(reader.GetOrdinal("Amount"))
                    };
                }

                return new MaterialReceiptInsertResult
                {
                    Success = false,
                    Message = "Failed to create material receipt."
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50018))
            {
                return new MaterialReceiptInsertResult
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex)
                };
            }
        }

        public async Task<MaterialReceiptUpdateResult> UpdateAsync(int receiptId, int userId, int siteId, int vendorId, int materialId, int unitId, decimal quantity, decimal rate, decimal gst, string? invoiceNumber, DateOnly? invoiceDate, string vehicleNumber, string receivedByPerson, string challanNumber, DateOnly challanDate, string? challanPhoto, string? remarks, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_OPE_MaterialReceipt_Update", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_ReceiptID", MySqlDbType.Int32) { Value = receiptId });
            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_VendorID", MySqlDbType.Int32) { Value = vendorId });
            command.Parameters.Add(new MySqlParameter("p_MaterialID", MySqlDbType.Int32) { Value = materialId });
            command.Parameters.Add(new MySqlParameter("p_Quantity", MySqlDbType.Decimal) { Value = quantity, Precision = 18, Scale = 2 });
            command.Parameters.Add(new MySqlParameter("p_UnitID", MySqlDbType.Int32) { Value = unitId });
            command.Parameters.Add(new MySqlParameter("p_Rate", MySqlDbType.Decimal) { Value = rate, Precision = 18, Scale = 2 });
            command.Parameters.Add(new MySqlParameter("p_GST", MySqlDbType.Decimal) { Value = gst, Precision = 18, Scale = 2 });
            command.Parameters.Add(new MySqlParameter("p_InvoiceNumber", MySqlDbType.VarChar, 50) { Value = (object?)invoiceNumber ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_InvoiceDate", MySqlDbType.Date) { Value = (object?)invoiceDate ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_VehicleNumber", MySqlDbType.VarChar, 20) { Value = vehicleNumber });
            command.Parameters.Add(new MySqlParameter("p_ReceivedByPerson", MySqlDbType.VarChar, 100) { Value = receivedByPerson });
            command.Parameters.Add(new MySqlParameter("p_ChallanNumber", MySqlDbType.VarChar, 50) { Value = challanNumber });
            command.Parameters.Add(new MySqlParameter("p_ChallanDate", MySqlDbType.Date) { Value = challanDate });
            command.Parameters.Add(new MySqlParameter("p_ChallanPhoto", MySqlDbType.VarChar, 200) { Value = (object?)challanPhoto ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_Remarks", MySqlDbType.Text) { Value = (object?)remarks ?? DBNull.Value });

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    return new MaterialReceiptUpdateResult
                    {
                        Success = Convert.ToBoolean(reader.GetValue(reader.GetOrdinal("Success"))),
                        Message = reader.GetString(reader.GetOrdinal("Message")),
                        ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
                        Amount = reader.GetDecimal(reader.GetOrdinal("Amount"))
                    };
                }

                return new MaterialReceiptUpdateResult
                {
                    Success = false,
                    Message = "Failed to update material receipt."
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50018))
            {
                return new MaterialReceiptUpdateResult
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex)
                };
            }
        }

        public async Task<StoredProcedureResult<int>> DeleteAsync(int receiptId, int userId, int siteId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_OPE_MaterialReceipt_Delete", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_ReceiptID", MySqlDbType.Int32) { Value = receiptId });
            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });

            try
            {
                var result = await command.ExecuteScalarAsync(cancellationToken);
                var deletedId = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                
                return new StoredProcedureResult<int>
                {
                    Success = deletedId > 0,
                    Message = deletedId > 0 ? "Material receipt deleted successfully." : "Receipt not found or access denied.",
                    Data = deletedId
                };
            }
            catch (MySqlException ex) when (EncDbErrors.HasCode(ex, 50015))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = "Material receipt is already in use.",
                    Data = 0
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50014))
            {
                return new StoredProcedureResult<int>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex),
                    Data = 0
                };
            }
        }

        public async Task<MaterialReceipt?> SelectByIdAsync(int receiptId, int userId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_OPE_MaterialReceipt_SelectById", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_ReceiptID", MySqlDbType.Int32) { Value = receiptId });
            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new MaterialReceipt
            {
                ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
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

        public async Task<IEnumerable<MaterialReceipt>> SelectByIdsAsync(int userId, IEnumerable<int> receiptIds, CancellationToken cancellationToken = default)
        {
            var ids = receiptIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return Enumerable.Empty<MaterialReceipt>();
            }

            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_OPE_MaterialReceipt_SelectByIds", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_ReceiptIDs", MySqlDbType.Text) { Value = string.Join(",", ids) });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var receipts = new List<MaterialReceipt>();

            while (await reader.ReadAsync(cancellationToken))
            {
                receipts.Add(new MaterialReceipt
                {
                    ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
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
                });
            }

            return receipts;
        }

        public async Task<IEnumerable<MaterialReceipt>> SelectAllAsync(int userId, int siteId, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_OPE_MaterialReceipt_SelectAll_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var receipts = new List<MaterialReceipt>();

            while (await reader.ReadAsync(cancellationToken))
            {
                receipts.Add(new MaterialReceipt
                {
                    ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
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
                    TotalCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalCount")))
                });
            }

            return receipts;
        }

        public async Task<IEnumerable<MaterialReceipt>> SearchAsync(int userId, int siteId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_OPE_MaterialReceipt_Search_WithLimit", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_SearchText", MySqlDbType.VarChar, 200) { Value = searchText ?? string.Empty });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var receipts = new List<MaterialReceipt>();

            while (await reader.ReadAsync(cancellationToken))
            {
                receipts.Add(new MaterialReceipt
                {
                    ReceiptID = reader.GetInt32(reader.GetOrdinal("ReceiptID")),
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
                    TotalCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalCount")))
                });
            }

            return receipts;
        }

        public async Task<StoredProcedureResult<SiteMaterialReceiptTotal>> GetSiteTotalAsync(int userId, int siteId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_analysis_sitetotal", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    return new StoredProcedureResult<SiteMaterialReceiptTotal>
                    {
                        Success = true,
                        Message = "Site material receipt total retrieved successfully.",
                        Data = new SiteMaterialReceiptTotal
                        {
                            SiteID = reader.GetInt32(reader.GetOrdinal("SiteID")),
                            SiteName = reader.IsDBNull(reader.GetOrdinal("SiteName")) ? null : reader.GetString(reader.GetOrdinal("SiteName")),
                            TotalReceipts = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalReceipts"))),
                            ApprovedReceipts = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("ApprovedReceipts"))),
                            PendingReceipts = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("PendingReceipts"))),
                            TotalQuantity = reader.GetDecimal(reader.GetOrdinal("TotalQuantity")),
                            TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount"))
                        }
                    };
                }

                return new StoredProcedureResult<SiteMaterialReceiptTotal>
                {
                    Success = false,
                    Message = "Site not found."
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50014))
            {
                return new StoredProcedureResult<SiteMaterialReceiptTotal>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex)
                };
            }
        }

        public async Task<SiteVendorTotalResult> GetSiteVendorTotalAsync(int userId, int siteId, int? materialId, string? searchText, DateOnly? startDate, DateOnly? endDate, int pageNumber, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_analysis_sitevendortotal", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_MaterialID", MySqlDbType.Int32) { Value = (object?)materialId ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_SearchText", MySqlDbType.VarChar, 200) { Value = (object?)searchText ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_StartDate", MySqlDbType.Date) { Value = (object?)startDate ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_EndDate", MySqlDbType.Date) { Value = (object?)endDate ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_PageNumber", MySqlDbType.Int32) { Value = pageNumber });

            try
            {
                var totals = new List<SiteVendorReceiptTotal>();
                using var reader = await command.ExecuteReaderAsync(cancellationToken);

                while (await reader.ReadAsync(cancellationToken))
                {
                    totals.Add(new SiteVendorReceiptTotal
                    {
                        VendorID = reader.GetInt32(reader.GetOrdinal("VendorID")),
                        VendorName = reader.IsDBNull(reader.GetOrdinal("VendorName")) ? null : reader.GetString(reader.GetOrdinal("VendorName")),
                        ReceiptCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("ReceiptCount"))),
                        TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                        TotalCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("TotalCount")))
                    });
                }

                decimal vendorTotalAmount = 0;
                if (await reader.NextResultAsync(cancellationToken) && await reader.ReadAsync(cancellationToken))
                {
                    vendorTotalAmount = reader.GetDecimal(reader.GetOrdinal("VendorTotalAmount"));
                }

                return new SiteVendorTotalResult
                {
                    Success = true,
                    Message = "Site vendor receipt totals retrieved successfully.",
                    Data = totals,
                    VendorTotalAmount = vendorTotalAmount
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50014))
            {
                return new SiteVendorTotalResult
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex)
                };
            }
        }

        public async Task<StoredProcedureResult<VendorMaterialTotals>> GetVendorMaterialTotalsAsync(int userId, int siteId, int vendorId, DateOnly? startDate, DateOnly? endDate, int? materialId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            var sqlConnection = (MySqlConnection)connection;

            using var command = new MySqlCommand("SP_analysis_vendorwise", sqlConnection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            command.Parameters.Add(new MySqlParameter("p_UserID", MySqlDbType.Int32) { Value = userId });
            command.Parameters.Add(new MySqlParameter("p_SiteID", MySqlDbType.Int32) { Value = siteId });
            command.Parameters.Add(new MySqlParameter("p_VendorID", MySqlDbType.Int32) { Value = vendorId });
            command.Parameters.Add(new MySqlParameter("p_StartDate", MySqlDbType.Date) { Value = (object?)startDate ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_EndDate", MySqlDbType.Date) { Value = (object?)endDate ?? DBNull.Value });
            command.Parameters.Add(new MySqlParameter("p_MaterialID", MySqlDbType.Int32) { Value = (object?)materialId ?? DBNull.Value });

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);

                var totals = new VendorMaterialTotals();
                if (await reader.ReadAsync(cancellationToken))
                {
                    totals.VendorID = reader.GetInt32(reader.GetOrdinal("VendorID"));
                    totals.VendorName = reader.IsDBNull(reader.GetOrdinal("VendorName")) ? null : reader.GetString(reader.GetOrdinal("VendorName"));
                }

                await reader.NextResultAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    totals.Items.Add(new VendorMaterialItem
                    {
                        MaterialID = reader.GetInt32(reader.GetOrdinal("MaterialID")),
                        MaterialName = reader.IsDBNull(reader.GetOrdinal("MaterialName")) ? null : reader.GetString(reader.GetOrdinal("MaterialName")),
                        UnitID = reader.GetInt32(reader.GetOrdinal("UnitID")),
                        UnitName = reader.IsDBNull(reader.GetOrdinal("UnitName")) ? null : reader.GetString(reader.GetOrdinal("UnitName")),
                        UnitSymbol = reader.IsDBNull(reader.GetOrdinal("UnitSymbol")) ? null : reader.GetString(reader.GetOrdinal("UnitSymbol")),
                        ReceiptCount = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("ReceiptCount"))),
                        TotalQuantity = reader.GetDecimal(reader.GetOrdinal("TotalQuantity")),
                        TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount"))
                    });
                }

                await reader.NextResultAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    var receiptMaterialId = reader.GetInt32(reader.GetOrdinal("MaterialID"));
                    var unitId = reader.GetInt32(reader.GetOrdinal("UnitID"));
                    var item = totals.Items.FirstOrDefault(i => i.MaterialID == receiptMaterialId && i.UnitID == unitId);
                    item?.ReceiptIDs.Add(reader.GetInt32(reader.GetOrdinal("ReceiptID")));
                }

                return new StoredProcedureResult<VendorMaterialTotals>
                {
                    Success = true,
                    Message = "Vendor material totals retrieved successfully.",
                    Data = totals
                };
            }
            catch (MySqlException ex) when (EncDbErrors.InRange(ex, 50001, 50099))
            {
                return new StoredProcedureResult<VendorMaterialTotals>
                {
                    Success = false,
                    Message = EncDbErrors.GetMessage(ex)
                };
            }
        }
    }
}