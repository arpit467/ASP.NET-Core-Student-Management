using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using StudentManagementApi.Data;
using StudentManagementApi.DTOs;
using StudentManagementApi.Exceptions;
using StudentManagementApi.Models;
using StudentManagementApi.Services;

namespace StudentManagementApi.Tests;

public class StudentServiceTests
{
    private static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateStudentAsync_WithValidData_ReturnsCreatedStudentDto()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var service = new StudentService(context, NullLogger<StudentService>.Instance);
        var createDto = new CreateStudentDto
        {
            Name = "John Doe",
            Email = "john.doe@example.com",
            Course = "Computer Science"
        };

        // Act
        var result = await service.CreateStudentAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal("John Doe", result.Name);
        Assert.Equal("john.doe@example.com", result.Email);
        Assert.Equal("Computer Science", result.Course);

        // Verify database persistence
        var dbEntity = await context.Students.FindAsync(result.Id);
        Assert.NotNull(dbEntity);
        Assert.Equal("John Doe", dbEntity.Name);
    }

    [Fact]
    public async Task CreateStudentAsync_WithDuplicateEmail_ThrowsConflictException()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        context.Students.Add(new Student
        {
            Name = "Alice",
            Email = "alice@example.com",
            Course = "Physics"
        });
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);
        var duplicateDto = new CreateStudentDto
        {
            Name = "Alice Two",
            Email = "ALICE@EXAMPLE.COM", // Case-insensitive duplicate test
            Course = "Math"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ConflictException>(() => service.CreateStudentAsync(duplicateDto));
        Assert.Contains("alice@example.com", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetStudentByIdAsync_WhenStudentExists_ReturnsStudentDto()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var student = new Student
        {
            Name = "Bob Smith",
            Email = "bob.smith@example.com",
            Course = "Chemistry"
        };
        context.Students.Add(student);
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);

        // Act
        var result = await service.GetStudentByIdAsync(student.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(student.Id, result.Id);
        Assert.Equal("Bob Smith", result.Name);
        Assert.Equal("bob.smith@example.com", result.Email);
        Assert.Equal("Chemistry", result.Course);
    }

    [Fact]
    public async Task GetStudentByIdAsync_WhenStudentDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var service = new StudentService(context, NullLogger<StudentService>.Instance);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => service.GetStudentByIdAsync(999));
        Assert.Contains("999", ex.Message);
    }

    [Fact]
    public async Task UpdateStudentAsync_WithValidData_UpdatesAndReturnsStudentDto()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var student = new Student
        {
            Name = "Charlie Brown",
            Email = "charlie@example.com",
            Course = "Biology"
        };
        context.Students.Add(student);
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);
        var updateDto = new UpdateStudentDto
        {
            Name = "Charlie Updated",
            Email = "charlie.new@example.com",
            Course = "Biotechnology"
        };

        // Act
        var result = await service.UpdateStudentAsync(student.Id, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(student.Id, result.Id);
        Assert.Equal("Charlie Updated", result.Name);
        Assert.Equal("charlie.new@example.com", result.Email);
        Assert.Equal("Biotechnology", result.Course);

        // Verify database state
        var dbStudent = await context.Students.FindAsync(student.Id);
        Assert.NotNull(dbStudent);
        Assert.Equal("Charlie Updated", dbStudent.Name);
    }

    [Fact]
    public async Task UpdateStudentAsync_WhenSameEmailForSameStudent_Succeeds()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var student = new Student
        {
            Name = "Dana",
            Email = "dana@example.com",
            Course = "Art"
        };
        context.Students.Add(student);
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);
        var updateDto = new UpdateStudentDto
        {
            Name = "Dana Updated",
            Email = "dana@example.com",
            Course = "Fine Arts"
        };

        // Act
        var result = await service.UpdateStudentAsync(student.Id, updateDto);

        // Assert
        Assert.Equal("Dana Updated", result.Name);
        Assert.Equal("Fine Arts", result.Course);
    }

    [Fact]
    public async Task UpdateStudentAsync_WhenEmailUsedByAnotherStudent_ThrowsConflictException()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        context.Students.AddRange(
            new Student { Name = "Student 1", Email = "taken@example.com", Course = "Art" },
            new Student { Name = "Student 2", Email = "student2@example.com", Course = "Music" }
        );
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);
        var updateDto = new UpdateStudentDto
        {
            Name = "Student 2 Renamed",
            Email = "TAKEN@example.com",
            Course = "Music"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ConflictException>(() => service.UpdateStudentAsync(2, updateDto));
        Assert.Contains("taken@example.com", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateStudentAsync_WhenStudentDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var service = new StudentService(context, NullLogger<StudentService>.Instance);
        var updateDto = new UpdateStudentDto
        {
            Name = "Does Not Exist",
            Email = "dne@example.com",
            Course = "None"
        };

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.UpdateStudentAsync(999, updateDto));
    }

    [Fact]
    public async Task DeleteStudentAsync_WhenStudentExists_DeletesFromDatabase()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var student = new Student
        {
            Name = "Eve Davis",
            Email = "eve@example.com",
            Course = "History"
        };
        context.Students.Add(student);
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);

        // Act
        await service.DeleteStudentAsync(student.Id);

        // Assert
        var dbStudent = await context.Students.FindAsync(student.Id);
        Assert.Null(dbStudent);
    }

    [Fact]
    public async Task DeleteStudentAsync_WhenStudentDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        var service = new StudentService(context, NullLogger<StudentService>.Instance);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteStudentAsync(888));
    }

    [Fact]
    public async Task GetStudentsAsync_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        for (int i = 1; i <= 15; i++)
        {
            context.Students.Add(new Student
            {
                Name = $"Student {i:D2}",
                Email = $"student{i}@example.com",
                Course = "Engineering"
            });
        }
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);
        var queryParams = new StudentQueryParameters
        {
            PageNumber = 2,
            PageSize = 5
        };

        // Act
        var result = await service.GetStudentsAsync(queryParams);

        // Assert
        Assert.Equal(5, result.Items.Count);
        Assert.Equal(15, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public async Task GetStudentsAsync_WithSearchQuery_MatchesNameOrEmail()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        context.Students.AddRange(
            new Student { Name = "Alexander Bell", Email = "bell@phone.org", Course = "Physics" },
            new Student { Name = "Grace Hopper", Email = "hopper@navy.mil", Course = "CompSci" },
            new Student { Name = "Ada Lovelace", Email = "ada@analytical.org", Course = "Math" }
        );
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);

        // Act - Search by name
        var nameSearchResult = await service.GetStudentsAsync(new StudentQueryParameters { Search = "Hopper" });
        // Act - Search by email
        var emailSearchResult = await service.GetStudentsAsync(new StudentQueryParameters { Search = "analytical" });

        // Assert
        Assert.Single(nameSearchResult.Items);
        Assert.Equal("Grace Hopper", nameSearchResult.Items[0].Name);

        Assert.Single(emailSearchResult.Items);
        Assert.Equal("Ada Lovelace", emailSearchResult.Items[0].Name);
    }

    [Fact]
    public async Task GetStudentsAsync_WithCourseFilter_ReturnsOnlyMatchingCourse()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        context.Students.AddRange(
            new Student { Name = "Alice", Email = "alice@example.com", Course = "Physics" },
            new Student { Name = "Bob", Email = "bob@example.com", Course = "Computer Science" },
            new Student { Name = "Charlie", Email = "charlie@example.com", Course = "Physics" }
        );
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);

        // Act
        var result = await service.GetStudentsAsync(new StudentQueryParameters { Course = "Physics" });

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, s => Assert.Equal("Physics", s.Course));
    }

    [Fact]
    public async Task GetStudentsAsync_WithSorting_OrdersCorrectly()
    {
        // Arrange
        using var context = CreateInMemoryDbContext();
        context.Students.AddRange(
            new Student { Name = "Zack", Email = "zack@example.com", Course = "Music" },
            new Student { Name = "Adam", Email = "adam@example.com", Course = "Art" },
            new Student { Name = "Mary", Email = "mary@example.com", Course = "Drama" }
        );
        await context.SaveChangesAsync();

        var service = new StudentService(context, NullLogger<StudentService>.Instance);

        // Act - Sort by name ascending
        var ascResult = await service.GetStudentsAsync(new StudentQueryParameters { SortBy = "name", SortDescending = false });
        // Act - Sort by name descending
        var descResult = await service.GetStudentsAsync(new StudentQueryParameters { SortBy = "name", SortDescending = true });

        // Assert
        Assert.Equal("Adam", ascResult.Items[0].Name);
        Assert.Equal("Zack", ascResult.Items[2].Name);

        Assert.Equal("Zack", descResult.Items[0].Name);
        Assert.Equal("Adam", descResult.Items[2].Name);
    }
}
