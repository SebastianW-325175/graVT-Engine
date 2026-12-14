using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GraVTEngine
{
    public class World2D : MonoBehaviour
    {
        private List<IBoundingBox> _bodies = new List<IBoundingBox>();
        private QuadTree _quadTree = new QuadTree();

        public void RegisterObject(IBoundingBox tinyObject)
        {
            if (_bodies.Contains(tinyObject))
            {
                _quadTree.Insert(tinyObject);
                _bodies.Add(tinyObject);
            }
        }
        //TODO: Add an option to unregister an object

        private void OnEnable()
        {
            List<TinyObject> objects = GetComponentsInChildren<TinyObject>(false).ToList();
            foreach (TinyObject tinyObject in objects)
            {
                tinyObject.world2D = this;
                RegisterObject(tinyObject);
            }
        }

        private void FixedUpdate()
        {
            foreach (IBoundingBox body in _bodies)
            {
                IBoundingBox[] colliders = _quadTree.Query(body.GetBounds());
                for (int i = 0; colliders[i] != body && i < colliders.Length; i++)
                {
                    
                }
            }
        }
    }
}