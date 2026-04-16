using JobTracker.Domain.Enums;

namespace JobTracker.Application.DTOs;

public class CreateJobApplicationDto
{
    public required string VacancyTitle { get; set; }
    public string? CompanyName { get; set; }
    public JobSource Source { get; set; }
}