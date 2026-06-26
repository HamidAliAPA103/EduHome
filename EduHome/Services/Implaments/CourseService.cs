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
                CategoryID = c.CategoryID,
                Title = c.Title,
                ImageURL = c.ImageURL,
                Desc = c.Desc,
                Image = c.Image,
                Info = c.Info,
                Price = c.Price,
                ID = c.ID,
                CreatedAt =c.CreatedAt,
                IsDeleted = c.IsDeleted,
                UpdatedAt =c.UpdatedAt,
                DeletedAt = c.DeletedAt
            }).ToList();
            return dtos;
        }

        public async Task<CourseGetDTO> GetByID(Guid id)
        {
            var courses = await _context.Courses.FindAsync(id);

            if (courses == null)
            {
                throw new Exception("Course not found");
            }

            var dtos = new CourseGetDTO()
            {
                ID = courses.ID,
                Title = courses.Title,
                ImageURL = courses.ImageURL,
                Desc = courses.Desc,
                CategoryID = courses.CategoryID,
                CreatedAt= courses.CreatedAt,
                IsDeleted = courses.IsDeleted,
                UpdatedAt= courses.UpdatedAt,
                DeletedAt= courses.DeletedAt,
                Info = courses.Info,
                Price = courses.Price
            };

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

        public async Task<bool> ToggleAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null) return false;

            course.IsDeleted = !course.IsDeleted;

            course.DeletedAt = DateTime.Now;

            var result = _context.Update(course);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;

        }

        public async Task<bool> UpdateAsync(Guid id, CourseUpdateDTO dto)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null) return false;

            if (dto.Image != null)
            {

//kohneni silirik 
                course.Image.DeleteFile(_web.WebRootPath, "images", "course");
                //yenisini elave edirik

                course.Image = await dto.Image.CreateFileAsync(_web.WebRootPath, "images", "course");

                 course.ImageURL = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/course/{course.Image}";
            }

            course.Info = dto.Info != null ? dto.Info : course.Info;

            course.Desc = dto.Desc != null ? dto.Desc : course.Desc;

            course.Title = dto.Title != null ? dto.Title : course.Title;

            course.Price = dto.Price != null ? (decimal)dto.Price: course.Price;

            course.UpdatedAt = DateTime.Now;

            //if (dto.Info != null)
            //{
            //    course.Info=dto.Info;
            //}
            //else
            //{
            //    course.Info = course.Info;
            //}

            var result =  _context.Update(course);
            if (result.State != EntityState.Modified) return false;
            var saveCount = await _context.SaveChangesAsync();
            return saveCount > 0;

        }
    }
}
