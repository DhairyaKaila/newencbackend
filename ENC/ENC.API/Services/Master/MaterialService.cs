using ENC.API.DTOs.Requests.Master;
using ENC.API.DTOs.Responses.Master;
using ENC.API.DTOs.Common;
using ENC.API.Interfaces.Repositories;
using ENC.API.Interfaces.Services;

namespace ENC.API.Services.Master
{
    public class MaterialService : IMaterialService
    {
        private readonly IMaterialRepository _repository;

        public MaterialService(IMaterialRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ApiResponse<MaterialResponse>> CreateAsync(int userId, CreateMaterialRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.InsertAsync(userId, request.MaterialName, request.Remark, request.Category, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<MaterialResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var material = new MaterialResponse
            {
                MaterialID = result.Data,
                MaterialName = request.MaterialName,
                Remark = request.Remark,
                Category = request.Category,
                IsActive = request.IsActive
            };

            return new ApiResponse<MaterialResponse>
            {
                Success = true,
                Message = result.Message,
                Data = material
            };
        }

        public async Task<ApiResponse<MaterialResponse>> UpdateAsync(int materialId, int userId, UpdateMaterialRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _repository.UpdateAsync(materialId, userId, request.MaterialName, request.Remark, request.Category, request.IsActive ?? true, cancellationToken);
            
            if (!result.Success)
            {
                return new ApiResponse<MaterialResponse>
                {
                    Success = false,
                    Message = result.Message
                };
            }

            var material = new MaterialResponse
            {
                MaterialID = result.Data,
                MaterialName = request.MaterialName,
                Remark = request.Remark,
                Category = request.Category,
                IsActive = request.IsActive
            };

            return new ApiResponse<MaterialResponse>
            {
                Success = true,
                Message = result.Message,
                Data = material
            };
        }

        public async Task<ApiResponse<MaterialResponse>> DeleteAsync(int materialId, int userId, CancellationToken cancellationToken = default)
        {
            var result = await _repository.DeleteAsync(materialId, userId, cancellationToken);
            
            return new ApiResponse<MaterialResponse>
            {
                Success = result.Success,
                Message = result.Message
            };
        }

        public async Task<ApiResponse<PagedResponse<MaterialResponse>>> GetAllAsync(int userId, int pageNumber, CancellationToken cancellationToken = default)
        {
            var materials = (await _repository.SelectAllAsync(userId, pageNumber, cancellationToken)).ToList();
            var totalRecords = materials.FirstOrDefault()?.TotalCount ?? 0;
            var responses = materials.Select(m => new MaterialResponse
            {
                MaterialID = m.MaterialID,
                MaterialName = m.MaterialName,
                Remark = m.Description,
                Category = m.Category,
                IsActive = m.IsActive,
                CreatedByUserID = m.CreatedByUserID,
                ModifiedByUserID = m.ModifiedByUserID,
                CreatedDate = m.CreatedDate,
                ModifiedDate = m.ModifiedDate
            });

            return new ApiResponse<PagedResponse<MaterialResponse>>
            {
                Success = true,
                Message = "Materials retrieved successfully.",
                Data = new PagedResponse<MaterialResponse>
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

        public async Task<ApiResponse<PagedResponse<MaterialResponse>>> SearchAsync(int userId, string searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var materials = (await _repository.SearchAsync(userId, searchText, pageNumber, cancellationToken)).ToList();
            var totalRecords = materials.FirstOrDefault()?.TotalCount ?? 0;
            var responses = materials.Select(m => new MaterialResponse
            {
                MaterialID = m.MaterialID,
                MaterialName = m.MaterialName,
                Remark = m.Description,
                Category = m.Category,
                IsActive = m.IsActive,
                CreatedByUserID = m.CreatedByUserID,
                ModifiedByUserID = m.ModifiedByUserID,
                CreatedDate = m.CreatedDate,
                ModifiedDate = m.ModifiedDate
            });

            return new ApiResponse<PagedResponse<MaterialResponse>>
            {
                Success = true,
                Message = "Materials retrieved successfully.",
                Data = new PagedResponse<MaterialResponse>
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

        public async Task<ApiResponse<PagedResponse<MaterialListItem>>> GetListAsync(int userId, string? searchText, int pageNumber, CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _repository.SelectListAsync(userId, searchText, pageNumber, cancellationToken);
            var itemList = items.ToList();
            
            return new ApiResponse<PagedResponse<MaterialListItem>>
            {
                Success = true,
                Message = "Material list retrieved successfully.",
                Data = new PagedResponse<MaterialListItem>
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