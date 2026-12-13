using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Master
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _repository;

        public VendorService(IVendorRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ApiResponse<VendorResponse>> CreateAsync(int userId, CreateVendorRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.InsertAsync(userId, request.VendorName, request.ContactPerson ?? string.Empty, request.ContactNumber ?? string.Empty, request.Email ?? string.Empty, request.Address ?? string.Empty, request.City ?? string.Empty, request.State ?? string.Empty, request.Pincode ?? string.Empty, request.GSTNumber ?? string.Empty, request.PANNumber ?? string.Empty, request.Remarks, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<VendorResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var vendor = new VendorResponse
            {
                VendorID = result.Data,
                VendorName = request.VendorName,
                Address = request.Address ?? string.Empty,
                City = request.City ?? string.Empty,
                State = request.State ?? string.Empty,
                Pincode = request.Pincode ?? string.Empty,
                GSTNumber = request.GSTNumber ?? string.Empty,
                PANNumber = request.PANNumber ?? string.Empty,
                ContactPerson = request.ContactPerson ?? string.Empty,
                ContactNumber = request.ContactNumber ?? string.Empty,
                Email = request.Email ?? string.Empty,
                Remarks = request.Remarks,
                IsActive = request.IsActive
            };

            return new ApiResponse<VendorResponse>
            {
                Success = true,
                Message = result.Message,
                Data = vendor
            };
        }

        public async Task<ApiResponse<VendorResponse>> UpdateAsync(int vendorId, int userId, UpdateVendorRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.UpdateAsync(vendorId, userId, request.VendorName, request.ContactPerson ?? string.Empty, request.ContactNumber ?? string.Empty, request.Email ?? string.Empty, request.Address ?? string.Empty, request.City ?? string.Empty, request.State ?? string.Empty, request.Pincode ?? string.Empty, request.GSTNumber ?? string.Empty, request.PANNumber ?? string.Empty, request.Remarks, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<VendorResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var vendor = new VendorResponse
            {
                VendorID = result.Data,
                VendorName = request.VendorName,
                Address = request.Address ?? string.Empty,
                City = request.City ?? string.Empty,
                State = request.State ?? string.Empty,
                Pincode = request.Pincode ?? string.Empty,
                GSTNumber = request.GSTNumber ?? string.Empty,
                PANNumber = request.PANNumber ?? string.Empty,
                ContactPerson = request.ContactPerson ?? string.Empty,
                ContactNumber = request.ContactNumber ?? string.Empty,
                Email = request.Email ?? string.Empty,
                Remarks = request.Remarks,
                IsActive = request.IsActive
            };

            return new ApiResponse<VendorResponse>
            {
                Success = true,
                Message = result.Message,
                Data = vendor
            };
        }

        public async Task<ApiResponse<VendorResponse>> DeleteAsync(int vendorId, int userId, CancellationToken cancellationToken = default)
        {
            var result = await _repository.DeleteAsync(vendorId, userId, cancellationToken);
            
            return new ApiResponse<VendorResponse>
            {
                Success = result.Success,
                Message = result.Message
            };
        }

        public async Task<ApiResponse<PagedResponse<VendorResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            var vendors = (await _repository.SelectAllAsync(userId, pageNumber, cancellationToken)).ToList();
            var totalRecords = vendors.FirstOrDefault()?.TotalCount ?? 0;
            var responses = vendors.Select(v => new VendorResponse
            {
                VendorID = v.VendorID,
                VendorName = v.VendorName,
                Address = v.Address,
                City = v.City,
                State = v.State,
                Pincode = v.Pincode,
                GSTNumber = v.GSTNumber,
                PANNumber = v.PANNumber,
                ContactPerson = v.ContactPerson,
                ContactNumber = v.ContactNumber,
                Email = v.Email,
                Remarks = v.Remarks,
                IsActive = v.IsActive,
                CreatedByUserID = v.CreatedByUserID,
                ModifiedByUserID = v.ModifiedByUserID,
                CreatedDate = v.CreatedDate,
                ModifiedDate = v.ModifiedDate
            });

            return new ApiResponse<PagedResponse<VendorResponse>>
            {
                Success = true,
                Message = "Vendors retrieved successfully.",
                Data = new PagedResponse<VendorResponse>
                {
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

        public async Task<ApiResponse<PagedResponse<VendorResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var vendors = (await _repository.SearchAsync(userId, searchText, pageNumber, cancellationToken)).ToList();
            var totalRecords = vendors.FirstOrDefault()?.TotalCount ?? 0;
            var responses = vendors.Select(v => new VendorResponse
            {
                VendorID = v.VendorID,
                VendorName = v.VendorName,
                Address = v.Address,
                City = v.City,
                State = v.State,
                Pincode = v.Pincode,
                GSTNumber = v.GSTNumber,
                PANNumber = v.PANNumber,
                ContactPerson = v.ContactPerson,
                ContactNumber = v.ContactNumber,
                Email = v.Email,
                Remarks = v.Remarks,
                IsActive = v.IsActive,
                CreatedByUserID = v.CreatedByUserID,
                ModifiedByUserID = v.ModifiedByUserID,
                CreatedDate = v.CreatedDate,
                ModifiedDate = v.ModifiedDate
            });

            return new ApiResponse<PagedResponse<VendorResponse>>
            {
                Success = true,
                Message = "Vendors retrieved successfully.",
                Data = new PagedResponse<VendorResponse>
                {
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

        public async Task<ApiResponse<PagedResponse<VendorListItem>>> GetListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _repository.SelectListAsync(userId, searchText, pageNumber, cancellationToken);
            var itemList = items.ToList();
            
            return new ApiResponse<PagedResponse<VendorListItem>>
            {
                Success = true,
                Message = "Vendor list retrieved successfully.",
                Data = new PagedResponse<VendorListItem>
                {
                    Data = itemList,
                    Pagination = new PaginationMetadata
                    {
                        PageNumber = pageNumber,
                        PageSize = 5,
                        TotalRecords = totalCount,
                        TotalPages = (int)Math.Ceiling(totalCount / 5.0)
                    }
                }
            };
        }
    }
}