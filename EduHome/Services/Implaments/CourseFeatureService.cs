using EduHome.Data;
using EduHome.DTOS.CourseFeature;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class CourseFeatureService : ICourseFeatureService
    {
        private readonly AppDbContext _context;

        public CourseFeatureService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateAsync(CourseFeatureCreateDTO dto)
        {
            CourseFeature courseFeature = new()
            {
                Property = dto.Property,
                Value = dto.Value,
                CourseID = dto.CourseID
            };

            var result = await _context.AddAsync(courseFeature);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var courseFeature = await _context.CourseFeatures.FindAsync(id);

            if (courseFeature == null) return false;

            var result = _context.Remove(courseFeature);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }


    }
}
