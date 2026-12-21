using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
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
            _values = new List<IBoundingBox>();
        }

        public QuadTree(Bounds2D bounds)
        {
            _bounds = bounds;
            _depth = 0;
            _values = new List<IBoundingBox>();
        }

        public Bounds2D GetBounds() => _bounds;
        
        public int GetDepth() => _depth;

        public bool Contains(Bounds2D bounds)
        {
            return _bounds.Contains(bounds.min) && _bounds.Contains(bounds.max);
        }

        public void Insert(IBoundingBox value)
        {
            if (!Contains(value.GetBounds())) throw new Exception("Root QuadTree too small to fit object.");
            if (_depth >= MAX_DEPTH)
            {
                AddToSelf(value);
                return;
            }

            ;
            if (!IsSubdivided())
            {
                if (_values.Count == 0)
                {
                    AddToSelf(value);
                    return;
                }
                else
                {
                    Subdivide();
                    ReassignValues();
                }
            }

            QuadTree[] collidingQuadrants = GetIntersectingQuadrants(value.GetBounds());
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
            QuadTree quadrant = QueryForQuadrant(value);
            if(quadrant == null) return;
            quadrant._values.Remove(value);
            if (mode == RemovalMode.SIMPLIFY_DOWN) quadrant.Simplify();
            else if (mode == RemovalMode.SIMPLIFY_ALL) Simplify();
        }

        public IBoundingBox[] Query(Bounds2D queryBounds)
        {
            List<IBoundingBox> result = new List<IBoundingBox>();

            foreach (IBoundingBox value in _values)
            {
                if (value.GetBounds().Intersects(queryBounds)) result.Add(value);
            }

            if (IsSubdivided())
            {
                if (_tlQuadrant!._bounds.Intersects(queryBounds)) result.AddRange(_tlQuadrant.Query(queryBounds));
                if (_trQuadrant!._bounds.Intersects(queryBounds)) result.AddRange(_tlQuadrant.Query(queryBounds));
                if (_blQuadrant!._bounds.Intersects(queryBounds)) result.AddRange(_tlQuadrant.Query(queryBounds));
                if (_brQuadrant!._bounds.Intersects(queryBounds)) result.AddRange(_tlQuadrant.Query(queryBounds));
            }

            return result.ToArray();
        }

        public void Update(IBoundingBox value, RemovalMode mode = RemovalMode.SIMPLIFY_DOWN)
        {
            RemoveValue(value, mode);
            Insert(value);
        }

        private bool IsSubdivided()
        {
            return _tlQuadrant != null && _trQuadrant != null && _blQuadrant != null && _brQuadrant != null;
        }

        private void Subdivide()
        {
            _tlQuadrant = new QuadTree(new Bounds2D(_bounds.center + _bounds.extents * -0.5f, _bounds.extents));
            _trQuadrant = new QuadTree(new Bounds2D(_bounds.center + _bounds.extents * new Vector2(0.5f, -0.5f),
                _bounds.extents));
            _blQuadrant = new QuadTree(new Bounds2D(_bounds.center + _bounds.extents * new Vector2(-0.5f, 0.5f),
                _bounds.extents));
            _brQuadrant = new QuadTree(new Bounds2D(_bounds.center + _bounds.extents * 0.5f, _bounds.extents));
        }

        private QuadTree[] GetIntersectingQuadrants(Bounds2D bounds)
        {
            List<QuadTree> result = new List<QuadTree>();
            if (Contains(bounds))
            {
                if (!IsSubdivided()) Subdivide();
                // Quadrants can no longer be null, because they were checked and Populated
                if(_tlQuadrant!._bounds.Intersects(bounds)) result.Add(_tlQuadrant);
                if(_trQuadrant!._bounds.Intersects(bounds)) result.Add(_trQuadrant);
                if(_blQuadrant!._bounds.Intersects(bounds)) result.Add(_blQuadrant);
                if(_brQuadrant!._bounds.Intersects(bounds)) result.Add(_brQuadrant);
            }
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
                QuadTree[] containingQuadrants = GetIntersectingQuadrants(bounds);
                if (containingQuadrants.Length == 1)
                {
                    Insert(_values[i]);
                    _values.RemoveAt(i);
                    i--;
                }
            }
        }

        private QuadTree QueryForQuadrant(IBoundingBox queryValue)
        {
            foreach (IBoundingBox value in _values)
            {
                if (value == queryValue) return this;
            }

            if (IsSubdivided())
            {
#nullable enable
                QuadTree? subSearchResult;
#nullable disable
                if (_tlQuadrant!._bounds.Intersects(queryValue.GetBounds()))
                {
                    subSearchResult = _tlQuadrant!.QueryForQuadrant(queryValue);
                    if (subSearchResult != null) return subSearchResult;
                }

                if (_trQuadrant!._bounds.Intersects(queryValue.GetBounds()))
                {
                    subSearchResult = _trQuadrant!.QueryForQuadrant(queryValue);
                    if (subSearchResult != null) return subSearchResult;
                }

                if (_blQuadrant!._bounds.Intersects(queryValue.GetBounds()))
                {
                    subSearchResult = _blQuadrant!.QueryForQuadrant(queryValue);
                    if (subSearchResult != null) return subSearchResult;
                }

                if (_brQuadrant!._bounds.Intersects(queryValue.GetBounds()))
                {
                    subSearchResult = _brQuadrant!.QueryForQuadrant(queryValue);
                    if (subSearchResult != null) return subSearchResult;
                }
            }

            return null;
        }

        private List<IBoundingBox> Simplify()
        {
            if (!IsSubdivided()) return _values;
            List<IBoundingBox> children = new List<IBoundingBox>();
            List<IBoundingBox> tempList;
            int nonEmptyQuadrants = 0;
            
            tempList = _tlQuadrant!.Simplify();
            if (tempList.Count > 0) nonEmptyQuadrants++;
            children.AddRange(tempList);
            
            tempList = _trQuadrant!.Simplify();
            if (tempList.Count > 0) nonEmptyQuadrants++;
            children.AddRange(tempList);
            
            tempList = _blQuadrant!.Simplify();
            if (tempList.Count > 0) nonEmptyQuadrants++;
            children.AddRange(tempList);
            
            tempList = _brQuadrant!.Simplify();
            if (tempList.Count > 0) nonEmptyQuadrants++;
            children.AddRange(tempList);
            
            if (nonEmptyQuadrants == 0)
            {
                DeleteQuadrants();
                return _values;
            }

            if (nonEmptyQuadrants == 1 && _values.Count == 0)
            {
                _values.AddRange(children);
                DeleteQuadrants();
                return _values;
            }

            children.AddRange(_values);
            return children;
        }

        private void DeleteQuadrants()
        {
            _tlQuadrant = null;
            _trQuadrant = null;
            _blQuadrant = null;
            _brQuadrant = null;
        }
    }
}