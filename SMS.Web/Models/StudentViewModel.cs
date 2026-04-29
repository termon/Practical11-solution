using System.ComponentModel.DataAnnotations;
using SMS.Data.Entities;
using Common.Services;
using Microsoft.AspNetCore.Mvc;

namespace SMS.Web.Models;

public class StudentViewModel
{
   public int Id { get; set; }

   public string Name { get; set; } = string.Empty;

   [EmailAddress]
   [Remote(action: "VerifyEmailAddress", controller: "Student",  ErrorMessage = "Email address is already in use", AdditionalFields = nameof(Id))]
   public string Email { get; set; } = string.Empty;

   public string? Course { get; set; }

   [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
   [DataType(DataType.Date)]
   public DateTime Dob { get; set; } = DateTime.MinValue;

   public string? PhotoUrl { get; set; }

   [Range(0, 100)]
   public double Grade { get; set; }

   // this property is used to capture the uploaded photo file in the Create and Edit views - it is not mapped to the database
   //[FileExtensions(Extensions = "jpg,jpeg,png", ErrorMessage = "Please select a valid image file (jpg, jpeg or png)")]
   public IFormFile? PhotoFile { get; set; }

   // method to convert the viewmodel to a Student entity for saving to the database
   public Student ToStudent(bool base64Photo = false)
   {
      var photoUrl = PhotoUrl;

      if (PhotoFile != null && PhotoFile.Length > 0)
      {
         if (base64Photo)
         {
            photoUrl = FileManager.ToBase64(PhotoFile);
         }
         else
         {
            photoUrl = FileManager.SaveFile(PhotoFile, "students", $"student_{Id}");
         }
      }
      return new Student
      {
         Id = Id,
         Name = Name,
         Email = Email,
         Course = Course,
         Dob = Dob,
         Grade = Grade,
         PhotoUrl = photoUrl
      };
   }

   // static method to create a viewmodel from a Student entity  
   public static StudentViewModel FromStudent(Student s)
   {
      return new StudentViewModel
      {
         Id = s.Id,
         Name = s.Name,
         Email = s.Email,
         Course = s.Course,
         Dob = s.Dob,
         Grade = s.Grade,
         PhotoUrl = s.PhotoUrl,
         // PhotoFile is left unintitialised as its a form file input 
      };
   }

}
