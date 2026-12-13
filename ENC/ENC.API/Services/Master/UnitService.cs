using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Master
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _repository;

        public UnitService(IUnitRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ApiResponse<UnitResponse>> CreateAsync(int userId, CreateUnitRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.InsertAsync(userId, request.UnitName, request.UnitSymbol, request.Description, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<UnitResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var unit = new UnitResponse
            {
                UnitID = result.Data,
                UnitName = request.UnitName,
                UnitSymbol = request.UnitSymbol,
                Description = request.Description,
                IsActive = request.IsActive
            };

            return new ApiResponse<UnitResponse>
            {
                Success = true,
                Message = result.Message,
                Data = unit
            };
        }

        public async Task<ApiResponse<UnitResponse>> UpdateAsync(int unitId, int userId, UpdateUnitRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.UpdateAsync(unitId, userId, request.UnitName, request.UnitSymbol, request.Description, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<UnitResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var unit = new UnitResponse
            {
                UnitID = result.Data,
                UnitName = request.UnitName,
                UnitSymbol = request.UnitSymbol,
                Description = request.Description,
                IsActive = request.IsActive
            };

            return new ApiResponse<UnitResponse>
            {
                Success = true,
                Message = result.Message,
                Data = unit
            };
        }

        public async Task<ApiResponse<UnitResponse>> DeleteAsync(int unitId, int userId, CancellationToken cancellationToken = default)
        {
            var result = await _repository.DeleteAsync(unitId, userId, cancellationToken);
            
            return new ApiResponse<UnitResponse>
            {
                Success = result.Success,
                Message = result.Message
            };
        }

        public async Task<ApiResponse<PagedResponse<UnitResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            var units = (await _repository.SelectAllAsync(userId, pageNumber, cancellationToken)).ToList();
            var totalRecords = units.FirstOrDefault()?.TotalCount ?? 0;
            var responses = units.Select(u => new UnitResponse
            {
                UnitID = u.UnitID,
                UnitName = u.UnitName,
                UnitSymbol = u.UnitSymbol,
                Description = u.Description,
                IsActive = u.IsActive,
                CreatedByUserID = u.CreatedByUserID,
                ModifiedByUserID = u.ModifiedByUserID,
                CreatedDate = u.CreatedDate,
                ModifiedDate = u.ModifiedDate
            });

            return new ApiResponse<PagedResponse<UnitResponse>>
            {
                Success = true,
                Message = "Units retrieved successfully.",
                Data = new PagedResponse<UnitResponse>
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

        public async Task<ApiResponse<PagedResponse<UnitResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var units = (await _repository.SearchAsync(userId, searchText, pageNumber, cancellationToken)).ToList();
            var totalRecords = units.FirstOrDefault()?.TotalCount ?? 0;
            var responses = units.Select(u => new UnitResponse
            {
                UnitID = u.UnitID,
                UnitName = u.UnitName,
                UnitSymbol = u.UnitSymbol,
                Description = u.Description,
                IsActive = u.IsActive,
                CreatedByUserID = u.CreatedByUserID,
                ModifiedByUserID = u.ModifiedByUserID,
                CreatedDate = u.CreatedDate,
                ModifiedDate = u.ModifiedDate
            });

            return new ApiResponse<PagedResponse<UnitResponse>>
            {
                Success = true,
                Message = "Units retrieved successfully.",
                Data = new PagedResponse<UnitResponse>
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

        public async Task<ApiResponse<PagedResponse<UnitListItem>>> GetListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _repository.SelectListAsync(userId, searchText, pageNumber, cancellationToken);
            var itemList = items.ToList();
            
            return new ApiResponse<PagedResponse<UnitListItem>>
            {
                Success = true,
                Message = "Unit list retrieved successfully.",
                Data = new PagedResponse<UnitListItem>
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