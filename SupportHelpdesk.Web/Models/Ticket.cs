using System.ComponentModel.DataAnnotations;

namespace SupportHelpdesk.Web.Models;

public class Ticket
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık gerekli.")]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama gerekli.")]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Talep eden adı gerekli.")]
    [StringLength(80)]
    [Display(Name = "Talep Eden")]
    public string Requester { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Acik;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }
}
