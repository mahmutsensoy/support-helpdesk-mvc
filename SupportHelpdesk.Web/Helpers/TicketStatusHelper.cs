using SupportHelpdesk.Web.Models;

namespace SupportHelpdesk.Web.Helpers;

public static class TicketStatusHelper
{
    public static string GetLabel(TicketStatus status) => status switch
    {
        TicketStatus.Acik => "Açık",
        TicketStatus.Islemde => "İşlemde",
        TicketStatus.Kapali => "Kapalı",
        _ => status.ToString()
    };

    public static string GetBadgeClass(TicketStatus status) => status switch
    {
        TicketStatus.Acik => "status-badge status-open",
        TicketStatus.Islemde => "status-badge status-progress",
        TicketStatus.Kapali => "status-badge status-closed",
        _ => "status-badge"
    };
}
