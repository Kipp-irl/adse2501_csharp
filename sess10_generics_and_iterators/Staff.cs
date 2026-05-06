using System;

namespace sess10_generics_and_iterators;

public class Staff : Person
{
    public string StaffID { get; set; }
    public DateTime EmploymentDate { get; set; }
    public string Designation { get; set; }
    public string PhoneNo { get; set; }

    public Staff(string names, DateTime birthDate, char gender, string email, string nationality,
                 string staffID, DateTime employmentDate, string designation, string phoneNo)
        : base(names, birthDate, gender, email, nationality)
    {
        StaffID = staffID;
        EmploymentDate = employmentDate;
        Designation = designation;
        PhoneNo = phoneNo;
    }

    public override string? ToString()
    {
        return $"Person's Details\n" +
               new string('-', 55) + "\n" +
               $"Staff ID: {this.StaffID}\n" +
               $"Names: {this.Names}\n" +
               $"Date of Birth: {this.BirthDate:d}\n" +
               $"Gender: {(this.Gender == 'M' || this.Gender == 'm' ? "Male" : "Female")}\n" +
               $"Employment Date: {this.EmploymentDate:d}\n" +
               $"Designation/Job Title: {this.Designation}\n" +
               // Fixed the instructor's logic bug here!
               $"Years Served: {DateTime.Now.Year - this.EmploymentDate.Year} years.\n" +
               $"Email Address: {this.Email}\n" +
               $"Phone Number: {this.PhoneNo}\n" +
               $"Nationality: {this.Nationality}\n" +
               new string('-', 55);
    }
}