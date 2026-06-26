using EduHome.Data;
using EduHome.DTOS.Category;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreatAsync(CategoryCreateDTO dto)
        {
            Category category = new()
            {
                CategoryName = dto.CategoryName,
                CreatedAt = DateTime.Now
            };

            var result = await _context.AddAsync(category);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        
        public async Task<bool> RemoveAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null) return false;

            var result = _context.Remove(category);
            if(result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;

        }

        public async Task<List<CategoryGetDTO>> GetAllAsync()
        {
            var categories = await _context.Categories.ToListAsync();

            var dtos = categories.Select(c => new CategoryGetDTO { CategoryName = c.CategoryName, CreatedAt = c.CreatedAt, DeletedAt = c.DeletedAt, ID = c.ID, IsDeleted = c.IsDeleted, UpdatedAt = c.UpdatedAt }).ToList();

            return dtos;
        }

        public async Task<bool> UpdateAsync(Guid id, CategoryUpdateDTO dto)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null) return false;

            category.CategoryName = dto.CategoryName != null ? dto.CategoryName : category.CategoryName;

            var result = _context.Update(category);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<CategoryGetDTO> GetById(Guid id)
        {
            var courses = await _context.Categories.FindAsync(id);

            if (courses == null)
            {
                throw new Exception("Category not found");
            }

            var dtos = new CategoryGetDTO()
            {
                CategoryName = courses.CategoryName,
            };
            return dtos;
        }

        public async Task<bool> ToggleAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null) return false;

            category.IsDeleted = !category.IsDeleted;

            category.DeletedAt = DateTime.Now;

            var result = _context.Update(category);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }
    }
}
