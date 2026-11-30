using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.DTOs;
using StudentManagementApi.Services;

namespace StudentManagementApi.Controllers;

/// <summary>
/// Endpoints for managing student records.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
    {
        _studentService = studentService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves a paginated list of students with optional searching, course filtering, and sorting.
    /// </summary>
    /// <param name="queryParams">Query parameters for pagination, searching, filtering, and sorting.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A paginated list of students.</returns>
    /// <response code="200">Successfully retrieved the student list.</response>
    /// <response code="400">Invalid query parameters provided.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<StudentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<StudentDto>>> GetStudents(
        [FromQuery] StudentQueryParameters queryParams,
        CancellationToken cancellationToken)
    {
        var result = await _studentService.GetStudentsAsync(queryParams, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a single student by their unique ID.
    /// </summary>
    /// <param name="id">The unique identifier of the student.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The requested student details.</returns>
    /// <response code="200">The student was found and returned.</response>
    /// <response code="404">No student was found with the specified ID.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentDto>> GetStudentById(
        int id,
        CancellationToken cancellationToken)
    {
        var student = await _studentService.GetStudentByIdAsync(id, cancellationToken);
        return Ok(student);
    }

    /// <summary>
    /// Creates a new student record.
    /// </summary>
    /// <param name="createDto">Details of the student to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The newly created student details.</returns>
    /// <response code="201">The student was successfully created.</response>
    /// <response code="400">Validation failure in request body.</response>
    /// <response code="409">A student with the specified email address already exists.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentDto>> CreateStudent(
        [FromBody] CreateStudentDto createDto,
        CancellationToken cancellationToken)
    {
        var createdStudent = await _studentService.CreateStudentAsync(createDto, cancellationToken);
        return CreatedAtAction(
            nameof(GetStudentById),
            new { id = createdStudent.Id },
            createdStudent);
    }

    /// <summary>
    /// Updates an existing student record.
    /// </summary>
    /// <param name="id">The unique identifier of the student to update.</param>
    /// <param name="updateDto">Updated student information.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated student details.</returns>
    /// <response code="200">The student was successfully updated.</response>
    /// <response code="400">Invalid ID or validation failure in request body.</response>
    /// <response code="404">No student was found with the specified ID.</response>
    /// <response code="409">The email address is already assigned to another student.</response>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentDto>> UpdateStudent(
        int id,
        [FromBody] UpdateStudentDto updateDto,
        CancellationToken cancellationToken)
    {
        var updatedStudent = await _studentService.UpdateStudentAsync(id, updateDto, cancellationToken);
        return Ok(updatedStudent);
    }

    /// <summary>
    /// Deletes a student record by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the student to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">The student was successfully deleted.</response>
    /// <response code="404">No student was found with the specified ID.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStudent(
        int id,
        CancellationToken cancellationToken)
    {
        await _studentService.DeleteStudentAsync(id, cancellationToken);
        return NoContent();
    }
}
