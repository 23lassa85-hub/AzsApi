using System.Net.Http.Json;
using AzsApi.Models;

namespace AzsApi.Services;

public interface IClientService
{
    Task<List<Client>> get();
}

// Получение клиентов через HTTP-запрос к сервису
public class ClientService : IClientService
{
    private readonly HttpClient _client;
    private readonly string _url;

    public ClientService(HttpClient client, IConfiguration configuration)
    {
        _client = client;
        _url = configuration["ClientService:Url"] ?? "https://localhost:7034/api/service";
    }

    public async Task<List<Client>> get()
    {
        var list = await _client.GetFromJsonAsync<List<Client>>(_url);
        if (list != null) return list;
        return null!;
    }
}
