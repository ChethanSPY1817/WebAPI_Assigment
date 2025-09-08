using AutoMapper;
using CourseManagementAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public StudentsController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // GET /api/students?pageNumber=1&pageSize=20&courseId=2
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] int? courseId = null)
    {
        Expression<Func<Student, bool>>? filter = null;
        if (courseId.HasValue) filter = s => s.CourseId == courseId.Value;

        var students = await _uow.Students.GetAllAsync(filter, includeProperties: "Course", page: pageNumber, pageSize: pageSize);
        return Ok(_mapper.Map<IEnumerable<StudentDto>>(students));
    }

    // GET /api/students/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var student = await _uow.Students.GetByIdAsync(id);
        if (student == null) return NotFound();
        return Ok(_mapper.Map<StudentDto>(student));
    }

    // POST /api/students  (create un-enrolled student)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StudentCreateDto dto)
    {
        // check email unique
        var existing = await _uow.Students.GetByEmailAsync(dto.Email);
        if (existing != null) return Conflict("Email already exists.");

        var student = _mapper.Map<Student>(dto);
        await _uow.Students.AddAsync(student);
        await _uow.SaveAsync();
        return CreatedAtAction(nameof(Get), new { id = student.StudentId }, _mapper.Map<StudentDto>(student));
    }

    // PUT /api/students/{id}  (update with possible course reassignment)
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentUpdateDto dto)
    {
        var student = await _uow.Students.GetByIdAsync(id);
        if (student == null) return NotFound();

        // if email changed, check uniqueness
        if (!string.Equals(student.Email, dto.Email, StringComparison.OrdinalIgnoreCase))
        {
            var byEmail = await _uow.Students.GetByEmailAsync(dto.Email);
            if (byEmail != null) return Conflict("Email already in use.");
        }

        student.FirstName = dto.FirstName;
        student.LastName = dto.LastName;
        student.Email = dto.Email;
        student.CourseId = dto.CourseId; // optional: reassign course

        _uow.Students.Update(student);
        await _uow.SaveAsync();
        return NoContent();
    }

    // DELETE /api/students/{id}  (soft-delete)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _uow.Students.GetByIdAsync(id);
        if (student == null) return NotFound();
        await _uow.Students.SoftDeleteAsync(id);
        await _uow.SaveAsync();
        return NoContent();
    }
}
