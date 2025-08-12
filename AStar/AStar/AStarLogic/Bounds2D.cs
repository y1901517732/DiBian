/**************************************************************************************************
    注	释：2维包围盒
**************************************************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SilkRoads.Common.Utility
{
    public struct Bounds2D
    {
        Vector2 center;
        Vector2 extents;

        public void Init(Vector2 _center)
        {
            center = _center;
            extents = Vector2.zero;
        }
        
        public Vector2 Center()
        {
            return center;
        }

        public Vector2 Extents()
        {
            return extents;
        }
        public Vector2 Size()
        {
            return extents * 2;
        }

        public Vector2 Max()
        {
            return center + extents;
        }

        public Vector2 Min()
        {
            return center - extents;
        }

        public bool Contains(Vector2 point)
        {
            Vector2 min = Min();
            Vector2 max = Max();
            return (point.x >= min.x &&
                    point.y >= min.y &&
                    point.x <= max.x &&
                    point.y <= max.y);
        }

        public void Encapsulate(Vector2 point)
        {
            Vector2 min = Min();
            Vector2 max = Max();
            if (point.x >= min.x &&
                point.y >= min.y &&
                point.x <= max.x &&
                point.y <= max.y)
            {
                return;
            }
            min.x = Mathf.Min(min.x, point.x);
            max.x = Mathf.Max(max.x, point.x);
            min.y = Mathf.Min(min.y, point.y);
            max.y = Mathf.Max(max.y, point.y);
            center = (min + max) / 2.0f;
            extents = (max - min) / 2.0f;
        }

        public void Reset()
        {
            center = Vector2.zero;
            extents = Vector2.zero;
        }
    }
}
