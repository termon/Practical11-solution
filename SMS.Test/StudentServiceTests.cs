
using Xunit;
using SMS.Data.Entities;
using SMS.Data.Repository;
using SMS.Data.Services;

namespace SMS.Test;


[Collection("Sequential")]
public class StudentServiceTests
{
    private readonly IStudentService svc;

    public StudentServiceTests()
    {        
        // First, create a new in-memory DataContext for testing
        var context = DataContextFactory.CreateTestContext();

        // Now construct the StudentServiceDb with this context
        svc = new StudentServiceDb(context);
        //svc = new StudentServiceList(); // switch to List service for testing
    }
    
    // =========================== GET ALL STUDENT TESTS =================================

    [Fact] 
    public void GetAllStudents_WhenNoneExist_ShouldReturn0()
    {
        // act 
        var students = svc.GetStudents();
        var count = students.Count;

        // assert
        Assert.Equal(0, count);
    }

    [Fact]
    public void GetStudents_With2Added_ShouldReturnCount2()
    {
        // arrange       
        var s1 = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0 }
        );
        var s2 = svc.AddStudent(
            new Student { Name="YYY", Course="Engineering", Email="yyy@email.com", Dob = new DateTime(2003,1,1), Grade=0 }
        );       

        // act
        var students = svc.GetStudents();
        var count = students.Count;

        // assert
        Assert.Equal(2, count);
    }

    // =========================== GET SINGLE STUDENT TESTS =================================

    [Fact] 
    public void GetStudent_WhenNoneExist_ShouldReturnNull()
    {
        // act 
        var student = svc.GetStudent(1); // non existent student

        // assert
        Assert.Null(student);
    }

    [Fact] 
    public void GetStudent_WhenValidStudentAdded_ReturnsThatStudent()
    {
        // arrange
        var created = svc.AddStudent(new Student {
            Name = "XXX",
            Course = "Computing",
            Email = "xxx@email.com",
            Dob = new DateTime(2000,1,1),
            Grade = 0
        });

        Assert.NotNull(created);           // assert before use
      
        // act
        var result = svc.GetStudent(created.Id);

        // assert
        Assert.NotNull(result);            // again, assert before use
        
        Assert.Equal(created.Id, result.Id);
    }

    [Fact] 
    public void GetStudentByEmail_WhenAdded_ShouldReturnStudent()
    {
        // arrange 
         var created = svc.AddStudent(new Student {
            Name = "XXX",
            Course = "Computing",
            Email = "xxx@email.com",
            Dob = new DateTime(2000,1,1),
            Grade = 0
        });

        Assert.NotNull(created);           // runtime + NRT signal
      
        // act
        var result = svc.GetStudentByEmail(created.Email);

        // assert
        Assert.NotNull(result);            // again, assert before use
        
        // assert
        Assert.Equal(created.Email, result.Email);
    }


    [Fact]
    public void GetStudents_Paged_ShouldReturnPageAndMetaData()
    {
        // arrange
        for (var i = 1; i <= 13; i++)
        {
            var student = new Student
            {
                Name = $"S{i}",
                Course = "Course",
                Email = $"s{i}@example.com",
                Dob = new DateTime(2000, 1, 1).AddYears(i),
                Grade = i
            };
            svc.AddStudent(student);
        }

        // act
        var page = svc.GetStudents(page: 2, size: 5, order: "id", direction: "asc");

        // assert
        Assert.Equal(13, page.TotalRows);
        Assert.Equal(2, page.CurrentPage);
        Assert.Equal(5, page.PageSize);
        Assert.Equal(3, page.TotalPages);
        Assert.Equal(5, page.Data.Count);
        Assert.Equal("S6", page.Data.First().Name);
        Assert.Equal("S10", page.Data.Last().Name);
    }

    // =========================== ADD STUDENT TESTS =================================

   [Fact]
    public void AddStudent_WhenValid_ShouldAddStudent()
    {
        // arrange - add new student
        var created = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0 }
        );
        
        Assert.NotNull(created); // assert before use
        
        // act - try to retrieve the newly added student
        var result = svc.GetStudent(created.Id);

        // assert - verify student returned and properties were set correctly        
        Assert.NotNull(result);      
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("XXX", result.Name);
        Assert.Equal("xxx@email.com", result.Email);
        Assert.Equal("Computing", result.Course);
        Assert.Equal( new DateTime(2000,1,1), result.Dob);
        Assert.Equal(0, result.Grade);
    }

    [Fact] // --- AddStudent Duplicate Test
    public void AddStudent_WhenDuplicateEmail_ShouldReturnNull()
    {
        // arrange
        svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=50 }
        );

        // act 
        var duplicate = svc.AddStudent(
            new Student { Name="YYY", Course="Maths", Email="xxx@email.com", Dob = new DateTime(1996,1,1), Grade=40 }
        );
        
        // assert
        Assert.Null(duplicate);       
    }


    [Fact] // --- AddStudent Invalid Grade Test
    public void AddStudent_WhenInvalidGrade_ShouldReturnNull()
    {
        // arrange

        // act 
        var added = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=120 }
        );
        
        // assert
        Assert.Null(added);
    }

    // =========================== UPDATE STUDENT TESTS =================================

    [Fact]
    public void UpdateStudent_ThatExists_ShouldSetAllProperties()
    {
        // arrange - create test student        
        var created = svc.AddStudent(
            new Student { Name="ZZZ", Course="Computing", Email="zzz@email.com",  Dob = new DateTime(2000,1,1), Grade=100,  PhotoUrl = "http://photo.com/zzz.jpg" }
        );

        Assert.NotNull(created); // assert before use
                              
        // act - update all student properties (except Id) 
        svc.UpdateStudent(   
            created.Id,        
            new Student {
                Id = created.Id, // use original Id
                Name = "XXX",
                Email = "xxx@email.com",
                Course = "Engineering",
                Dob = new DateTime(1980,1,1),
                Grade = 50,
                PhotoUrl = "http://photo.com/xxx.jpg"
            }
        ); 

       // reload updated student from database
        var updated = svc.GetStudent(created.Id);

        // assert - verify student was updated correctly           
        Assert.NotNull(updated);
        Assert.Equal(created.Name, updated.Name);
        Assert.Equal(created.Email, updated.Email);
        Assert.Equal(created.Course, updated.Course);
        Assert.Equal(created.Age, updated.Age);
        Assert.Equal(created.Grade, updated.Grade);
    }

    [Fact] // --- UpdateStudent Invalid Grade Test
    public void UpdateStudent_WhenInvalidGrade_ShouldReturnNull()
    {
        // arrange
        var created = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=70, PhotoUrl = "http://photo.com/zzz.jpg" }
        );

        Assert.NotNull(created); // assert before use

        // act - update Grade with invalid value
        var updated = svc.UpdateStudent(
            created.Id,
            new Student { Id = created.Id, Grade=170, Name=created.Name, Course=created.Course, Email=created.Email, Dob=created.Dob, PhotoUrl = created.PhotoUrl }    
        );
        
        // assert       
        Assert.Null(updated);
    }

    [Fact]
    public void UpdateStudent_WhenDuplicateEmail_ShouldReturnNull()
    {
        // arrange
        var created1 = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=70, PhotoUrl = "http://photo.com/xxx.jpg" }
        );
        var created2 = svc.AddStudent(
            new Student { Name="YYY", Course="Maths", Email="yyy@email.com",  Dob = new DateTime(1990,1,1), Grade=50, PhotoUrl = "http://photo.com/yyy.jpg" }
        );

        // act - update s2 Email with duplicate value from s1
        // assert
        Assert.NotNull(created1);
        Assert.NotNull(created2);

        // act - update created2 Email with duplicate value from created1
        var updated = svc.UpdateStudent( 
            created2.Id,  
            new Student { Id = created2.Id, Email = created1.Email, Name=created2.Name, Course=created2.Course, Dob=created2.Dob, Grade=created2.Grade, PhotoUrl = created2.PhotoUrl } 
        );
        
        // assert
        Assert.Null(updated);
    }

    // ===========================  DELETE STUDENT TESTS =================================
    [Fact]
    public void DeleteStudent_ThatExists_ShouldReturnTrue()
    {
        // arrange 
        var created = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl = "http://photo.com/xxx.jpg" }
        );
       
        Assert.NotNull(created); // assert before use

        // act
        bool deleted = svc.DeleteStudent(created.Id);

        // try to retrieve deleted student
        var student = svc.GetStudent(created.Id);

        // assert
        Assert.True(deleted);   // delete student should return true
        Assert.Null(student);   // student should be null
    }


    [Fact]
    public void DeleteStudent_ThatDoesntExist_ShouldReturnFalse()
    {
        // act 	
        var deleted = svc.DeleteStudent(0); 

        // assert
        Assert.False(deleted);
    }        


    // ---------------------- Ticket Tests ------------------------
        
    [Fact] 
    public void CreateTicket_ForExistingStudent_ShouldBeCreated()
    {
        // arrange
        var s = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl="http://photo.com/xxx" }
        );

        Assert.NotNull(s);

        // act
        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket 1" });
        
        // assert
        Assert.NotNull(t);
        Assert.Equal(s.Id, t.StudentId);
        Assert.True(t.Active); 
    }

    [Fact] // --- GetTicket should include Student
    public void GetTicket_WhenExists_ShouldReturnTicketAndStudent()
    {
        // arrange
        var s = svc.AddStudent(
             new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl="http://photo.com/xxx" }
        );
        Assert.NotNull(s);
        
        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket 1" });
        Assert.NotNull(t);

        // act
        var ticket = svc.GetTicket(t.Id);

        // assert
        Assert.NotNull(ticket);
        Assert.NotNull(ticket.Student);
        Assert.Equal(s.Name, ticket.Student.Name); 
    }

    [Fact] // --- GetOpenTickets When two added should return two 
    public void GetOpenTickets_WhenTwoAdded_ShouldReturnTwo()
    {
        // arrange
         var s = svc.AddStudent(
             new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl="http://photo.com/xxx" }
        );
        Assert.NotNull(s);

        var t1 = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket 1" });
        var t2 = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket 2" });

        // act
        var open = svc.GetOpenTickets();

        // assert
        Assert.Equal(2,open.Count);                        
    }

    [Fact] 
    public void CloseTicket_WhenOpen_ShouldReturnClosedTicket()
    {
        // arrange
         var s = svc.AddStudent(
             new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl="http://photo.com/xxx" }
        );
        Assert.NotNull(s);

        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket" });
        Assert.NotNull(t);
        
        // act
        // TBC - call service method to close the ticket and set resolution and resolved on date
        var r = svc.CloseTicket(t.Id, "Resolved", DateTime.Now);     // close active ticket

        // assert
        Assert.NotNull(r);              // verify closed ticket returned          
        Assert.False(r.Active);
    }

    [Fact] 
    public void CloseTicket_WhenAlreadyClosed_ShouldReturnNull()
    {
        // arrange
         var s = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl="http://photo.com/xxx" }
        );
        Assert.NotNull(s);

        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket" });
        Assert.NotNull(t);

        // act
        var closed = svc.CloseTicket(t.Id, "Resolved", DateTime.Now);       // close active ticket    
        var closedAgain = svc.CloseTicket(t.Id, "Resolved", DateTime.Now);  // close non active ticket

        // assert
        Assert.NotNull(closed);         // first close should return closed ticket
        Assert.Null(closedAgain);       // no ticket returned as already closed
    }

    [Fact] 
    public void DeleteTicket_WhenExists_ShouldReturnTrue()
    {
        // arrange
         var s = svc.AddStudent(
             new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl="http://photo.com/xxx" }
        );
        Assert.NotNull(s);

        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket" });
        Assert.NotNull(t);
        
        // act
        var deleted = svc.DeleteTicket(t.Id);     // delete ticket    
        
        // assert
        Assert.True(deleted);                    // ticket should be deleted
    }  

    [Fact] 
    public void DeleteTicket_WhenNonExistant_ShouldReturnFalse()
    {
        // arrange
        
        // act
        var deleted = svc.DeleteTicket(1);     // delete non-existent ticket    
        
        // assert
        Assert.False(deleted);                  // ticket should not be deleted
    }  

    [Fact] 
    public void DeleteTicket_WhenValid_ShouldBeRemovedFromStudent()
    {
        // arrange
         var s = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com",  Dob = new DateTime(2000,1,1), Grade=0, PhotoUrl="http://photo.com/xxx" }
        );
        Assert.NotNull(s);

        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket 1" });
        Assert.NotNull(t);
        
        // act
        svc.DeleteTicket(t.Id);        // delete the ticket
        var ns = svc.GetStudent(s.Id); // reload the student

        // assert
        Assert.NotNull(ns);
        Assert.Empty(ns.Tickets);
    }

    [Fact] 
    public void OpenTicket_WhenAlreadyClosed_ShouldReturnOpenedTicket()
    {
        // arrange
        var s = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com", Dob = DateTime.Now.AddYears(-20), Grade=0 }
        );

        Assert.NotNull(s);

        // create new ticket then close it
        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket" });     
        Assert.NotNull(t);
        svc.CloseTicket(t.Id, "Solved", DateTime.Now);      
        
        // act - try to open a closed ticket
        var ticket = svc.OpenTicket(t.Id);                 

        // assert - ticket was returned and is active
        Assert.NotNull(ticket);                            
        Assert.True(ticket.Active);                     
    }

    [Fact] 
    public void OpenTicket_WhenAlreadyOpen_ShouldReturnNull()
    {
        // arrange
        var s = svc.AddStudent(
            new Student { Name="XXX", Course="Computing", Email="xxx@email.com", Dob = DateTime.Now.AddYears(-20), Grade=0 }
        );
        Assert.NotNull(s);
        var t = svc.CreateTicket(new Ticket { StudentId = s.Id, Issue = "Dummy Ticket" });     // create new ticket
        Assert.NotNull(t);
       
        // act - try to open an already active ticket
        var ticket = svc.OpenTicket(t.Id);

        // assert - returned ticket is null (cannot open an active ticket)
        Assert.Null(ticket);      
    }

    [Fact]
    public void SearchTickets_WhenQueryAndRangeProvided_ShouldReturnResults()
    {
        // arrange
        var student = svc.AddStudent(
            new Student { Name = "Alice Jones", Course = "Computing", Email = "alice@email.com", Dob = new DateTime(2000, 1, 1), Grade = 0 }
        );
        Assert.NotNull(student);

        var openMatch = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Dummy printer issue" });
        var closedMatch = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Dummy network issue" });
        var openNoMatch = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Laptop problem" });

        Assert.NotNull(openMatch);
        Assert.NotNull(closedMatch);
        Assert.NotNull(openNoMatch);

        var closed = svc.CloseTicket(closedMatch.Id, "Dummy fix applied", DateTime.Now);
        Assert.NotNull(closed);

        // act
        var results = svc.SearchTickets(TicketRange.open, "Dummy");

        // assert
        Assert.Single(results);
        Assert.Contains(results, t => t.Id == openMatch.Id);
        Assert.DoesNotContain(results, t => t.Id == closedMatch.Id);
        Assert.DoesNotContain(results, t => t.Id == openNoMatch.Id);
    }

    [Fact]
    public void SearchTickets_WhenQueryEmptyAndAllRange_ShouldReturnAllTickets()
    {
        // arrange
        var student = svc.AddStudent(
            new Student { Name = "Bob Search", Course = "Engineering", Email = "bob@email.com", Dob = new DateTime(2001, 1, 1), Grade = 0 }
        );
        Assert.NotNull(student);

        var t1 = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "First ticket" });
        var t2 = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Second ticket" });
        var t3 = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Third ticket" });

        Assert.NotNull(t1);
        Assert.NotNull(t2);
        Assert.NotNull(t3);

        var closed = svc.CloseTicket(t2.Id, "Resolved second ticket", DateTime.Now);
        Assert.NotNull(closed);

        // act
        var results = svc.SearchTickets(TicketRange.all, "");

        // assert
        Assert.Equal(3, results.Count);
        Assert.Contains(results, t => t.Id == t1.Id);
        Assert.Contains(results, t => t.Id == t2.Id);
        Assert.Contains(results, t => t.Id == t3.Id);
    }

    [Fact]
    public void SearchTicketsPaged_WhenQueryAndAllRange_ShouldReturnRequestedPageAndMetaData()
    {
        // arrange
        var student = svc.AddStudent(
            new Student { Name = "Carol Search", Course = "Computing", Email = "carol@email.com", Dob = new DateTime(2002, 1, 1), Grade = 0 }
        );
        Assert.NotNull(student);

        var tickets = new List<Ticket>();
        for (var i = 1; i <= 7; i++)
        {
            var ticket = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = $"Paged issue {i}" });
            Assert.NotNull(ticket);
            tickets.Add(ticket);
        }

        // act
        var results = svc.SearchTickets(page: 2, size: 3, order: "id", direction: "asc", range: TicketRange.all, query: "Paged");

        // assert
        Assert.Equal(7, results.TotalRows);
        Assert.Equal(2, results.CurrentPage);
        Assert.Equal(3, results.PageSize);
        Assert.Equal(3, results.TotalPages);
        Assert.Equal(3, results.Data.Count);
        Assert.Equal(tickets[3].Id, results.Data.First().Id);
        Assert.Equal(tickets[5].Id, results.Data.Last().Id);
    }

    [Fact]
    public void SearchTicketsPaged_WhenOrderedByStudentDescending_ShouldReturnResultsInStudentNameOrder()
    {
        // arrange
        var alice = svc.AddStudent(
            new Student { Name = "Alice Ordered", Course = "Computing", Email = "alice.ordered@email.com", Dob = new DateTime(2000, 1, 1), Grade = 0 }
        );
        var beth = svc.AddStudent(
            new Student { Name = "Beth Ordered", Course = "Computing", Email = "beth.ordered@email.com", Dob = new DateTime(2000, 1, 1), Grade = 0 }
        );
        var clare = svc.AddStudent(
            new Student { Name = "Clare Ordered", Course = "Computing", Email = "clare.ordered@email.com", Dob = new DateTime(2000, 1, 1), Grade = 0 }
        );

        Assert.NotNull(alice);
        Assert.NotNull(beth);
        Assert.NotNull(clare);

        Assert.NotNull(svc.CreateTicket(new Ticket { StudentId = beth.Id, Issue = "Student order issue" }));
        Assert.NotNull(svc.CreateTicket(new Ticket { StudentId = clare.Id, Issue = "Student order issue" }));
        Assert.NotNull(svc.CreateTicket(new Ticket { StudentId = alice.Id, Issue = "Student order issue" }));

        // act
        var results = svc.SearchTickets(page: 1, size: 10, order: "student", direction: "desc", range: TicketRange.all, query: "order");

        // assert
        Assert.Equal(3, results.TotalRows);
        Assert.Equal(new[] { "Clare Ordered", "Beth Ordered", "Alice Ordered" }, results.Data.Select(t => t.Student!.Name));
    }

    [Fact]
    public void SearchTicketsPaged_WhenClosedRangeAndResolvedOnDescending_ShouldReturnOnlyClosedTickets()
    {
        // arrange
        var student = svc.AddStudent(
            new Student { Name = "Dylan Closed", Course = "Engineering", Email = "dylan.closed@email.com", Dob = new DateTime(2001, 1, 1), Grade = 0 }
        );
        Assert.NotNull(student);

        var olderClosed = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Closed issue older" });
        var open = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Open issue remains" });
        var newerClosed = svc.CreateTicket(new Ticket { StudentId = student.Id, Issue = "Closed issue newer" });

        Assert.NotNull(olderClosed);
        Assert.NotNull(open);
        Assert.NotNull(newerClosed);

        var olderResolved = new DateTime(2024, 1, 1);
        var newerResolved = new DateTime(2024, 2, 1);
        Assert.NotNull(svc.CloseTicket(olderClosed.Id, "Resolved older issue", olderResolved));
        Assert.NotNull(svc.CloseTicket(newerClosed.Id, "Resolved newer issue", newerResolved));

        // act
        var results = svc.SearchTickets(page: 1, size: 10, order: "resolvedon", direction: "desc", range: TicketRange.closed, query: "issue");

        // assert
        Assert.Equal(2, results.TotalRows);
        Assert.Equal(2, results.Data.Count);
        Assert.DoesNotContain(results.Data, t => t.Id == open.Id);
        Assert.Equal(newerClosed.Id, results.Data.First().Id);
        Assert.Equal(olderClosed.Id, results.Data.Last().Id);
    }

}
