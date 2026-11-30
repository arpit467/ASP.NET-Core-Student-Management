using StudentManagementApi.DTOs;

namespace StudentManagementApi.Services;

/// <summary>
/// Service interface defining student business operations.
/// </summary>
public interface IStudentService
{
    /// <summary>
    /// Retrieves a paginated, filtered, searched, and sorted list of students.
    /// </summary>
    Task<PagedResponse<StudentDto>> GetStudentsAsync(StudentQueryParameters queryParams, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a student by their unique identifier.
    /// </summary>
    Task<StudentDto> GetStudentByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new student record after validating unique constraints.
    /// </summary>
    Task<StudentDto> CreateStudentAsync(CreateStudentDto createDto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing student record after validating existence and unique constraints.
    /// </summary>
    Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateDto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a student by their unique identifier.
    /// </summary>
    Task DeleteStudentAsync(int id, CancellationToken cancellationToken = default);
}
