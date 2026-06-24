using EduHome.Data;
using EduHome.DTOS.Course;
using EduHome.Extentions;
using EduHome.Models;
using EduHome.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Services.Implaments
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _web;
        private readonly IHttpContextAccessor _accessor;

        public CourseService(AppDbContext context, IWebHostEnvironment web, IHttpContextAccessor accessor)
        {
            _context = context;
            _web = web;
            _accessor = accessor;
        }

        public async Task<bool> CreateAsync(CourseCreatDTO dto)
        {
            var tags = dto.Tags.Select(t => new Tag
            {
                TagName = t,
                CreatedAt = DateTime.Now
            }).ToList();
            Course course = new()
            {
                Desc = dto.Desc,
                CategoryID = dto.CategoryID,
                Info = dto.Info,
                CreatedAt = DateTime.Now,
                Price = dto.Price,
                Title = dto.Title,
                Tags= tags,
                Image = await dto.Image.CreateFileAsync(_web.WebRootPath,"images","course"),
            };
            course.ImageURL =$"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/course/{course.Image}";

            var result = await _context.AddAsync(course);
            if (result.State != EntityState.Added) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }

        public async Task<List<CourseGetDTO>> GetAllAsync()
        {
            var courses = await _context.Courses.ToListAsync();
            var dtos = courses.Select(c => new CourseGetDTO
            {
                Id = c.ID,
                Title = c.Title,
                ImageURL = c.ImageURL
            }).ToList();
            return dtos;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null) return false;


            course.Image.DeleteFile(_web.WebRootPath, "images","course");


            var result = _context.Remove(course);
            if (result.State != EntityState.Deleted) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;
        }
    }
}
