using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Models;

/// <summary>
/// Represents a student database entity.
/// </summary>
public class Student
{
    /// <summary>
    /// Unique identifier for the student.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Full name of the student.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Unique email address of the student.
    /// </summary>
    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Course or program the student is enrolled in.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Course { get; set; } = string.Empty;
}
