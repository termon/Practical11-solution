
using Common.Extensions;
using SMS.Data.Entities;
	
namespace SMS.Data.Services;

// This interface describes the operations that a StudentService class should implement
public interface IStudentService
{
    // Initialise the repository (database)  
    void Initialise();
    
    // ---------------- Student Management --------------
    IList<Student> GetStudents();
    Paged<Student> GetStudents(int page, int size, string order, string direction);

    Student? GetStudent(int id);
    Student? AddStudent(Student s);
    Student? UpdateStudent(int id, Student updated);  
    bool DeleteStudent(int id);

    // new interface method
    Student? GetStudentByEmail(string email);
  
    // ---------------- Ticket Management ---------------
    Ticket? CreateTicket(Ticket t);
    Ticket? GetTicket(int id);
    Ticket? UpdateTicket(int id, Ticket updated);
    Ticket? CloseTicket(int id, string resolution, DateTime resolvedOn);
    Ticket? OpenTicket(int id);
    bool   DeleteTicket(int id);
    IList<Ticket> GetTickets();
    IList<Ticket> GetOpenTickets();  
    IList<Ticket> SearchTickets(TicketRange range, string? query=null);
    Paged<Ticket> SearchTickets(int page, int size, string order, string direction, TicketRange range, string? query=null);

}
