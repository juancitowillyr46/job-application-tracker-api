using JobTracker.Application.DTOs;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Enums;

namespace JobTracker.Application.Services;

public class JobApplicationService : IJobApplicationService
{
    private static readonly List<JobApplication> _db = new();
    public Task<List<JobApplication>> GetAllAsync()
    {
        return Task.FromResult(_db);
    }

    public Task<JobApplication> GetByIdAsync(Guid id)
    {
        var item = _db.FirstOrDefault(x => x.Id == id) ?? throw new Exception("Not found");
        return Task.FromResult(item);
    }

    public Task<JobApplication> CreateAsync(CreateJobApplicationDto dto)
    {
        var job = new JobApplication
        {
            VacancyTitle = dto.VacancyTitle,
            CompanyName = dto.CompanyName,
            Source = dto.Source,
            Status = ApplicationStatus.Applied
        };

        _db.Add(job);

        return Task.FromResult(job);
    }
}