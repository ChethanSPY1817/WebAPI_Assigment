using System.ComponentModel.DataAnnotations;

namespace CourseManagementAPI.Entities
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        // Nullable: student may not be enrolled when created
        public int? CourseId { get; set; }
        public Course? Course { get; set; }

        // Soft-delete flag
        public bool IsDeleted { get; set; } = false;
    }
}
