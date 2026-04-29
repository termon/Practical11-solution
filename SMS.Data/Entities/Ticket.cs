using System.ComponentModel.DataAnnotations;

namespace SMS.Data.Entities;

// used in ticket search feature
public enum TicketRange { open, closed, all }

public class Ticket
{
    public int Id { get; set; }

    [StringLength(100, MinimumLength = 5)]
    public string Issue { get; set; } = string.Empty;
     public string Resolution { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    public DateTime? ResolvedOn { get; set; }
    public bool Active => ResolvedOn == null;

    // ticket owned by a student
    public int StudentId { get; set; }      // foreign key
    public Student? Student { get; set; }   // navigation property
} 
