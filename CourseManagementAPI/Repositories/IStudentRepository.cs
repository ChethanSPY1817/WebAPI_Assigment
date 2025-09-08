using CourseManagementAPI.Entities;

public interface IStudentRepository : IGenericRepository<Student>
{
    Task SoftDeleteAsync(int studentId);
    Task<Student?> GetByEmailAsync(string email);
}
