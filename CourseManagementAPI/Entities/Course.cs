using System.ComponentModel.DataAnnotations;

namespace CourseManagementAPI.Entities
{
    public class Course
    {
        public int CourseId { get; set; }

        [Required, MaxLength(100)]
        public string CourseName { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
