namespace StudentRecordSystem.DTOs;

/// <summary>Matches classroom CourseDTO for API requests.</summary>
public class CourseDto
{
    public string Name { get; set; } = string.Empty;
    public int DurationYears { get; set; }
}
