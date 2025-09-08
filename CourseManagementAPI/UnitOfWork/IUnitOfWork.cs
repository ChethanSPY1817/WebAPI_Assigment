using CourseManagementAPI.Entities;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Course> Courses { get; }
    IStudentRepository Students { get; }
    Task<int> SaveAsync();
}
