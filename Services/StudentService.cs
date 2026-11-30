using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.DTOs;
using StudentManagementApi.Exceptions;
using StudentManagementApi.Models;

namespace StudentManagementApi.Services;

/// <summary>
/// Implements business logic and data access for student management.
/// </summary>
public class StudentService : IStudentService
{
    private readonly AppDbContext _context;
    private readonly ILogger<StudentService> _logger;

    public StudentService(AppDbContext context, ILogger<StudentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResponse<StudentDto>> GetStudentsAsync(StudentQueryParameters queryParams, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Retrieving students with PageNumber={PageNumber}, PageSize={PageSize}, Search={Search}, Course={Course}, SortBy={SortBy}, SortDescending={SortDescending}",
            queryParams.PageNumber, queryParams.PageSize, queryParams.Search, queryParams.Course, queryParams.SortBy, queryParams.SortDescending);

        IQueryable<Student> query = _context.Students.AsNoTracking();

        // 1. Course filtering
        if (!string.IsNullOrWhiteSpace(queryParams.Course))
        {
            var courseFilter = queryParams.Course.Trim().ToLower();
            query = query.Where(s => s.Course.ToLower() == courseFilter);
        }

        // 2. Search by student name or email
        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchTerm = queryParams.Search.Trim().ToLower();
            query = query.Where(s => s.Name.ToLower().Contains(searchTerm) || s.Email.ToLower().Contains(searchTerm));
        }

        // 3. Count total matching records before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // 4. Sorting
        query = queryParams.SortBy?.Trim().ToLowerInvariant() switch
        {
            "name" => queryParams.SortDescending
                ? query.OrderByDescending(s => s.Name).ThenBy(s => s.Id)
                : query.OrderBy(s => s.Name).ThenBy(s => s.Id),
            "email" => queryParams.SortDescending
                ? query.OrderByDescending(s => s.Email).ThenBy(s => s.Id)
                : query.OrderBy(s => s.Email).ThenBy(s => s.Id),
            "course" => queryParams.SortDescending
                ? query.OrderByDescending(s => s.Course).ThenBy(s => s.Id)
                : query.OrderBy(s => s.Course).ThenBy(s => s.Id),
            _ => queryParams.SortDescending
                ? query.OrderByDescending(s => s.Id)
                : query.OrderBy(s => s.Id)
        };

        // 5. Pagination
        var skip = (queryParams.PageNumber - 1) * queryParams.PageSize;
        var items = await query
            .Skip(skip)
            .Take(queryParams.PageSize)
            .Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                Course = s.Course
            })
            .ToListAsync(cancellationToken);

        return new PagedResponse<StudentDto>(items, totalCount, queryParams.PageNumber, queryParams.PageSize);
    }

    public async Task<StudentDto> GetStudentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving student with ID {Id}", id);

        var student = await _context.Students
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                Course = s.Course
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (student == null)
        {
            _logger.LogWarning("Student with ID {Id} was not found", id);
            throw new NotFoundException($"Student with ID {id} was not found.");
        }

        return student;
    }

    public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createDto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating student with email '{Email}'", createDto.Email);

        var normalizedEmail = createDto.Email.Trim().ToLowerInvariant();

        var emailExists = await _context.Students
            .AsNoTracking()
            .AnyAsync(s => s.Email.ToLower() == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            _logger.LogWarning("Student creation conflict: email '{Email}' already exists", createDto.Email);
            throw new ConflictException($"A student with email '{createDto.Email}' already exists.");
        }

        var student = new Student
        {
            Name = createDto.Name.Trim(),
            Email = createDto.Email.Trim(),
            Course = createDto.Course.Trim()
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Student created with ID {Id}", student.Id);

        return new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Course = student.Course
        };
    }

    public async Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateDto, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating student with ID {Id}", id);

        var existingStudent = await _context.Students.FindAsync(new object[] { id }, cancellationToken);

        if (existingStudent == null)
        {
            _logger.LogWarning("Update failed: student with ID {Id} was not found", id);
            throw new NotFoundException($"Student with ID {id} was not found.");
        }

        var normalizedEmail = updateDto.Email.Trim().ToLowerInvariant();

        var emailConflict = await _context.Students
            .AsNoTracking()
            .AnyAsync(s => s.Id != id && s.Email.ToLower() == normalizedEmail, cancellationToken);

        if (emailConflict)
        {
            _logger.LogWarning("Update failed for student {Id}: email '{Email}' is used by another student", id, updateDto.Email);
            throw new ConflictException($"A student with email '{updateDto.Email}' already exists.");
        }

        existingStudent.Name = updateDto.Name.Trim();
        existingStudent.Email = updateDto.Email.Trim();
        existingStudent.Course = updateDto.Course.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Student with ID {Id} updated successfully", id);

        return new StudentDto
        {
            Id = existingStudent.Id,
            Name = existingStudent.Name,
            Email = existingStudent.Email,
            Course = existingStudent.Course
        };
    }

    public async Task DeleteStudentAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting student with ID {Id}", id);

        var existingStudent = await _context.Students.FindAsync(new object[] { id }, cancellationToken);

        if (existingStudent == null)
        {
            _logger.LogWarning("Delete failed: student with ID {Id} was not found", id);
            throw new NotFoundException($"Student with ID {id} was not found.");
        }

        _context.Students.Remove(existingStudent);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Student with ID {Id} deleted successfully", id);
    }
}
