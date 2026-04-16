using JobTracker.Application.DTOs;
using JobTracker.Domain.Entities;

namespace JobTracker.Application.Interfaces;

public interface IJobApplicationService 
{
    Task<List<JobApplication>> GetAllAsync();
    Task<JobApplication> GetByIdAsync(Guid id);
    Task<JobApplication> CreateAsync(CreateJobApplicationDto dto);
}