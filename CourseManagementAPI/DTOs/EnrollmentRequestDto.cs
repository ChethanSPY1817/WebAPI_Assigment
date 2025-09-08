public class EnrollmentRequestDto
{
    public List<int>? ExistingStudentIds { get; set; }
    public List<StudentCreateDto>? NewStudents { get; set; }
}
