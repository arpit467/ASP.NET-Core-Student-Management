using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.DTOs;

/// <summary>
/// Data transfer object for updating an existing student record.
/// </summary>
public class UpdateStudentDto
{
    /// <summary>
    /// Updated full name of the student.
    /// </summary>
    /// <example>Jane Doe</example>
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Updated email address of the student. Must be unique across students.
    /// </summary>
    /// <example>jane.doe@example.com</example>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Updated course or program.
    /// </summary>
    /// <example>Software Engineering</example>
    [Required(ErrorMessage = "Course is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Course must be between 2 and 100 characters.")]
    public string Course { get; set; } = string.Empty;
}
