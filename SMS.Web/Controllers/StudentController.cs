
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SMS.Data.Entities;
using SMS.Data.Services;
using SMS.Web.Models;

namespace SMS.Web.Controllers;

[Authorize]
public class StudentController : BaseController
{
    private IStudentService svc;

    public StudentController(IStudentService _svc)
    {
        svc = _svc;
    }

    // GET /student
    public ActionResult Index(int page=1, int size=10, string order="id", string direction="asc")
    {
        var paged = svc.GetStudents(page, size, order, direction);      
        return View(paged);
    }

    // GET /student/details/{id}
    public IActionResult Details(int id)
    {
        // retrieve the student with specifed id from the service
        var s = svc.GetStudent(id);
      
        if (s is null) {
            Alert($"Student {id} Not Found..", AlertType.warning);
            return RedirectToAction(nameof(Index));
        }
        // pass student as parameter to the view
        return View(s);
    }

    // GET: /student/create
    [Authorize(Roles="admin")]
    public IActionResult Create()
    {
        // display blank form to create a student
        return View();
    }

    // POST /student/create
    [HttpPost]
    [Authorize(Roles="admin")]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentViewModel s)
    {
    
        // complete POST action to add student
        if (ModelState.IsValid)
        {
            // call service AddStudent method using data in s
            var student = svc.AddStudent(s.ToStudent(base64Photo: false));
            if (student is not null)
            {
                Alert($"Student created..", AlertType.success);
                return RedirectToAction(nameof(Details), new { Id = student.Id});
            }
            return RedirectToAction(nameof(Index));  
        }
        
        // redisplay the form for editing as there are validation errors
        return View(s);
    }

    // GET /student/edit/{id}
    [Authorize(Roles="admin,support")]
    public IActionResult Edit(int id)
    {
        // load the student using the service
        var s = svc.GetStudent(id);

        // check if s is null and return NotFound()
        if (s is null)
        {
            Alert($"Student {id} Not Found..", AlertType.warning);           
            return RedirectToAction(nameof(Index));
        }  

        // pass student to view for editing
        var vm = StudentViewModel.FromStudent(s);
        return View(vm);
    }

    // POST /student/edit/{id}
    [HttpPost]
    [Authorize(Roles="admin,support")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, StudentViewModel s)
    {
        // complete POST action to save student changes
        if (ModelState.IsValid)
        {
             var student = svc.UpdateStudent(id, s.ToStudent(base64Photo: false));
            if (student is not null)
            {
                Alert($"Student updated..", AlertType.info);
            } 
            else
            {
                 Alert($"Student could not be updated..", AlertType.warning);
            }

            // redirect back to view the student details
            return RedirectToAction(nameof(Details), new { Id = id });
        }

        // redisplay the form for editing as validation errors
        return View(s);
    }

    // GET /student/delete/{id}
    // No longer required as we are using a modal for deletion confirmation - see Details.cshtml

    // POST /student/delete/{id}
    [HttpPost]
    [Authorize(Roles="admin")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirm(int id)
    {
        // delete student via service
        var deleted = svc.DeleteStudent(id);
        // add success / failure Alert
        if (deleted)
        {
            Alert("Student Deleted Successfully", AlertType.info);
        }
        else
        {
            Alert("Student Could Not be Deleted..", AlertType.warning);            
        }  
        
        // redirect to the index view
        return RedirectToAction(nameof(Index));
    }

    // used by remote validator to verify email address is available for student creation
    [AcceptVerbs("GET", "POST")]
    public IActionResult VerifyEmailAddress(string email, int id)
    {
        var s = svc.GetStudentByEmail(email);
        // reject duplicates, but allow the current student's existing email during edit
        if (s != null && (id == 0 || s.Id != id))
        {
            return Json(false); 
        }
        return Json(true);
    }

    // ============== Student ticket management ==============

    // GET /student/ticketdetails/{id}
    public IActionResult TicketDetails(int id)
    {
        var ticket = svc.GetTicket(id);
        if (ticket is null)
        {
            Alert("Ticket not found", AlertType.warning);
            return RedirectToAction(nameof(Index));
        }
        return View(ticket);
    }

    // GET /student/ticketcreate/{id}
    [Authorize(Roles="admin, support")]
    public IActionResult TicketCreate(int id)
    {
        var s = svc.GetStudent(id);
        if (s == null)
        {
            Alert($"Student {id} Not Found..", AlertType.warning);
            return RedirectToAction(nameof(Index));     
        }

        // create a ticket view model and set foreign key
        var ticket = new Ticket { StudentId = id }; 
        // render blank form
        return View( ticket );
    }

    // POST /student/ticketcreate/{id}
    [HttpPost]
    [Authorize(Roles="admin, support")]
    [ValidateAntiForgeryToken]
    public IActionResult TicketCreate([Bind("StudentId, Issue")]Ticket t)
    {        
        if (ModelState.IsValid)
        {           
            var ticket = svc.CreateTicket(t);
            if (ticket is null)
            {
                // TBC - replace with Alert and Redirect
                Alert($"Ticket Could not be Created..", AlertType.warning);
                return RedirectToAction(nameof(Index));  
            }  

            // redirect to display student - note how Id is passed
            return RedirectToAction(nameof(Details), new { Id = ticket.StudentId } );
        }

        // redisplay the form for editing
        return View(t);
    }

    // GET /student/ticketdelete/{id}
    // No longer required as we are using a modal for deletion confirmation - see TicketDetails.cshtml

    
    // POST /student/ticketdeleteconfirm/{id}
    [HttpPost]
    [Authorize(Roles="admin, support")]
    [ValidateAntiForgeryToken]
    public IActionResult TicketDeleteConfirm(int id)
    {
        var t = svc.GetTicket(id);
        if (t is null)
        {
            Alert($"Ticket {id} Not found..", AlertType.warning);
            return RedirectToAction(nameof(Index));
        }

        // delete ticket via service
        var deleted = svc.DeleteTicket(id);

        // add success/failure alert 
        if (deleted)
        {
            Alert($"Ticket {id} Deleted..", AlertType.info);
        } 
        else
        {
            Alert($"Student {id} Could Not be Deleted..", AlertType.warning);            
        } 
        
        // redirect to the index view
        return RedirectToAction(nameof(Details), new { Id = t.StudentId });
    }
}
