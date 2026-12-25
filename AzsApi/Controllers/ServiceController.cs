using AzsApi.Models;
using AzsApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AzsApi.Controllers;

[ApiController]
[Route("api/service")]
public class ServiceController : ControllerBase
{
    private readonly IKlientyService _klientyService;
    private readonly IClientService _clientService;

    public ServiceController(IKlientyService klientyService, IClientService clientService)
    {
        _klientyService = klientyService;
        _clientService = clientService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetAll()
    {
        var klienty = await _klientyService.GetAllAsync();
        return Ok(klienty.Select(k => new Client
        {
            KartSchet = k.KartSchet,
            Fio = k.Fio,
            Adres = k.Adres,
            Telefon = k.Telefon
        }).ToList());
    }

    // Запрос списка клиентов по адресу из настройки ClientService:Url
    [HttpGet("remote")]
    public async Task<ActionResult<IEnumerable<Client>>> GetRemote()
    {
        try
        {
            var list = await _clientService.get();
            if (list == null) return NotFound("Пустой ответ от сервиса");
            return Ok(list);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                $"Сервис недоступен: {ex.Message}");
        }
        catch (System.Text.Json.JsonException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                $"Ошибка разбора ответа: {ex.Message}");
        }
    }
}
