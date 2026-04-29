using System.ComponentModel.DataAnnotations;
using Common.Validators;

namespace SMS.Data.Entities;

public class Student
{
    public int Id { get; set; } // primary key -used to uniquely identify a student
    
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public string? Course { get; set; }

    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}",	ApplyFormatInEditMode = true)]
    [DataType(DataType.Date)]
    public DateTime Dob { get; set; } = DateTime.MinValue;
    public int Age => (DateTime.Now - Dob).Days / 365;
    
    [Range(0,100)]
    public double Grade { get; set; }

    [UrlResource]
    public string? PhotoUrl { get; set; }

    // 1-M Relationship with Ticket
    public IList<Ticket> Tickets { get; set; } = new List<Ticket>();

    // readonly property
    public string Classification => Grade switch
    {
        < 50 => "Fail",
        < 70 => "Pass",
        < 80 => "Commendation",
        _    => "Distinction"
    };

}
