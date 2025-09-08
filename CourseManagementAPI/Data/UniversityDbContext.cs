using CourseManagementAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseManagementAPI.Data
{
    public class UniversityDbContext : DbContext
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options)
            : base(options) { }

        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Course config
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId);
                entity.Property(e => e.CourseName).IsRequired().HasMaxLength(100);
                // Default CreatedDate in DB
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETUTCDATE()");
                entity.HasMany(e => e.Students)
                      .WithOne(s => s.Course)
                      .HasForeignKey(s => s.CourseId)
                      .OnDelete(DeleteBehavior.Cascade); // deleting a course cascades to students
            });

            // Student config
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).IsRequired();
                // Global query filter to hide soft-deleted students by default
                entity.HasQueryFilter(s => !s.IsDeleted);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
