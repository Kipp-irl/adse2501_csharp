using sess04_classes_and_methods;
using sess07_properties_records_indexers;

namespace sess08_namespaces_and_exceptions
{
    /// <summary>
    /// Program to illustrate how to work with classes from different namespaces.
    /// </summary>
    public class DemoPersons
    {
        static void Main(string[] args)
        {
            SimplePerson bro1 = new SimplePerson();
            bro1.SetNames("Kennedy Rich");
            bro1.SetGender("male");
            bro1.SetBirthDate(new DateTime(1990, 5, 20));
            bro1.SetNationality("Kenyan");

            Console.WriteLine(bro1);

            SimplerPerson bro2 = new SimplerPerson();
            bro1.SetNames("Adam Ibrahim");
            bro1.SetGender("male");
            bro1.SetBirthDate(new DateTime(1992, 8, 15));
            bro1.SetNationality("Kenyan");

            Console.WriteLine(bro2);
        }
    }
}
