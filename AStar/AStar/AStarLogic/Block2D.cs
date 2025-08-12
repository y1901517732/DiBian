/**************************************************************************************************
    注	释：2维图形,用于碰撞检测
**************************************************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SilkRoads.Common.Utility
{
    public class Block2D
    {
        public int id = 0;
        public Vector2 position = Vector2.zero;
        public List<SimpleWorld.CellCoordinate> listCell = null;

        public virtual void Init(Block2D rhs)
        {
            if (rhs != null)
            {
                id = rhs.id;
                position = rhs.position;
            }
            else
            {
                id = 0;
                position = Vector2.zero;
            }
        }

        public virtual bool IsEqual(Block2D rhs)
        {
            return (rhs != null && id == rhs.id && IsEqual(position, rhs.position));
        }

        public void SetCellList(List<SimpleWorld.CellCoordinate> list)
        {
            if (list == null)
            {
                if (listCell != null)
                {
                    listCell.Clear();
                }
            }
            else
            {
                if (listCell == null)
                {
                    listCell = new List<SimpleWorld.CellCoordinate>();
                }
                else
                {
                    listCell.Clear();
                }
                listCell.AddRange(list);
            }
        }

        public bool IsEqual(Vector2 lhs, Vector2 rhs)
        {
            Vector3 offset = lhs - rhs;
            return (Mathf.Abs(offset.x) < SimpleWorld.FLOAT_THRESHHOLD && Mathf.Abs(offset.y) < SimpleWorld.FLOAT_THRESHHOLD);
        }
    }

    public class Circle : Block2D
    {
        public float radius = 0.0f;

        public override void Init(Block2D rhs)
        {
            base.Init(rhs);
            Circle temp = rhs as Circle;
            radius = (temp != null ? temp.radius : 0.0f);
        }

        public override bool IsEqual(Block2D rhs)
        {
            Circle temp = rhs as Circle;
            return (temp != null && base.IsEqual(rhs) && Mathf.Abs(radius - temp.radius) < SimpleWorld.FLOAT_THRESHHOLD);
        }
    }

    public class Rectangle : Block2D
    {
        public Vector2 direction = Vector2.up;
        public Vector2 size = Vector2.zero;

        public List<Vector2> listCorners = null;

        public override void Init(Block2D rhs)
        {
            base.Init(rhs);
            Rectangle temp = rhs as Rectangle;
            if (temp != null)
            {
                direction = temp.direction;
                direction.Normalize();
                if (direction.magnitude < 0.001f)
                {
                    direction = Vector2.up;
                }
                size = temp.size;

                if (listCorners == null)
                {
                    listCorners = new List<Vector2>(4);
                }
                else
                {
                    listCorners.Clear();
                }
                listCorners.Add(Transform(size.x / 2.0f, size.y / 2.0f));
                listCorners.Add(Transform(size.x / 2.0f, -size.y / 2.0f));
                listCorners.Add(Transform(-size.x / 2.0f, -size.y / 2.0f));
                listCorners.Add(Transform(-size.x / 2.0f, size.y / 2.0f));
            }
            else
            {
                direction = Vector2.up;
                size = Vector2.zero;
                if (listCorners != null)
                {
                    listCorners.Clear();
                }
            }
        }

        Vector2 Transform(float x, float y)
        {
            Vector2 result = Vector2.zero;
            Vector2 right = new Vector2(direction.y, -direction.x);
            result.x = x * right.x + y * direction.x;
            result.y = x * right.y + y * direction.y;
            result += position;
            return result;
        }

        public override bool IsEqual(Block2D rhs)
        {
            Rectangle temp = rhs as Rectangle;
            return (temp != null &&
                base.IsEqual(rhs) &&
                IsEqual(direction, temp.direction) &&
                IsEqual(size, temp.size));
        }
    }
}
