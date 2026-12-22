using ENC.API.DTOs.Requests.Operations;
using ENC.API.DTOs.Responses.Operations;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Operations
{
    public class MaterialReceiptService : IMaterialReceiptService
    {
        private readonly IMaterialReceiptRepository _repository;

        public MaterialReceiptService(IMaterialReceiptRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ApiResponse<MaterialReceiptResponse>> CreateAsync(int userId, CreateMaterialReceiptRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.InsertAsync(userId, request.SiteID, request.VendorID, request.MaterialID, request.UnitID, request.Quantity, request.Rate, request.GST ?? 0, request.InvoiceNumber, request.InvoiceDate, request.VehicleNumber, request.ReceivedByPerson, request.ChallanNumber, request.ChallanDate, request.ChallanPhoto, request.Remarks, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<MaterialReceiptResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var receipt = new MaterialReceiptResponse
            {
                ReceiptID = result.ReceiptID,
                SiteID = request.SiteID,
                VendorID = request.VendorID,
                MaterialID = request.MaterialID,
                UnitID = request.UnitID,
                Quantity = request.Quantity,
                Rate = request.Rate,
                GST = request.GST.GetValueOrDefault(),
                Amount = result.Amount,
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                VehicleNumber = request.VehicleNumber,
                ReceivedByPerson = request.ReceivedByPerson,
                ChallanNumber = request.ChallanNumber,
                ChallanDate = request.ChallanDate,
                ChallanPhoto = request.ChallanPhoto,
                Remarks = request.Remarks,
                IsApproved = true
            };

            return new ApiResponse<MaterialReceiptResponse>
            {
                Success = true,
                Message = result.Message,
                Data = receipt
            };
        }

        public async Task<ApiResponse<MaterialReceiptResponse>> UpdateAsync(int receiptId, int userId, UpdateMaterialReceiptRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.UpdateAsync(receiptId, userId, request.SiteID, request.VendorID, request.MaterialID, request.UnitID, request.Quantity, request.Rate, request.GST ?? 0, request.InvoiceNumber, request.InvoiceDate, request.VehicleNumber, request.ReceivedByPerson, request.ChallanNumber, request.ChallanDate, request.ChallanPhoto, request.Remarks, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<MaterialReceiptResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var receipt = new MaterialReceiptResponse
            {
                ReceiptID = result.ReceiptID,
                SiteID = request.SiteID,
                VendorID = request.VendorID,
                MaterialID = request.MaterialID,
                UnitID = request.UnitID,
                Quantity = request.Quantity,
                Rate = request.Rate,
                GST = request.GST.GetValueOrDefault(),
                Amount = result.Amount,
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                VehicleNumber = request.VehicleNumber,
                ReceivedByPerson = request.ReceivedByPerson,
                ChallanNumber = request.ChallanNumber,
                ChallanDate = request.ChallanDate,
                ChallanPhoto = request.ChallanPhoto,
                Remarks = request.Remarks
            };

            return new ApiResponse<MaterialReceiptResponse>
            {
                Success = true,
                Message = result.Message,
                Data = receipt
            };
        }

        public async Task<ApiResponse<MaterialReceiptResponse>> DeleteAsync(int receiptId, int userId, int siteId, CancellationToken cancellationToken = default)
        {
            var result = await _repository.DeleteAsync(receiptId, userId, siteId, cancellationToken);
            
            return new ApiResponse<MaterialReceiptResponse>
            {
                Success = result.Success,
                Message = result.Message
            };
        }

        public async Task<ApiResponse<MaterialReceiptResponse>> GetByIdAsync(int receiptId, int userId, CancellationToken cancellationToken = default)
        {
            var receipt = await _repository.SelectByIdAsync(receiptId, userId, cancellationToken);

            if (receipt == null)
            {
                return new ApiResponse<MaterialReceiptResponse>
                {
                    Success = false,
                    Message = "Material receipt not found."
                };
            }

            return new ApiResponse<MaterialReceiptResponse>
            {
                Success = true,
                Message = "Material receipt retrieved successfully.",
                Data = new MaterialReceiptResponse
                {
                    ReceiptID = receipt.ReceiptID,
                    SiteID = receipt.SiteID,
                    SiteName = receipt.SiteName,
                    VendorID = receipt.VendorID,
                    VendorName = receipt.VendorName,
                    MaterialID = receipt.MaterialID,
                    MaterialName = receipt.MaterialName,
                    UnitID = receipt.UnitID,
                    UnitName = receipt.UnitName,
                    UnitSymbol = receipt.UnitSymbol,
                    Quantity = receipt.Quantity,
                    Rate = receipt.Rate,
                    GST = receipt.GST.GetValueOrDefault(),
                    Amount = receipt.Amount,
                    InvoiceNumber = receipt.InvoiceNumber,
                    InvoiceDate = receipt.InvoiceDate,
                    VehicleNumber = receipt.VehicleNumber,
                    ReceivedByPerson = receipt.ReceivedByPerson,
                    ChallanNumber = receipt.ChallanNumber,
                    ChallanDate = receipt.ChallanDate,
                    ChallanPhoto = receipt.ChallanPhoto,
                    Remarks = receipt.Remarks,
                    IsApproved = receipt.IsApproved,
                    ApprovedByUserID = receipt.ApprovedByUserID,
                    ApprovedDate = receipt.ApprovedDate,
                    CreatedByUserID = receipt.CreatedByUserID,
                    ModifiedByUserID = receipt.ModifiedByUserID,
                    CreatedDate = receipt.CreatedDate,
                    ModifiedDate = receipt.ModifiedDate
                }
            };
        }

        public async Task<ApiResponse<List<MaterialReceiptResponse>>> GetByIdsAsync(int userId, IEnumerable<int> receiptIds, CancellationToken cancellationToken = default)
        {
            var receipts = await _repository.SelectByIdsAsync(userId, receiptIds, cancellationToken);

            return new ApiResponse<List<MaterialReceiptResponse>>
            {
                Success = true,
                Message = "Material receipts retrieved successfully.",
                Data = receipts.Select(receipt => new MaterialReceiptResponse
                {
                    ReceiptID = receipt.ReceiptID,
                    SiteID = receipt.SiteID,
                    SiteName = receipt.SiteName,
                    VendorID = receipt.VendorID,
                    VendorName = receipt.VendorName,
                    MaterialID = receipt.MaterialID,
                    MaterialName = receipt.MaterialName,
                    UnitID = receipt.UnitID,
                    UnitName = receipt.UnitName,
                    UnitSymbol = receipt.UnitSymbol,
                    Quantity = receipt.Quantity,
                    Rate = receipt.Rate,
                    GST = receipt.GST.GetValueOrDefault(),
                    Amount = receipt.Amount,
                    InvoiceNumber = receipt.InvoiceNumber,
                    InvoiceDate = receipt.InvoiceDate,
                    VehicleNumber = receipt.VehicleNumber,
                    ReceivedByPerson = receipt.ReceivedByPerson,
                    ChallanNumber = receipt.ChallanNumber,
                    ChallanDate = receipt.ChallanDate,
                    ChallanPhoto = receipt.ChallanPhoto,
                    Remarks = receipt.Remarks,
                    IsApproved = receipt.IsApproved,
                    ApprovedByUserID = receipt.ApprovedByUserID,
                    ApprovedDate = receipt.ApprovedDate,
                    CreatedByUserID = receipt.CreatedByUserID,
                    ModifiedByUserID = receipt.ModifiedByUserID,
                    CreatedDate = receipt.CreatedDate,
                    ModifiedDate = receipt.ModifiedDate
                }).ToList()
            };
        }

        public async Task<ApiResponse<PagedResponse<MaterialReceiptResponse>>> GetAllAsync(int userId, int siteId, int pageNumber, CancellationToken cancellationToken = default)
        {
            var receipts = (await _repository.SelectAllAsync(userId, siteId, pageNumber, cancellationToken)).ToList();
            var totalRecords = receipts.FirstOrDefault()?.TotalCount ?? 0;
            var responses = receipts.Select(r => new MaterialReceiptResponse
            {
                ReceiptID = r.ReceiptID,
                SiteID = r.SiteID,
                SiteName = r.SiteName,
                VendorID = r.VendorID,
                VendorName = r.VendorName,
                MaterialID = r.MaterialID,
                MaterialName = r.MaterialName,
                UnitID = r.UnitID,
                UnitName = r.UnitName,
                UnitSymbol = r.UnitSymbol,
                Quantity = r.Quantity,
                Rate = r.Rate,
                GST = r.GST.GetValueOrDefault(),
                Amount = r.Amount,
                InvoiceNumber = r.InvoiceNumber,
                InvoiceDate = r.InvoiceDate,
                VehicleNumber = r.VehicleNumber,
                ReceivedByPerson = r.ReceivedByPerson,
                ChallanNumber = r.ChallanNumber,
                ChallanDate = r.ChallanDate,
                ChallanPhoto = r.ChallanPhoto,
                Remarks = r.Remarks,
                IsApproved = r.IsApproved,
                ApprovedByUserID = r.ApprovedByUserID,
                ApprovedDate = r.ApprovedDate,
                CreatedByUserID = r.CreatedByUserID,
                ModifiedByUserID = r.ModifiedByUserID,
                CreatedDate = r.CreatedDate,
                ModifiedDate = r.ModifiedDate
            });

            return new ApiResponse<PagedResponse<MaterialReceiptResponse>>
            {
                Success = true,
                Message = "Material receipts retrieved successfully.",
                Data = new PagedResponse<MaterialReceiptResponse>
                {
                    Success = true,
                    Message = "Material receipts retrieved successfully.",
                    Data = responses.ToList(),
                    Pagination = new PaginationMetadata
                    {
                        PageNumber = pageNumber,
                        PageSize = 5,
                        TotalRecords = totalRecords,
                        TotalPages = (int)Math.Ceiling(totalRecords / 5.0)
                    }
                }
            };
        }

        public async Task<ApiResponse<PagedResponse<MaterialReceiptResponse>>> SearchAsync(int userId, int siteId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var receipts = (await _repository.SearchAsync(userId, siteId, searchText, pageNumber, cancellationToken)).ToList();
            var totalRecords = receipts.FirstOrDefault()?.TotalCount ?? 0;
            var responses = receipts.Select(r => new MaterialReceiptResponse
            {
                ReceiptID = r.ReceiptID,
                SiteID = r.SiteID,
                SiteName = r.SiteName,
                VendorID = r.VendorID,
                VendorName = r.VendorName,
                MaterialID = r.MaterialID,
                MaterialName = r.MaterialName,
                UnitID = r.UnitID,
                UnitName = r.UnitName,
                UnitSymbol = r.UnitSymbol,
                Quantity = r.Quantity,
                Rate = r.Rate,
                GST = r.GST.GetValueOrDefault(),
                Amount = r.Amount,
                InvoiceNumber = r.InvoiceNumber,
                InvoiceDate = r.InvoiceDate,
                VehicleNumber = r.VehicleNumber,
                ReceivedByPerson = r.ReceivedByPerson,
                ChallanNumber = r.ChallanNumber,
                ChallanDate = r.ChallanDate,
                ChallanPhoto = r.ChallanPhoto,
                Remarks = r.Remarks,
                IsApproved = r.IsApproved,
                ApprovedByUserID = r.ApprovedByUserID,
                ApprovedDate = r.ApprovedDate,
                CreatedByUserID = r.CreatedByUserID,
                ModifiedByUserID = r.ModifiedByUserID,
                CreatedDate = r.CreatedDate,
                ModifiedDate = r.ModifiedDate
            });

            return new ApiResponse<PagedResponse<MaterialReceiptResponse>>
            {
                Success = true,
                Message = "Material receipts retrieved successfully.",
                Data = new PagedResponse<MaterialReceiptResponse>
                {
                    Success = true,
                    Message = "Material receipts retrieved successfully.",
                    Data = responses.ToList(),
                    Pagination = new PaginationMetadata
                    {
                        PageNumber = pageNumber,
                        PageSize = 5,
                        TotalRecords = totalRecords,
                        TotalPages = (int)Math.Ceiling(totalRecords / 5.0)
                    }
                }
            };
        }

        public async Task<ApiResponse<SiteMaterialReceiptTotalResponse>> GetSiteTotalAsync(int userId, int siteId, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetSiteTotalAsync(userId, siteId, cancellationToken);

            if (!result.Success || result.Data == null)
            {
                return new ApiResponse<SiteMaterialReceiptTotalResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            return new ApiResponse<SiteMaterialReceiptTotalResponse>
            {
                Success = true,
                Message = result.Message,
                Data = new SiteMaterialReceiptTotalResponse
                {
                    SiteID = result.Data.SiteID,
                    SiteName = result.Data.SiteName,
                    TotalReceipts = result.Data.TotalReceipts,
                    ApprovedReceipts = result.Data.ApprovedReceipts,
                    PendingReceipts = result.Data.PendingReceipts,
                    TotalQuantity = result.Data.TotalQuantity,
                    TotalAmount = result.Data.TotalAmount
                }
            };
        }

        public async Task<ApiResponse<SiteVendorPagedResponse>> GetSiteVendorTotalAsync(int userId, int siteId, int? materialId, string? searchText, DateOnly? startDate, DateOnly? endDate, int pageNumber, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetSiteVendorTotalAsync(userId, siteId, materialId, searchText, startDate, endDate, pageNumber, cancellationToken);

            if (!result.Success || result.Data == null)
            {
                return new ApiResponse<SiteVendorPagedResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var totals = result.Data;
            var totalRecords = totals.FirstOrDefault()?.TotalCount ?? 0;

            return new ApiResponse<SiteVendorPagedResponse>
            {
                Success = true,
                Message = result.Message,
                Data = new SiteVendorPagedResponse
                {
                    Success = true,
                    Message = result.Message,
                    VendorTotalAmount = result.VendorTotalAmount,
                    Data = totals.Select(v => new SiteVendorReceiptTotalResponse
                    {
                        VendorID = v.VendorID,
                        VendorName = v.VendorName,
                        ReceiptCount = v.ReceiptCount,
                        TotalAmount = v.TotalAmount
                    }).ToList(),
                    Pagination = new PaginationMetadata
                    {
                        PageNumber = pageNumber,
                        PageSize = 15,
                        TotalRecords = totalRecords,
                        TotalPages = (int)Math.Ceiling(totalRecords / 15.0)
                    }
                }
            };
        }

        public async Task<ApiResponse<VendorMaterialTotalsResponse>> GetVendorMaterialTotalsAsync(int userId, int siteId, int vendorId, DateOnly? startDate, DateOnly? endDate, int? materialId, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetVendorMaterialTotalsAsync(userId, siteId, vendorId, startDate, endDate, materialId, cancellationToken);

            if (!result.Success || result.Data == null)
            {
                return new ApiResponse<VendorMaterialTotalsResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            return new ApiResponse<VendorMaterialTotalsResponse>
            {
                Success = true,
                Message = result.Message,
                Data = new VendorMaterialTotalsResponse
                {
                    VendorID = result.Data.VendorID,
                    VendorName = result.Data.VendorName,
                    Data = result.Data.Items.Select(i => new VendorMaterialItemResponse
                    {
                        MaterialID = i.MaterialID,
                        MaterialName = i.MaterialName,
                        UnitID = i.UnitID,
                        UnitName = i.UnitName,
                        UnitSymbol = i.UnitSymbol,
                        ReceiptCount = i.ReceiptCount,
                        TotalQuantity = i.TotalQuantity,
                        TotalAmount = i.TotalAmount,
                        ReceiptIDs = i.ReceiptIDs
                    }).ToList()
                }
            };
        }
    }
}