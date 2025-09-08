using System.ComponentModel.DataAnnotations;

public class StudentUpdateDto
{
    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    // Optionally allow updating course assignment directly here
    public int? CourseId { get; set; }
}
