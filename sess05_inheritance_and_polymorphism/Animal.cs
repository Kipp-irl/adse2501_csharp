
namespace sess05_inheritance_and_polymorphism
{
    /// <summary>
    /// The top-level abstract base class for all animals.
    /// </summary>
    public abstract class Animal
    {
        // Protected field: accessible to this class and any child classes that inherit from it
        protected string speciesName;
        protected string food;
        protected string activity;
    }
}