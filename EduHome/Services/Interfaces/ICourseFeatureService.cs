using EduHome.DTOS.CourseFeature;

namespace EduHome.Services.Interfaces
{
    public interface ICourseFeatureService
    {
        Task<bool> CreateAsync(CourseFeatureCreateDTO dto);

        Task<bool> RemoveAsync(Guid id);
    }
}
