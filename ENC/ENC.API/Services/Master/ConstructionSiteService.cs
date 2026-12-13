using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Master
{
    public class ConstructionSiteService : IConstructionSiteService
    {
        private readonly IConstructionSiteRepository _repository;

        public ConstructionSiteService(IConstructionSiteRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ApiResponse<ConstructionSiteResponse>> CreateAsync(int userId, CreateConstructionSiteRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.InsertAsync(userId, request.SiteName, request.Address, request.City, request.State, request.Pincode, request.ContactPerson, request.ContactNumber, request.Remarks, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<ConstructionSiteResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var site = new ConstructionSiteResponse
            {
                SiteID = result.Data,
                SiteName = request.SiteName,
                Address = request.Address,
                City = request.City,
                State = request.State,
                Pincode = request.Pincode,
                ContactPerson = request.ContactPerson,
                ContactNumber = request.ContactNumber,
                Remarks = request.Remarks,
                IsActive = request.IsActive
            };

            return new ApiResponse<ConstructionSiteResponse>
            {
                Success = true,
                Message = result.Message,
                Data = site
            };
        }

        public async Task<ApiResponse<ConstructionSiteResponse>> UpdateAsync(int siteId, int userId, UpdateConstructionSiteRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.UpdateAsync(siteId, userId, request.SiteName, request.Address, request.City, request.State, request.Pincode, request.ContactPerson, request.ContactNumber, request.Remarks, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<ConstructionSiteResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var site = new ConstructionSiteResponse
            {
                SiteID = result.Data,
                SiteName = request.SiteName,
                Address = request.Address,
                City = request.City,
                State = request.State,
                Pincode = request.Pincode,
                ContactPerson = request.ContactPerson,
                ContactNumber = request.ContactNumber,
                Remarks = request.Remarks,
                IsActive = request.IsActive
            };

            return new ApiResponse<ConstructionSiteResponse>
            {
                Success = true,
                Message = result.Message,
                Data = site
            };
        }

        public async Task<ApiResponse<ConstructionSiteResponse>> DeleteAsync(int siteId, int userId, CancellationToken cancellationToken = default)
        {
            var result = await _repository.DeleteAsync(siteId, userId, cancellationToken);
            
            return new ApiResponse<ConstructionSiteResponse>
            {
                Success = result.Success,
                Message = result.Message
            };
        }

        public async Task<ApiResponse<PagedResponse<ConstructionSiteResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            var sites = (await _repository.SelectAllAsync(userId, pageNumber, cancellationToken)).ToList();
            var totalRecords = sites.FirstOrDefault()?.TotalCount ?? 0;
            var responses = sites.Select(s => new ConstructionSiteResponse
            {
                SiteID = s.SiteID,
                SiteName = s.SiteName,
                Address = s.Address,
                City = s.City,
                State = s.State,
                Pincode = s.Pincode,
                ContactPerson = s.ContactPerson,
                ContactNumber = s.ContactNumber,
                Remarks = s.Remarks,
                IsActive = s.IsActive,
                CreatedByUserID = s.CreatedByUserID,
                ModifiedByUserID = s.ModifiedByUserID,
                CreatedDate = s.CreatedDate,
                ModifiedDate = s.ModifiedDate
            });

            return new ApiResponse<PagedResponse<ConstructionSiteResponse>>
            {
                Success = true,
                Message = "Construction sites retrieved successfully.",
                Data = new PagedResponse<ConstructionSiteResponse>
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

        public async Task<ApiResponse<PagedResponse<ConstructionSiteResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var sites = (await _repository.SearchAsync(userId, searchText, pageNumber, cancellationToken)).ToList();
            var totalRecords = sites.FirstOrDefault()?.TotalCount ?? 0;
            var responses = sites.Select(s => new ConstructionSiteResponse
            {
                SiteID = s.SiteID,
                SiteName = s.SiteName,
                Address = s.Address,
                City = s.City,
                State = s.State,
                Pincode = s.Pincode,
                ContactPerson = s.ContactPerson,
                ContactNumber = s.ContactNumber,
                Remarks = s.Remarks,
                IsActive = s.IsActive,
                CreatedByUserID = s.CreatedByUserID,
                ModifiedByUserID = s.ModifiedByUserID,
                CreatedDate = s.CreatedDate,
                ModifiedDate = s.ModifiedDate
            });

            return new ApiResponse<PagedResponse<ConstructionSiteResponse>>
            {
                Success = true,
                Message = "Construction sites retrieved successfully.",
                Data = new PagedResponse<ConstructionSiteResponse>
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
    }
}