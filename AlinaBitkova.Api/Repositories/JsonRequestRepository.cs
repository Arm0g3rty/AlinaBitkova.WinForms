using System.Text.Json;
using System.Text;
using System.Text.Unicode; 
using System.Text.Json.Serialization;
using AlinaBitkova.Api.Models;

namespace AlinaBitkova.Api.Repositories;

public class JsonRequestRepository : IRequestRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public JsonRequestRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<Request>> GetAllAsync()
    {
        if (!File.Exists(_filePath)) return new List<Request>();
        var json = await File.ReadAllTextAsync(_filePath);
        if (string.IsNullOrWhiteSpace(json)) return new List<Request>();
        return JsonSerializer.Deserialize<List<Request>>(json, _options) ?? new List<Request>();
    }

    public async Task<Request?> GetByIdAsync(Guid id)
    {
        var requests = await GetAllAsync();
        return requests.FirstOrDefault(r => r.Id == id);
    }

    public async Task AddAsync(Request request)
    {
        var requests = await GetAllAsync();
        requests.Add(request);
        await SaveAllAsync(requests);
    }

    public async Task UpdateAsync(Request request)
    {
        var requests = await GetAllAsync();
        var index = requests.FindIndex(r => r.Id == request.Id);
        if (index >= 0)
        {
            requests[index] = request;
            await SaveAllAsync(requests);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var requests = await GetAllAsync();
        requests.RemoveAll(r => r.Id == id);
        await SaveAllAsync(requests);
    }

    private async Task SaveAllAsync(List<Request> requests)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var json = JsonSerializer.Serialize(requests, _options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}