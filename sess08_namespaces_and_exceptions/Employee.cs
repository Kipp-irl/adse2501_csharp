using sess07_properties_records_indexers;

namespace sess08_namespaces_and_exceptions
{
    /// <summary>
    /// Represents an employee object with details derived from <see cref="SimplerPerson"/> class and the employee's ID.
    /// </summary>
    public class Employee : SimplerPerson
    {
        public uint EmpID { get; set; }

        public override string ToString()
        {
            return $"Employee's Details" +
                   $"\n" + new string('-', 55) +
                   $"\nEmployee ID: {this.EmpID}" +
                   $"\nNames: {this.Names}" +
                   $"\nDate of Birth: {this.BirthDate:d}" +
                   $"\nGender: {(this.Gender is 'M' or 'm' ? "Male" : "Female")}" +
                   $"\nNationality: {this.Nationality}" +
                   $"\n" + new string('-', 55);
        }
    }
}

namespace Salary
{
    class SalaryDetails
    {
        public double EmployeeSalary { get; set; }

        public override string ToString()
        {
            return $"\nSalary: Ksh {this.EmployeeSalary:N2}";
        }
    }
}