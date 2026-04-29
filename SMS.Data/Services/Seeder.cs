using Bogus;
using SMS.Data.Entities;

namespace SMS.Data.Services;

public static class Seeder
{
    // use this class to seed the database with dummy test data using an IStudentService 
    public static void SeedAll(IUserService us, IStudentService ss)
    {
        us.Initialise();
        SeedUserService(us);
        SeedStudentService(ss);
    }
    private static void SeedStudentService(IStudentService svc)
    {
        
        // seed students
        var s1 = svc.AddStudent(new Student
        {
            Name = "Homer Simpson",
            Course = "Physics",
            Email = "homer@mail.com",
            Dob = new DateTime(1980,1,1),
            Grade = 56,
            PhotoUrl = "https://static.wikia.nocookie.net/simpsons/images/b/bd/Homer_Simpson.png"
        });
        var s2 = svc.AddStudent(new Student
        {
            Name = "Marge Simpson",
            Course = "English",
            Email = "marge@mail.com",
            Dob = new DateTime(1982,1,1),
            Grade = 69,
            PhotoUrl = "https://static.wikia.nocookie.net/simpsons/images/4/4d/MargeSimpson.png"
        });
        var s3 = svc.AddStudent(
            new Student
            {
                Name = "Bart Simpson",
                Course = "Maths",
                Email = "bart@mail.com",
                Dob = new DateTime(2012,1,1),
                Grade = 61,
                PhotoUrl = "https://upload.wikimedia.org/wikipedia/en/a/aa/Bart_Simpson_200px.png"
            });
        var s4 = svc.AddStudent(new Student
        {
            Name = "Lisa Simpson",
            Course = "Poetry",
            Email = "lisa@mail.com",
            Dob = new DateTime(2013,1,1),
            Grade = 80,
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/en/e/ec/Lisa_Simpson.png"
        });
        var s5 = svc.AddStudent(new Student
        {
            Name = "Mr Burns",
            Course = "Management",
            Email = "burns@mail.com",
            Dob = new DateTime(1940,1,1),
            Grade = 72,
            PhotoUrl = "https://static.wikia.nocookie.net/simpsons/images/a/a7/Montgomery_Burns.png"
        }
        );
        var s6 = svc.AddStudent(new Student
        {
            Name = "Barney Gumble",
            Course = "Brewing",
            Email = "barney@mail.com",
            Dob = new DateTime(1978,1,1),
            Grade = 49,
            PhotoUrl = "https://static.wikia.nocookie.net/simpsons/images/6/68/Barney_Gumble_-_shading.png"
        });

        var s7 = svc.AddStudent(new Student
        {
            Name = "Ned Flanders",
            Course = "Theology",
            Email = "ned@mail.com",
            Dob = new DateTime(1980,1,1),
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/en/8/84/Ned_Flanders.png"
        });

        var s8 = svc.AddStudent(new Student
        {
            Id = 6,
            Name = "Milhouse Van Houten",
            Course = "Computer Science",
            Email = "milhouse@mail.com",
            Dob = new DateTime(2014,1,1),
            PhotoUrl = "https://upload.wikimedia.org/wikipedia/en/1/11/Milhouse_Van_Houten.png"
        });


        // seed tickets
        if (s1 != null)
        {
            // add tickets for homer
            var t1 = svc.CreateTicket(new Ticket { StudentId = s1.Id, Issue = "Cannot login", CreatedOn = new DateTime(2026,02,01) });
            svc.CreateTicket(new Ticket { StudentId = s1.Id, Issue = "Printing doesnt work", CreatedOn = new DateTime(2026,02,20) });
            svc.CreateTicket(new Ticket { StudentId = s1.Id, Issue = "Forgot my password", CreatedOn = new DateTime(2026,03,01) });

            // close homers first ticket - renable when CloseTicket method is implemented
            if (t1 != null)
            {
                svc.CloseTicket(t1.Id, "Password reset link was sent.", DateTime.Now);
            }
        }

        if (s2 != null)
        {
            // add ticket for marge
            svc.CreateTicket(new Ticket { StudentId = s2.Id, Issue = "Please reset password", CreatedOn = new DateTime(2026,03,01) });
        }

        if (s3 != null)
        {
            // add ticket for bart
            svc.CreateTicket(new Ticket { StudentId = s3.Id, Issue = "No internet connection", CreatedOn = new DateTime(2026,03,02) });
        }

        // add many more students with fake data using the Bogus library
        var faker = new Faker();
        var courses = new[] { "Physics", "English", "Maths", "Poetry", "Management", "Brewing", "Theology", "Computer Science" };
        for (int i = 1; i <= 100; i++)
        {
            svc.AddStudent( new Student
            {
                    Name = faker.Name.FullName(),
                    Course = faker.PickRandom(courses),
                    Dob = faker.Date.Past(30, DateTime.Now.AddYears(-18)),
                    Grade = faker.Random.Int(0,100),
                    PhotoUrl = "https://placehold.co/150",
                    Email = faker.Internet.Email(),
            });
        }

        // add some tickets for random students
        var students = svc.GetStudents();
        var issues = new[] { "Cannot login", "Forgot password", "Computer wont start", "Need to update software", "Printer not working", "Other issue" };
        foreach (var student in students)
        {
            // create between 0 and 2 tickets for each student
            int ticketCount = faker.Random.Int(0,2);
            for (int i = 0; i < ticketCount; i++)            {
                svc.CreateTicket(new Ticket
                {
                    StudentId = student.Id,
                    Issue = faker.PickRandom(issues),
                    CreatedOn = faker.Date.Recent(30)
                }); 
            }
        }

    }
    private static void SeedUserService(IUserService svc)
    {
        
        // wipe and recreate the database
        svc.Initialise();

        svc.Register( new User { Name = "admin", Email = "admin@mail.com", Password = "password", Role = Role.admin });
        svc.Register( new User { Name = "support", Email = "support@mail.com", Password = "password", Role = Role.support });
        svc.Register( new User { Name = "guest", Email = "guest@mail.com", Password = "password", Role = Role.guest });
   
    }
}
