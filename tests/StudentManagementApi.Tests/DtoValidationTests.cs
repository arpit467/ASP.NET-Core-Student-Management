using System.ComponentModel.DataAnnotations;
using StudentManagementApi.DTOs;

namespace StudentManagementApi.Tests;

public class DtoValidationTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var ctx = new ValidationContext(model, serviceProvider: null, items: null);
        Validator.TryValidateObject(model, ctx, validationResults, validateAllProperties: true);
        return validationResults;
    }

    [Fact]
    public void CreateStudentDto_ValidData_PassesValidation()
    {
        var dto = new CreateStudentDto
        {
            Name = "Valid Name",
            Email = "student@example.com",
            Course = "Computer Science"
        };

        var results = ValidateModel(dto);

        Assert.Empty(results);
    }

    [Theory]
    [InlineData("", "student@example.com", "CS", "Name")]
    [InlineData("A", "student@example.com", "CS", "Name")] // Below minimum length 2
    [InlineData("Valid Name", "invalid-email-format", "CS", "Email")]
    [InlineData("Valid Name", "", "CS", "Email")]
    [InlineData("Valid Name", "student@example.com", "", "Course")]
    public void CreateStudentDto_InvalidData_FailsValidation(string name, string email, string course, string expectedErrorMember)
    {
        var dto = new CreateStudentDto
        {
            Name = name,
            Email = email,
            Course = course
        };

        var results = ValidateModel(dto);

        Assert.NotEmpty(results);
        Assert.Contains(results, r => r.MemberNames.Contains(expectedErrorMember));
    }

    [Fact]
    public void UpdateStudentDto_ValidData_PassesValidation()
    {
        var dto = new UpdateStudentDto
        {
            Name = "Updated Name",
            Email = "updated@example.com",
            Course = "Mathematics"
        };

        var results = ValidateModel(dto);

        Assert.Empty(results);
    }

    [Fact]
    public void StudentQueryParameters_ClampsInvalidPageValues()
    {
        var queryParams = new StudentQueryParameters
        {
            PageNumber = -5,
            PageSize = 500 // Exceeds MaxPageSize (100)
        };

        Assert.Equal(1, queryParams.PageNumber);
        Assert.Equal(100, queryParams.PageSize);
    }
}
