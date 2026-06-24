using EduHome.DTOS.Category;

namespace EduHome.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<bool> CreatAsync(CategoryCreateDTO dto);
        Task<bool> RemoveAsync(Guid id);
        Task<List<CategoryGetDTO>> GetAllAsync(); 


    }
}
