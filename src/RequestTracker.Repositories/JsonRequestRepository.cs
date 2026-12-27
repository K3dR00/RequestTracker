using System.Text.Json;
using System.Text.Json.Serialization;
using RequestTracker.Models;

namespace RequestTracker.Repositories;

public class JsonRequestRepository : IRequestRepository
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonRequestRepository(string filePath)
    {
        _filePath = filePath;
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
    }

    private async Task<List<UserRequest>> ReadAllAsync()
    {
        if (!File.Exists(_filePath)) return new List<UserRequest>();
        await using var fs = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<UserRequest>>(fs, _options)
               ?? new List<UserRequest>();
    }

    private async Task WriteAllAsync(List<UserRequest> items)
    {
        await using var fs = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(fs, items, _options);
    }

    public async Task<List<UserRequest>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try { return await ReadAllAsync(); }
        finally { _lock.Release(); }
    }

    public async Task<UserRequest?> GetByIdAsync(Guid id)
        => (await GetAllAsync()).FirstOrDefault(r => r.Id == id);

    public async Task AddAsync(UserRequest request)
    {
        await _lock.WaitAsync();
        try
        {
            var all = await ReadAllAsync();
            all.Add(request);
            await WriteAllAsync(all);
        }
        finally { _lock.Release(); }
    }

    public async Task UpdateAsync(UserRequest request)
    {
        await _lock.WaitAsync();
        try
        {
            var all = await ReadAllAsync();
            var idx = all.FindIndex(r => r.Id == request.Id);
            if (idx >= 0) all[idx] = request;
            await WriteAllAsync(all);
        }
        finally { _lock.Release(); }
    }

    public async Task DeleteAsync(Guid id)
    {
        await _lock.WaitAsync();
        try
        {
            var all = await ReadAllAsync();
            all.RemoveAll(r => r.Id == id);
            await WriteAllAsync(all);
        }
        finally { _lock.Release(); }
    }
}
