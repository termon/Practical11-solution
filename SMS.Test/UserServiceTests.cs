
using Xunit;
using SMS.Data.Entities;
using SMS.Data.Repository;
using SMS.Data.Services;

namespace SMS.Test;


[Collection("Sequential")]
public class UserServiceTests
{
    private readonly IUserService svc;

    public UserServiceTests()
    {        
        // First, create a new in-memory DataContext for testing
        var context = DataContextFactory.CreateTestContext();

        // Now construct the StudentServiceDb with this context
        svc = new UserServiceDb(context);
        //svc = new StudentServiceList(); // switch to List service for testing
    }
    
    // ========================== User Tests =========================

    [Fact] // --- Register Valid User test
    public void User_Register_WhenValid_ShouldReturnUser()
    {
        // arrange 
        var reg = svc.Register(new User { Name = "XXX", Email = "xxx@email.com", Password = "admin", Role = Role.admin });
        
        Assert.NotNull(reg);

        // act
        var user = svc.GetUserByEmail(reg.Email);
        
        // assert
        Assert.NotNull(reg);
        Assert.NotNull(user);
    } 

    [Fact] // --- Register Duplicate Test
    public void User_Register_WhenDuplicateEmail_ShouldReturnNull()
    {
        // arrange 
        var u1 = svc.Register(new User { Name = "XXX", Email = "xxx@email.com", Password = "admin", Role = Role.admin });
                
        // act
        var u2 = svc.Register(new User { Name = "XXX", Email = "xxx@email.com", Password = "admin", Role = Role.admin });

        // assert
        Assert.NotNull(u1);
        Assert.Null(u2);
    } 

    [Fact] // --- Authenticate Invalid Test
    public void User_Authenticate_WhenInValidCredentials_ShouldReturnNull()
    {
        // arrange 
        var reg = svc.Register(new User { Name = "XXX", Email = "xxx@email.com", Password = "admin", Role = Role.admin });
      
        // act
        var user = svc.Authenticate("xxx@email.com", "junkpassword");

        // assert
        Assert.NotNull(reg);
        Assert.Null(user);

    } 

    [Fact] // --- Authenticate Valid Test
    public void User_Authenticate_WhenValidCredentials_ShouldReturnUser()
    {
        // arrange 
        var reg = svc.Register(new User { Name = "XXX", Email = "xxx@email.com", Password = "admin", Role = Role.admin });
       
        // act
        var user = svc.Authenticate("xxx@email.com", "admin");
        
        // assert
        Assert.NotNull(reg);
        Assert.NotNull(user);
    } 
 
    [Fact] // --- GetUserById Valid Test
    public void User_GetUser_WhenExists_ShouldReturnUser()
    {
        // arrange 
        var reg = svc.Register(new User { Name = "XXX", Email = "xxx@email.com", Password = "admin", Role = Role.admin });
        Assert.NotNull(reg);
    
        // act
        var user = svc.GetUser(reg.Id);
        
        // assert
        Assert.NotNull(user);
    } 

    [Fact] // --- GetUserById InValid Test
    public void User_GetUser_WhenDoesntExist_ShouldReturnNull()
    {
        // arrange 
      
        // act
        var user = svc.GetUser(1);
        
        // assert
        Assert.Null(user);
    } 

    [Fact] // --- GetUserById Valid Test
    public void User_GetUserByEmail_WhenExists_ShouldReturnUser()
    {
        // arrange
        var reg = svc.Register(new User { Name = "XXX", Email = "xxx@email.com", Password = "admin", Role = Role.admin }); 
        Assert.NotNull(reg);
    
        // act
        var user = svc.GetUserByEmail(reg.Email);
        
        // assert
        Assert.NotNull(user);
    } 

    [Fact] // --- GetUserById InValid Test
    public void User_GetUserByEmail_WhenInvalidEmailOrDoesntExist_ShouldReturnNull()
    {
        // arrange 
         
        // act
        var user = svc.GetUserByEmail("junkemail");
        
        // assert
        Assert.Null(user);
    }

}
