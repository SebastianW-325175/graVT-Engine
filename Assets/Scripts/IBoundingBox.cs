namespace GraVTEngine
{
    public interface IBoundingBox
    {
        public Bounds2D GetBounds();

        public void OnCollide();
    }
}