using System.Text.Json;
using SupportHelpdesk.Web.Models;

namespace SupportHelpdesk.Web.Services;

public class JsonDataService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly string _dataPath;
    private readonly object _lock = new();

    public JsonDataService(IWebHostEnvironment env)
    {
        _dataPath = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(_dataPath);
    }

    private string TicketsFile => Path.Combine(_dataPath, "tickets.json");
    private string ArticlesFile => Path.Combine(_dataPath, "articles.json");

    public List<Ticket> GetTickets()
    {
        lock (_lock)
        {
            return ReadList<Ticket>(TicketsFile);
        }
    }

    public Ticket? GetTicket(int id)
    {
        return GetTickets().FirstOrDefault(t => t.Id == id);
    }

    public void SaveTicket(Ticket ticket)
    {
        lock (_lock)
        {
            var tickets = ReadList<Ticket>(TicketsFile);

            if (ticket.Id == 0)
            {
                ticket.Id = tickets.Count > 0 ? tickets.Max(t => t.Id) + 1 : 1;
                ticket.CreatedAt = DateTime.Now;
                tickets.Add(ticket);
            }
            else
            {
                var index = tickets.FindIndex(t => t.Id == ticket.Id);
                if (index >= 0)
                {
                    ticket.UpdatedAt = DateTime.Now;
                    tickets[index] = ticket;
                }
            }

            WriteList(TicketsFile, tickets);
        }
    }

    public void DeleteTicket(int id)
    {
        lock (_lock)
        {
            var tickets = ReadList<Ticket>(TicketsFile);
            tickets.RemoveAll(t => t.Id == id);
            WriteList(TicketsFile, tickets);
        }
    }

    public List<Article> GetArticles()
    {
        lock (_lock)
        {
            return ReadList<Article>(ArticlesFile);
        }
    }

    public Article? GetArticle(int id)
    {
        return GetArticles().FirstOrDefault(a => a.Id == id);
    }

    private List<T> ReadList<T>(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();
    }

    private void WriteList<T>(string filePath, List<T> items)
    {
        var json = JsonSerializer.Serialize(items, JsonOptions);
        File.WriteAllText(filePath, json);
    }
}
