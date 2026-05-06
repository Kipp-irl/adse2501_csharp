namespace sess12_advanced_csharp_concepts
{
    public abstract partial class Geometry
    {
        public abstract float CalcArea(float side);

        public virtual double CalcVolume(float side)
        {
            return 0.0;
        }
    }
}