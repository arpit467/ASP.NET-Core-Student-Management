using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.DTOs;

/// <summary>
/// Query parameters for filtering, searching, sorting, and paginating students.
/// </summary>
public class StudentQueryParameters
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;
    private int _pageNumber = 1;

    /// <summary>
    /// Search term to match student name or email.
    /// </summary>
    /// <example>Jane</example>
    public string? Search { get; set; }

    /// <summary>
    /// Filter students by enrolled course name.
    /// </summary>
    /// <example>Computer Science</example>
    public string? Course { get; set; }

    /// <summary>
    /// Property name to sort by: "id", "name", "email", or "course" (default is "id").
    /// </summary>
    /// <example>name</example>
    public string? SortBy { get; set; } = "id";

    /// <summary>
    /// Sort in descending order if true.
    /// </summary>
    /// <example>false</example>
    public bool SortDescending { get; set; } = false;

    /// <summary>
    /// Page number (1-based index).
    /// </summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than or equal to 1.")]
    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value < 1 ? 1 : value;
    }

    /// <summary>
    /// Number of items per page (maximum 100).
    /// </summary>
    /// <example>10</example>
    [Range(1, MaxPageSize, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 1 : value);
    }
}
