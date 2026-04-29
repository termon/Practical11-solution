using Microsoft.EntityFrameworkCore;
using SMS.Data.Entities;
using SMS.Data.Repository;
using Common.Security;
using Common.Extensions;
using Common.Services;

namespace SMS.Data.Services;

public class StudentServiceDb : IStudentService
{
    private readonly DataContext db;

    public StudentServiceDb(DataContext context)
    {
        db = context;
    }

    public void Initialise()
    {
        db.Initialise(); // recreate database
    }

    // -------- Student Related Operations ------------

    // retrieve list of Students
    public IList<Student> GetStudents()
    {
        return db.Students.ToList();
    }

    public Paged<Student> GetStudents(int page, int size, string order, string direction)
    {
        var normalizedOrder = order.Trim().ToLowerInvariant();
        var normalizedDirection = direction.Trim().ToLowerInvariant() == "desc" ? "desc" : "asc";

        IQueryable<Student> query = db.Students;

        query = (normalizedOrder, normalizedDirection) switch
        {
            ("name", "desc") => query.OrderByDescending(s => s.Name),
            ("name", _) => query.OrderBy(s => s.Name),
            ("course", "desc") => query.OrderByDescending(s => s.Course),
            ("course", _) => query.OrderBy(s => s.Course),
            ("dob", "desc") => query.OrderByDescending(s => s.Dob),
            ("dob", _) => query.OrderBy(s => s.Dob),
            ("id", "desc") => query.OrderByDescending(s => s.Id),
            _ => query.OrderBy(s => s.Id)
        };

        return query.ToPaged(page, size);
    }


    // Retrive student by Id 
    public Student? GetStudent(int id)
    {
        return db.Students
                .Include(s => s.Tickets.OrderByDescending(t => t.CreatedOn))
                .FirstOrDefault(s => s.Id == id);
    }

    // Add a new student
    public Student? AddStudent(Student student)
    {
        // check if student with email exists            
        var exists = GetStudentByEmail(student.Email);
        if (exists != null)
        {
            return null;
        } 
        // check if student grade is valid  
        if (student.Grade < 0 || student.Grade > 100)
        {
            return null;
        }

        // create new student
        var s = new Student
        {
            Name = student.Name,
            Course = student.Course,
            Email = student.Email,
            Dob = student.Dob,
            Grade = student.Grade,
            PhotoUrl = student.PhotoUrl
        };
        db.Students.Add(s); // add student to the list
        db.SaveChanges();
        return s; // return newly added student
    }

    // Delete the student identified by Id returning true if 
    // deleted and false if not found
    public bool DeleteStudent(int id)
    {
        var s = GetStudent(id);
        if (s == null)
        {
            return false;
        }

        FileManager.DeleteFile(s.PhotoUrl); // delete photo if exists
        db.Students.Remove(s);              // delete student from database
        db.SaveChanges();
        return true;
    }

    // Update the student with the details in updated 
    public Student? UpdateStudent(int id, Student updated)
    {
        // verify the student exists 
        var student = GetStudent(id);
        if (student == null)
        {
            return null;
        }
        // now verify email is still unique
        var exists = GetStudentByEmail(updated.Email);
        if (exists != null && exists.Id != updated.Id)
        {
            return null;
        }

        // verify grade is valid
        if (updated.Grade < 0 || updated.Grade > 100)
        {
            return null;
        }

        // check if photo has changed and delete old photo if it has
        if (student.PhotoUrl != updated.PhotoUrl)
        {
            // delete old photo if exists
            FileManager.DeleteFile(student.PhotoUrl);
        }

        // update the details of the student retrieved and save
        student.Name = updated.Name;
        student.Email = updated.Email;
        student.Course = updated.Course;
        student.Dob = updated.Dob;
        student.Grade = updated.Grade;
        student.PhotoUrl = updated.PhotoUrl;

        db.SaveChanges();
        return student;
    }

    public Student? GetStudentByEmail(string email)
    {
        return db.Students.FirstOrDefault(s => s.Email == email);
    }

    // ===================== Ticket Management ==========================
    public Ticket? CreateTicket(Ticket t)
    {
        var student = GetStudent(t.StudentId);
        if (student == null) return null;

        var ticket = new Ticket
        {
            // Id created by Database
            Issue = t.Issue,
            StudentId = t.StudentId,
            // set by default in model but we can override here if required
            CreatedOn = t.CreatedOn
        };
        db.Tickets.Add(ticket);
        db.SaveChanges(); // write to database
        return ticket;
    }

    public Ticket? GetTicket(int id)
    {
        // return ticket and related student or null if not found
        return db.Tickets
                    .Include(t => t.Student)
                    .FirstOrDefault(t => t.Id == id);
    }

    public Ticket? UpdateTicket(int id, Ticket updated)
    {
        var ticket = GetTicket(id);
        if (ticket == null) return null;

        var student = GetStudent(updated.StudentId);
        if (student == null) return null;

        ticket.StudentId = updated.StudentId;
        ticket.Issue = updated.Issue;

        db.SaveChanges();
        return ticket;
    }
 
    public Ticket? CloseTicket(int id, string resolution, DateTime resolvedOn)
    {
        var ticket = GetTicket(id);
        // if ticket does not exist or is already closed return null
        if (ticket == null || !ticket.Active) return null;

        // ticket exists and is active so close and add resolution
        ticket.ResolvedOn = resolvedOn;
        ticket.Resolution = resolution;
        
        db.SaveChanges(); // write to database
        return ticket;
    }

    public Ticket? OpenTicket(int id)
    {
        // return ticket or null if not found
        var ticket = GetTicket(id);

        // if ticket does not exist or is already active return null
        if (ticket == null || ticket.Active) return null;
        
        // ticket exists and is inactive so reopen
        ticket.ResolvedOn = null;
        
        db.SaveChanges(); // write to database
        return ticket;
    }

    public bool DeleteTicket(int id)
    {
        // find ticket
        var ticket = GetTicket(id);
        if (ticket == null) return false;
        
        // remove ticket 
        db.Tickets.Remove(ticket);
        db.SaveChanges();
        return true;
    }

    // Retrieve all tickets and the student associated with the ticket
    public IList<Ticket> GetTickets()
    {
        return db.Tickets
                .Include(t => t.Student)
                .OrderBy(t => t.ResolvedOn != null)
                .ThenByDescending(t => t.CreatedOn)
                .ToList();
    }

    // Retrieve all open tickets (ResolvedOn == null)
    public IList<Ticket> GetOpenTickets()
    {
        // return open (active) tickets with associated students
        return db.Tickets
                    .Include(t => t.Student) 
                    .Where(t => t.ResolvedOn == null)
                    .OrderByDescending(t => t.CreatedOn)
                    .ToList();
    } 

    // perform a search of the tickets based on an optional query and an active range 'all', 'open', 'closed'
    public IList<Ticket> SearchTickets(TicketRange range, string? query=null) 
    {
        // ensure query is not null and convert to lowercase    
        query = query == null ? "" : query.ToLower();

        // search ticket issue, active status and student name
        return db.Tickets
                .Include(t => t.Student)
                .OrderByDescending(t => t.CreatedOn)
                .Where(t => (
                        t.Issue.ToLower().Contains(query) || 
                        t.Resolution.ToLower().Contains(query) ||  
                        t.Student!.Name.ToLower().Contains(query) 
                    ) && (
                        range == TicketRange.open && t.ResolvedOn == null || 
                        range == TicketRange.closed && t.ResolvedOn != null || 
                        range == TicketRange.all
                    )
                ).ToList();           
    }

    public Paged<Ticket> SearchTickets(int page, int size, string order, string direction, TicketRange range, string? query=null) 
    {
        // ensure query is not null and convert to lowercase    
        query = query == null ? "" : query.ToLower();
        var normalizedOrder = order.Trim().ToLowerInvariant();
        var normalizedDirection = direction.Trim().ToLowerInvariant() == "desc" ? "desc" : "asc";

        // search ticket issue, active status and student name
        IQueryable<Ticket> search = db.Tickets
                .Include(t => t.Student)
                .Where(t => (
                        t.Issue.ToLower().Contains(query) || 
                        t.Resolution.ToLower().Contains(query) ||  
                        t.Student!.Name.ToLower().Contains(query) 
                    ) && (
                        range == TicketRange.open && t.ResolvedOn == null || 
                        range == TicketRange.closed && t.ResolvedOn != null || 
                        range == TicketRange.all
                    ));

        search = (normalizedOrder, normalizedDirection) switch
        {
            ("issue", "desc") => search.OrderByDescending(t => t.Issue),
            ("issue", _) => search.OrderBy(t => t.Issue),
            ("student", "desc") => search.OrderByDescending(t => t.Student!.Name),
            ("student", _) => search.OrderBy(t => t.Student!.Name),
            ("createdon", "desc") => search.OrderByDescending(t => t.CreatedOn),
            ("createdon", _) => search.OrderBy(t => t.CreatedOn),
            ("resolvedon", "desc") => search.OrderByDescending(t => t.ResolvedOn),
            ("resolvedon", _) => search.OrderBy(t => t.ResolvedOn),
            ("id", "desc") => search.OrderByDescending(t => t.Id),
            _ => search.OrderBy(t => t.Id)
        };

        return search.ToPaged(page, size);           
    }

}
