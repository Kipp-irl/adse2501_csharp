using System;

namespace sess10_generics_and_iterators;

public class Person
{
    public string Names { get; set; }
    public DateTime BirthDate { get; set; }
    public char Gender { get; set; }
    public string Email { get; set; }
    public string Nationality { get; set; }

    public Person(string names, DateTime birthDate, char gender, string email, string nationality)
    {
        Names = names;
        BirthDate = birthDate;
        Gender = gender;
        Email = email;
        Nationality = nationality;
    }

    public override string ToString()
    {
        return $"Names: {Names}\n" +
               $"Date of Birth: {BirthDate}\n" +
               $"Gender: {(Gender == 'M' || Gender == 'm' ? "Male" : "Female")}\n" +
               $"Email Address: {Email}\n" +
               $"Nationality: {Nationality}";
    }
}