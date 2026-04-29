using System.ComponentModel.DataAnnotations;

namespace SMS.Web.Models;

public class CloseTicketViewModel
{
    public int TicketId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public string Issue { get; set; } = string.Empty;

    [StringLength(100, MinimumLength = 5)]
    public string Resolution { get; set; } = string.Empty;

    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}",  ApplyFormatInEditMode = true)]
    [DataType(DataType.DateTime)]
    public DateTime ResolvedOn { get; set; } = DateTime.Now;
}
