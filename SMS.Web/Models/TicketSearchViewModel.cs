
using Common.Extensions;
using SMS.Data.Entities;

namespace SMS.Web.Models;

public class TicketSearchViewModel
{
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 10;
    public string Order { get; set; } = "id";
    public string Direction { get; set; } = "asc";

    // result set
    public Paged<Ticket> Tickets { get; set;} = new();

    // search options        
    public string Query { get; set; } = string.Empty;
    public TicketRange Range { get; set; } = TicketRange.open;
}

