using Microsoft.AspNetCore.Mvc;

using SMS.Web.Models;
using SMS.Data.Entities;
using SMS.Data.Services;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace SMS.Web.Controllers;

[Authorize]
public class TicketController : BaseController
{
    private readonly IStudentService svc;
    public TicketController(IStudentService _svc)
    {
        svc = _svc;
    }

    // GET /ticket/index
    [Authorize(Roles="admin,support")]
    public IActionResult Index(TicketSearchViewModel search)
    {                  
        // call service method to search for tickets using the Range and Query properties from the viewmodel and set the result to the Tickets property of the viewmodel
        search.Tickets = svc.SearchTickets(search.Page, search.Size, search.Order, search.Direction, search.Range, search.Query);
              
        return View(search);
    } 

     // GET/ticket/{id}
    public IActionResult Details(int id)
    {
        var ticket = svc.GetTicket(id);
        if (ticket is null)
        {
            Alert("Ticket Not Found", AlertType.warning);  
            return RedirectToAction(nameof(Index));             
        }

        return View("Details",ticket);
    }

    // GET /ticket/create
    public IActionResult Create()
    {
        // get list of students using service
        var students = svc.GetStudents();

        var vm = new CreateTicketViewModel
        {
            // populate select list property using list of students
            Students = new SelectList(students, "Id", "Name")
        };

        // render blank form passing view model as a a parameter
        return View(vm);
    }

    // POST /ticket/create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateTicketViewModel m)
    {
        // check if modelstate is valid and create ticket, display success alert and redirect to index
        if (ModelState.IsValid)
        {
            var ticket = svc.CreateTicket(new Ticket { StudentId = m.StudentId, Issue = m.Issue });

            if (ticket is null)
            {
                Alert("Ticket not created", AlertType.warning);
            }
            else
            {
                Alert("Ticket Created", AlertType.success);
            }
            return RedirectToAction(nameof(Index));
        }

        // before sending viewmodel back (due to validation issues) repopulate the select list            
        m.Students = new SelectList(svc.GetStudents(), "Id", "Name", m.StudentId);

        return View(m);
    }

     // GET /ticket/close
    [Authorize(Roles="admin,support")]
    public IActionResult Close(int id)
    {
        var ticket = svc.GetTicket(id);
        if (ticket is null)
        {
            Alert("Ticket not found", AlertType.warning);
            return RedirectToAction(nameof(Index));
        }
        if (!ticket.Active)
        {
            Alert($"Ticket {id} is already closed", AlertType.warning);
            return RedirectToAction(nameof(Details), new { id });
        }

        // create view model
        var m = new CloseTicketViewModel
        {
            TicketId = ticket.Id,
            // ? safely reads Student.Name when Student exists, and ?? falls back to an empty string if it does not.
            StudentName = ticket.Student?.Name ?? string.Empty,
            CreatedOn = ticket.CreatedOn,
            Issue = ticket.Issue,
            ResolvedOn = DateTime.Now
        };

        // display close ticket form
        return View(m);
    }

    // POST /ticket/close/{id}
    [HttpPost]
    [Authorize(Roles="admin,support")]
    [ValidateAntiForgeryToken]
    public IActionResult Close(int id, CloseTicketViewModel m)
    {
        var ticket = svc.GetTicket(id);
        if (ticket is null || !ticket.Active)
        {
            Alert($"Ticket {id} not found or already closed", AlertType.warning);
            return RedirectToAction(nameof(Index));
        }

        if (ModelState.IsValid)
        {
            // TBC - call service to close ticket
            var closedTicket = svc.CloseTicket(id, m.Resolution, m.ResolvedOn);
            // TBC - display success or failure alert based on service method return value and redirect to index
            if (closedTicket is null)
            {
                Alert($"Ticket {id} could not be closed", AlertType.warning);
            }
            else
            {
                Alert($"Ticket {id} Closed", AlertType.success);
            }
            return RedirectToAction(nameof(Index));
        }

        // before sending viewmodel back (due to validation issues)
        // TicketId comes from the route, and StudentName/CreatedOn/Issue are display-only,
        // so they must be repopulated before redisplaying the form after validation fails.
        m.TicketId = id;
        m.StudentName = ticket.Student?.Name ?? string.Empty;
        m.CreatedOn = ticket.CreatedOn;
        m.Issue = ticket.Issue;

        return View(m);       
    }

    // POST /ticket/open/{id}
    [HttpPost]
    [Authorize(Roles="admin,support")]
    public IActionResult Open(int id)
    {
        // load ticket to be re-opened
        var ticket = svc.OpenTicket(id);
        if (ticket is null || ticket.Active)
        {
            Alert($"Ticket {id} not found or already open", AlertType.warning);
            return RedirectToAction(nameof(Index));
        }

        Alert($"Ticket {id} opened", AlertType.info);
        return RedirectToAction(nameof(Details), new { Id = id });        
    }

}
