using System.ComponentModel.DataAnnotations;

public class StudentCreateDto
{
    [Required] public string FirstName { get; set; } = null!;
    [Required] public string LastName { get; set; } = null!;
    [Required, EmailAddress] public string Email { get; set; } = null!;
}
