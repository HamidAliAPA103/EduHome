using EduHome.DTOS.Category;

namespace EduHome.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<bool> CreatAsync(CategoryCreateDTO dto);
        Task<bool> RemoveAsync(Guid id);
        Task<List<CategoryGetDTO>> GetAllAsync();

        Task<bool> UpdateAsync(Guid id,CategoryUpdateDTO dto);

        Task<CategoryGetDTO> GetById(Guid id);


        Task<bool> ToggleAsync(Guid id);


    }
}
