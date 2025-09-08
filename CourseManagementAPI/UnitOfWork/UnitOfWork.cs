using CourseManagementAPI.Data;
using CourseManagementAPI.Entities;

public class UnitOfWork : IUnitOfWork
{
    private readonly UniversityDbContext _context;
    private IGenericRepository<Course>? _courses;
    private IStudentRepository? _students;

    public UnitOfWork(UniversityDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Course> Courses => _courses ??= new GenericRepository<Course>(_context);
    public IStudentRepository Students => _students ??= new StudentRepository(_context);

    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();
    public void Dispose() => _context.Dispose();
}
