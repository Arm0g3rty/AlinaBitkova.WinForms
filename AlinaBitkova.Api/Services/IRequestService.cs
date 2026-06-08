using AlinaBitkova.Api.Models;

namespace AlinaBitkova.Api.Services;

public interface IRequestService
{
    Task<List<Request>> GetAllAsync();
    Task<Request?> GetByIdAsync(Guid id);
    Task<Request> CreateAsync(Request request);
    Task<bool> UpdateAsync(Guid id, Request request);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ChangeStatusAsync(Guid id, RequestStatus status);
}