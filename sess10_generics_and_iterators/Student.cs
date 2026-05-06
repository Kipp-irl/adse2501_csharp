using System;

namespace sess10_generics_and_iterators;

public class Student : Person
{
    public string StudentNo { get; set; }

    // Constructor passes the common fields to the base 'Person' class
    public Student(string names, DateTime birthDate, char gender, string email, string nationality, string studentNo)
        : base(names, birthDate, gender, email, nationality)
    {
        StudentNo = studentNo;
    }

    public override string ToString()
    {
        return $"Student Details\n" +
               new string('-', 55) + "\n" +
               $"Student No: {this.StudentNo}\n" +
               $"Names: {this.Names}\n" +
               $"Date of Birth: {this.BirthDate:d}\n" +
               $"Gender: {(this.Gender == 'M' || this.Gender == 'm' ? "Male" : "Female")}\n" +
               $"Email Address: {this.Email}\n" +
               $"Nationality: {this.Nationality}\n" +
               new string('-', 55);
    }
}