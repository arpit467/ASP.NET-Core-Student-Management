namespace StudentManagementApi.DTOs;

/// <summary>
/// Data transfer object representing a student.
/// </summary>
public class StudentDto
{
    /// <summary>
    /// Unique identifier for the student.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Full name of the student.
    /// </summary>
    /// <example>Jane Doe</example>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Unique email address of the student.
    /// </summary>
    /// <example>jane.doe@example.com</example>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Course or program the student is enrolled in.
    /// </summary>
    /// <example>Computer Science</example>
    public string Course { get; set; } = string.Empty;
}
