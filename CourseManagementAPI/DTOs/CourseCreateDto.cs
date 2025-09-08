using System.ComponentModel.DataAnnotations;

public class CourseCreateDto
{
    [Required, MaxLength(100)]
    public string CourseName { get; set; } = null!;

    public string? Description { get; set; }
}
