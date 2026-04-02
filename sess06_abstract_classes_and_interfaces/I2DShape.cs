namespace sess06_abstract_classes_and_interfaces
{
    /// <summary>
    /// This interface has methods that all 2 dimensional shapes must implement to
    /// calculate their perimeter or circumference.
    /// </summary>
    public interface I2DShape
    {
        public float CalcPerimeter();

        public virtual float CalcCircumference(int radius)
        {
            return (float)(Math.PI * (radius * 2));
        }
    }
}