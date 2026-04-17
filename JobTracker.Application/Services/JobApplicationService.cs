using JobTracker.Application.DTOs;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Enums;


namespace JobTracker.Application.Services;

public class JobApplicationService : IJobApplicationService
{
   private readonly IJobApplicationRepository _repo;

   public JobApplicationService(IJobApplicationRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<JobApplication>> GetAllAsync()
    {
        return await _repo.GetAllAsync();
    }

    public async Task<JobApplication> GetByIdAsync(Guid id)
    {
        return await _repo.GetByIdAsync(id);
    }

    public async Task<JobApplication> CreateAsync(CreateJobApplicationDto dto)
    {
        var job = new JobApplication
        {
            VacancyTitle = dto.VacancyTitle,
            CompanyName = dto.CompanyName,
            Source = dto.Source,
            Status = ApplicationStatus.Applied
        };

        await _repo.AddAsync(job);
        await _repo.SaveChangeAsync();

        return job;
    }
}
