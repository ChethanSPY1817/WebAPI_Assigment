using CourseManagementAPI.Data;
using CourseManagementAPI.Entities;
using Microsoft.EntityFrameworkCore;

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(UniversityDbContext context) : base(context) { }

    public async Task SoftDeleteAsync(int studentId)
    {
        var student = await dbSet.FindAsync(studentId);
        if (student == null) return;
        student.IsDeleted = true;
        dbSet.Update(student);
    }

    public async Task<Student?> GetByEmailAsync(string email)
    {
        // query filters will exclude IsDeleted students by default
        return await dbSet.FirstOrDefaultAsync(s => s.Email == email);
    }
}
