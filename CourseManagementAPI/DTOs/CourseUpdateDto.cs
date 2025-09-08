using System.ComponentModel.DataAnnotations;

public class CourseUpdateDto
{
    [Required, MaxLength(100)]
    public string CourseName { get; set; } = null!;

    public string? Description { get; set; }
}
