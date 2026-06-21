using System.ComponentModel.DataAnnotations;

namespace SupportHelpdesk.Web.Models;

public enum TicketStatus
{
    [Display(Name = "Açık")]
    Acik,

    [Display(Name = "İşlemde")]
    Islemde,

    [Display(Name = "Kapalı")]
    Kapali
}
