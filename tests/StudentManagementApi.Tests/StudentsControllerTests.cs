using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using StudentManagementApi.Controllers;
using StudentManagementApi.DTOs;
using StudentManagementApi.Services;

namespace StudentManagementApi.Tests;

public class StudentsControllerTests
{
    private class MockStudentService : IStudentService
    {
        public List<StudentDto> Students { get; } = new();

        public Task<PagedResponse<StudentDto>> GetStudentsAsync(StudentQueryParameters queryParams, CancellationToken cancellationToken = default)
        {
            var paged = new PagedResponse<StudentDto>(Students, Students.Count, queryParams.PageNumber, queryParams.PageSize);
            return Task.FromResult(paged);
        }

        public Task<StudentDto> GetStudentByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var student = Students.FirstOrDefault(s => s.Id == id)
                ?? throw new Exceptions.NotFoundException($"Student {id} not found");
            return Task.FromResult(student);
        }

        public Task<StudentDto> CreateStudentAsync(CreateStudentDto createDto, CancellationToken cancellationToken = default)
        {
            var student = new StudentDto
            {
                Id = Students.Count + 1,
                Name = createDto.Name,
                Email = createDto.Email,
                Course = createDto.Course
            };
            Students.Add(student);
            return Task.FromResult(student);
        }

        public Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateDto, CancellationToken cancellationToken = default)
        {
            var student = Students.FirstOrDefault(s => s.Id == id)
                ?? throw new Exceptions.NotFoundException($"Student {id} not found");
            student.Name = updateDto.Name;
            student.Email = updateDto.Email;
            student.Course = updateDto.Course;
            return Task.FromResult(student);
        }

        public Task DeleteStudentAsync(int id, CancellationToken cancellationToken = default)
        {
            var student = Students.FirstOrDefault(s => s.Id == id)
                ?? throw new Exceptions.NotFoundException($"Student {id} not found");
            Students.Remove(student);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task GetStudents_ReturnsOkWithPagedList()
    {
        // Arrange
        var mockService = new MockStudentService();
        mockService.Students.Add(new StudentDto { Id = 1, Name = "Test", Email = "test@example.com", Course = "CS" });
        var controller = new StudentsController(mockService, NullLogger<StudentsController>.Instance);

        // Act
        var result = await controller.GetStudents(new StudentQueryParameters(), CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var pagedResponse = Assert.IsType<PagedResponse<StudentDto>>(okResult.Value);
        Assert.Single(pagedResponse.Items);
    }

    [Fact]
    public async Task GetStudentById_ReturnsOkWithStudent()
    {
        // Arrange
        var mockService = new MockStudentService();
        mockService.Students.Add(new StudentDto { Id = 1, Name = "Alice", Email = "alice@example.com", Course = "Math" });
        var controller = new StudentsController(mockService, NullLogger<StudentsController>.Instance);

        // Act
        var result = await controller.GetStudentById(1, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var student = Assert.IsType<StudentDto>(okResult.Value);
        Assert.Equal(1, student.Id);
        Assert.Equal("Alice", student.Name);
    }

    [Fact]
    public async Task CreateStudent_ReturnsCreatedAtAction()
    {
        // Arrange
        var mockService = new MockStudentService();
        var controller = new StudentsController(mockService, NullLogger<StudentsController>.Instance);
        var createDto = new CreateStudentDto
        {
            Name = "Bob",
            Email = "bob@example.com",
            Course = "Physics"
        };

        // Act
        var result = await controller.CreateStudent(createDto, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(StudentsController.GetStudentById), createdResult.ActionName);
        var returnedStudent = Assert.IsType<StudentDto>(createdResult.Value);
        Assert.Equal(1, returnedStudent.Id);
        Assert.Equal("Bob", returnedStudent.Name);
    }

    [Fact]
    public async Task UpdateStudent_ReturnsOkWithUpdatedStudent()
    {
        // Arrange
        var mockService = new MockStudentService();
        mockService.Students.Add(new StudentDto { Id = 1, Name = "Charlie", Email = "charlie@example.com", Course = "Art" });
        var controller = new StudentsController(mockService, NullLogger<StudentsController>.Instance);
        var updateDto = new UpdateStudentDto
        {
            Name = "Charlie Updated",
            Email = "charlie.new@example.com",
            Course = "Design"
        };

        // Act
        var result = await controller.UpdateStudent(1, updateDto, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var updatedStudent = Assert.IsType<StudentDto>(okResult.Value);
        Assert.Equal("Charlie Updated", updatedStudent.Name);
    }

    [Fact]
    public async Task DeleteStudent_ReturnsNoContent()
    {
        // Arrange
        var mockService = new MockStudentService();
        mockService.Students.Add(new StudentDto { Id = 1, Name = "David", Email = "david@example.com", Course = "History" });
        var controller = new StudentsController(mockService, NullLogger<StudentsController>.Instance);

        // Act
        var result = await controller.DeleteStudent(1, CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);
        Assert.Empty(mockService.Students);
    }
}
