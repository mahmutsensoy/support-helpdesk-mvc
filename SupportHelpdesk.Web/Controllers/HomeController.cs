using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SupportHelpdesk.Web.Models;
using SupportHelpdesk.Web.Services;

namespace SupportHelpdesk.Web.Controllers;

public class HomeController : Controller
{
    private readonly JsonDataService _data;

    public HomeController(JsonDataService data)
    {
        _data = data;
    }

    public IActionResult Index()
    {
        var tickets = _data.GetTickets();

        var model = new DashboardViewModel
        {
            OpenCount = tickets.Count(t => t.Status == TicketStatus.Acik),
            InProgressCount = tickets.Count(t => t.Status == TicketStatus.Islemde),
            ClosedCount = tickets.Count(t => t.Status == TicketStatus.Kapali),
            RecentTickets = tickets
                .OrderByDescending(t => t.CreatedAt)
                .Take(5)
                .ToList()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
