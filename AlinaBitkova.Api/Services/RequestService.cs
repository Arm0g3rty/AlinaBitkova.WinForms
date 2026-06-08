using AlinaBitkova.Api.Models;
using AlinaBitkova.Api.Repositories;

namespace AlinaBitkova.Api.Services;

public class RequestService : IRequestService
{
    private readonly IRequestRepository _repository;

    public RequestService(IRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Request>> GetAllAsync() => await _repository.GetAllAsync();

    public async Task<Request?> GetByIdAsync(Guid id) => await _repository.GetByIdAsync(id);

    public async Task<Request> CreateAsync(Request request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Тема обязательна");
        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Описание обязательно");
        if (string.IsNullOrWhiteSpace(request.AuthorName))
            throw new ArgumentException("Имя автора обязательно");

        request.Id = Guid.NewGuid();
        request.CreatedAt = DateTime.Now;
        request.Status = RequestStatus.New;

        await _repository.AddAsync(request);
        return request;
    }

    public async Task<bool> UpdateAsync(Guid id, Request request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;

        request.Id = id;
        request.CreatedAt = existing.CreatedAt;
        await _repository.UpdateAsync(request);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(Guid id, RequestStatus status)
    {
        var request = await _repository.GetByIdAsync(id);
        if (request == null) return false;
        request.Status = status;
        await _repository.UpdateAsync(request);
        return true;
    }
}