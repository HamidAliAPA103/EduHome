using EduHome.DTOS.Category;
using EduHome.DTOS.Responses;

namespace EduHome.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<ApiResponse> CreatAsync(CategoryCreateDTO dto);
        Task<ApiResponse> RemoveAsync(Guid id);
        Task<ApiResponse> GetAllAsync();

        Task<ApiResponse> UpdateAsync(Guid id,CategoryUpdateDTO dto);

        Task<ApiResponse> GetById(Guid id);


        Task<ApiResponse> ToggleAsync(Guid id);


    }
}
