namespace AzsApi.Models;

// Модель клиента для ответа /api/service и десериализации из JSON через HttpClient
public class Client
{
    public string KartSchet { get; set; } = "";

    public string Fio { get; set; } = "";

    public string Adres { get; set; } = "";

    public string Telefon { get; set; } = "";
}
