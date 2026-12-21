using UnityEngine;

namespace GraVTEngine
{
    public struct Point2D : IBoundingBox
    {
        private Vector2 _position;

        public Point2D(Vector2 position)
        {
            _position = position;
        }
        
        public Bounds2D GetBounds()
        {
            return new Bounds2D(_position, Vector2.zero);
        }

        public void OnCollide()
        {
            return;
        }
    }
}