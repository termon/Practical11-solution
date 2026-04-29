using Microsoft.EntityFrameworkCore;
using SMS.Data.Repository;
using SMS.Data.Services;
using SMS.Web;
using Common.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Cookie Authentication support to container using extension method defined in AuthExtensions class 
builder.Services.AddCookieAuthentication();

// Add Data Context to the container.
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlite("Data Source=data.db")
           //.LogTo(Console.WriteLine, LogLevel.Information)
);

// Add Services to the container.
builder.Services.AddScoped<IStudentService, StudentServiceDb>();
builder.Services.AddScoped<IUserService, UserServiceDb>();;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) 
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else 
{
    // call seeder to initialise the database
    using var scope = app.Services.CreateScope();
    var us = scope.ServiceProvider.GetRequiredService<IUserService>();
    var ss = scope.ServiceProvider.GetRequiredService<IStudentService>();
    Seeder.SeedAll(us,ss);
}

//app.UseHttpsRedirection();
app.MapStaticAssets();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();