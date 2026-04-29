using Microsoft.EntityFrameworkCore;
using SMS.Data.Entities;
using SMS.Data.Repository;
using Common.Security;

namespace SMS.Data.Services;

public class UserServiceDb : IUserService
{
    private readonly DataContext db;

    public UserServiceDb(DataContext context )
    {
        db = context;
    }

    public void Initialise()
    {
        db.Initialise(); // recreate database
    }

    // ==================== User Authentication/Registration Management ==================
    public User? Authenticate(string email, string password)
    {
        // retrieve the user based on the EmailAddress (assumes EmailAddress is unique)
        var user = GetUserByEmail(email);

        // Verify the user exists and Hashed User password matches the password provided
        return (user != null && Hasher.Verify(user.Password, password)) ? user : null;
    }

    public User? Register(User u)
    {
        // check that the user does not already exist (unique user name)
        var exists = GetUserByEmail(u.Email);
        if (exists != null)
        {
            return null;
        }

        // Custom Hasher used to encrypt the password before storing in database
        var user = new User 
        {
            Name = u.Name,
            Email = u.Email,
            Password = Hasher.Hash(u.Password),
            Role = u.Role   
        };

        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    public User? GetUserByEmail(string email)
    {
        return db.Users.FirstOrDefault(u => u.Email == email);
    }

    public User? GetUser(int id)
    {
        return db.Users.FirstOrDefault(u => u.Id == id);
    }

}

