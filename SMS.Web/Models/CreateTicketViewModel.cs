using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SMS.Web.Models;
public class CreateTicketViewModel
{
    //public int Id { get; set; }

    // selectlist of students (id, name)       
    public SelectList Students { set; get; } = new SelectList(Enumerable.Empty<SelectListItem>());

    [Range(1,int.MaxValue, ErrorMessage = "Please Select a student")]
    [Display(Name = "Select Student")]
    public int StudentId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string Issue { get; set; } = string.Empty;

}
