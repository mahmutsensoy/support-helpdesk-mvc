using Microsoft.AspNetCore.Mvc;
using SupportHelpdesk.Web.Models;
using SupportHelpdesk.Web.Services;

namespace SupportHelpdesk.Web.Controllers;

public class TicketsController : Controller
{
    private readonly JsonDataService _data;

    public TicketsController(JsonDataService data)
    {
        _data = data;
    }

    public IActionResult Index()
    {
        var tickets = _data.GetTickets()
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        return View(tickets);
    }

    public IActionResult Details(int id)
    {
        var ticket = _data.GetTicket(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(ticket);
    }

    public IActionResult Create()
    {
        return View(new Ticket());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Ticket ticket)
    {
        if (!ModelState.IsValid)
        {
            return View(ticket);
        }

        _data.SaveTicket(ticket);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var ticket = _data.GetTicket(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Ticket ticket)
    {
        if (id != ticket.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(ticket);
        }

        _data.SaveTicket(ticket);
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult Delete(int id)
    {
        var ticket = _data.GetTicket(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return View(ticket);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _data.DeleteTicket(id);
        return RedirectToAction(nameof(Index));
    }
}
