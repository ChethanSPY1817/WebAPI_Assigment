using AutoMapper;
using CourseManagementAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CoursesController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // GET /api/courses?pageNumber=1&pageSize=10&search=math
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        Expression<Func<Course, bool>>? filter = null;
        if (!string.IsNullOrWhiteSpace(search))
            filter = c => c.CourseName.Contains(search);

        var courses = await _uow.Courses.GetAllAsync(filter, includeProperties: "Students", page: pageNumber, pageSize: pageSize);
        var dto = _mapper.Map<IEnumerable<CourseDto>>(courses);
        return Ok(dto);
    }

    // GET /api/courses/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var course = (await _uow.Courses.GetAllAsync(c => c.CourseId == id, includeProperties: "Students")).FirstOrDefault();
        if (course == null) return NotFound();
        return Ok(_mapper.Map<CourseDto>(course));
    }

    // POST /api/courses
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CourseCreateDto dto)
    {
        var course = _mapper.Map<Course>(dto);
        await _uow.Courses.AddAsync(course);
        await _uow.SaveAsync();
        return CreatedAtAction(nameof(Get), new { id = course.CourseId }, _mapper.Map<CourseDto>(course));
    }

    // PUT /api/courses/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CourseUpdateDto dto)
    {
        var course = await _uow.Courses.GetByIdAsync(id);
        if (course == null) return NotFound();

        course.CourseName = dto.CourseName;
        course.Description = dto.Description;

        _uow.Courses.Update(course);
        await _uow.SaveAsync();
        return NoContent();
    }

    // DELETE /api/courses/{id}  - cascades to students (DB-level)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _uow.Courses.GetByIdAsync(id);
        if (course == null) return NotFound();
        _uow.Courses.Delete(course);
        await _uow.SaveAsync();
        return NoContent();
    }

    // POST /api/courses/{courseId}/enroll
    [HttpPost("{courseId:int}/enroll")]
    public async Task<IActionResult> Enroll(int courseId, [FromBody] EnrollmentRequestDto request)
    {
        var course = await _uow.Courses.GetByIdAsync(courseId);
        if (course == null) return NotFound($"Course {courseId} not found.");

        // Enroll existing
        if (request?.ExistingStudentIds != null)
        {
            foreach (var sid in request.ExistingStudentIds)
            {
                var student = await _uow.Students.GetByIdAsync(sid);
                if (student == null) return NotFound($"Student {sid} not found.");
                student.CourseId = courseId;
                _uow.Students.Update(student);
            }
        }

        // Create new & enroll
        if (request?.NewStudents != null)
        {
            foreach (var newStd in request.NewStudents)
            {
                // ensure email uniqueness
                var existingByEmail = await _uow.Students.GetByEmailAsync(newStd.Email);
                if (existingByEmail != null) return Conflict($"Email {newStd.Email} already exists.");
                var studentEntity = new Student
                {
                    FirstName = newStd.FirstName,
                    LastName = newStd.LastName,
                    Email = newStd.Email,
                    CourseId = courseId
                };
                await _uow.Students.AddAsync(studentEntity);
            }
        }

        await _uow.SaveAsync();
        return Ok();
    }
}
