using UnityEngine;

namespace GraVTEngine
{
    public struct Point2D : IBoundingBox
    {
        public Vector2 position;

        public Point2D(Vector2 position)
        {
            this.position = position;
        }
        
        public Bounds2D GetBounds()
        {
            return new Bounds2D(position, Vector2.zero);
        }

        public void OnCollide()
        {
            return;
        }
    }
}