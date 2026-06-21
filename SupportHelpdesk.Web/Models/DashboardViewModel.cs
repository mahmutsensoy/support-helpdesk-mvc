namespace SupportHelpdesk.Web.Models;

public class DashboardViewModel
{
    public int OpenCount { get; set; }
    public int InProgressCount { get; set; }
    public int ClosedCount { get; set; }
    public List<Ticket> RecentTickets { get; set; } = new();
}
