using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace GraVTEngine
{
    //TODO: Edge cases to handle:
    // 1. A body occupies multiple quadrants - Should be good
    // 2. A body lays perfectly on a boundary - Should be good
    // 3. What about size? Attempting insertion of a body larger than the quadrant causes infinite subdivision - Accounted for
    // 4. Max depth? What if there's many small objects in the same area? - Accounted for
    // 5. Identical bounds
    public class QuadTree
    {
        public enum RemovalMode
        {
            NO_SIMPLIFY,
            SIMPLIFY_DOWN,
            SIMPLIFY_ALL
        }
        
        private const int MAX_DEPTH = 10;
        
        #nullable enable
        private QuadTree? _tlQuadrant;
        private QuadTree? _trQuadrant;
        private QuadTree? _blQuadrant;
        private QuadTree? _brQuadrant;
        private List<IBoundingBox> _values;
        #nullable disable
        private Bounds2D _bounds;
        private int _depth;

        public QuadTree()
        {
            _bounds = new Bounds2D(
                Vector2.zero,
                new Vector2(
                    float.MaxValue,
                    float.MaxValue
                )
            );
            _depth = 0;
        }
        public QuadTree(Bounds2D bounds)
        {
            _bounds = bounds;
            _depth = 0;
        }
        
        public bool Contains(Bounds2D bounds)
        {
            return _bounds.Contains(bounds.min) & _bounds.Contains(bounds.max);
        }
        
        public void Insert(IBoundingBox value)
        {
            if (!Contains(value.GetBounds())) throw new Exception("Root QuadTree too small to fit object.");
            if (_depth >= MAX_DEPTH)
            {
                AddToSelf(value);
                return;
            };
            if (!IsPopulated())
            {
                if (_values.Count == 0)
                {
                    AddToSelf(value);
                    return;
                }
                else
                {
                    Populate();
                    ReassignValues();
                }
            }
            QuadTree[] collidingQuadrants = GetContainingQuadrants(value.GetBounds());
            if (collidingQuadrants.Length > 1)
            {
                AddToSelf(value);
                return;
            }
            else
            {
                collidingQuadrants[0].Insert(value);
                return;
            }
        }

        public bool Has(IBoundingBox value)
        {
            IBoundingBox[] results = Query(value.GetBounds());
            foreach(IBoundingBox body in results)
            {
                if (body == value) return true;
            }
            return false;
        }
        
        public void RemoveValue(IBoundingBox value, RemovalMode mode = RemovalMode.SIMPLIFY_DOWN)
        {
            Bounds2D bounds = value.GetBounds();
            QuadTree quadrant = QueryForQuadrant(bounds);
        }

        public IBoundingBox[] Query(Bounds2D queryBounds)
        {
            // TODO: Implement this
            return Array.Empty<IBoundingBox>();
        }

        private bool IsPopulated()
        {
            return _tlQuadrant != null && _trQuadrant != null && _blQuadrant != null && _brQuadrant != null;
        }

        private void Populate()
        {
            _tlQuadrant = new QuadTree(new Bounds2D( _bounds.center + _bounds.extents * -0.5f, _bounds.extents * 0.5f ));
            _trQuadrant = new QuadTree(new Bounds2D( _bounds.center + _bounds.extents * new Vector2(0.5f, -0.5f), _bounds.extents * 0.5f));
            _blQuadrant = new QuadTree(new Bounds2D( _bounds.center + _bounds.extents * new Vector2(-0.5f, 0.5f),  _bounds.extents * 0.5f));
            _brQuadrant = new QuadTree(new Bounds2D(_bounds.center + _bounds.extents * 0.5f, _bounds.extents * 0.5f));
        }
        
        private QuadTree[] GetContainingQuadrants(Bounds2D bounds)
        {
            if (!IsPopulated()) Populate();
            List<QuadTree> result = new List<QuadTree>();
            // Quadrants can no longer be null, because they were checked and Populated
            if(_tlQuadrant!.Contains(bounds)) result.Add(_tlQuadrant);
            if(_trQuadrant!.Contains(bounds)) result.Add(_trQuadrant);
            if(_blQuadrant!.Contains(bounds)) result.Add(_blQuadrant);
            if(_brQuadrant!.Contains(bounds)) result.Add(_brQuadrant);
            
            return result.ToArray();
        }

        private void AddToSelf(IBoundingBox value)
        {
            _values.Add(value);
        }

        private void ReassignValues()
        {
            for (int i = 0; i < _values.Count; i++)
            {
                Bounds2D bounds = _values[i].GetBounds();
                QuadTree[] containingQuadrants = GetContainingQuadrants(_bounds);
                if (containingQuadrants.Length == 1)
                {
                    Insert(_values[i]);
                    _values.RemoveAt(i);
                    i--;
                }
            }
        }

        private QuadTree QueryForQuadrant(Bounds2D queryBounds)
        {
            // TODO: Implement this
            return null;
        }
    }
}