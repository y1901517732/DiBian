using UnityEngine;
using System;
//using Assets.Scripts.Logic.Utility;
using SimpleAI.Planning;
using SilkRoads.Blade.Bit;
using System.Collections.Generic;
using SilkRoads.Common.Utility;

public class SimpleWorld : Singleton<SimpleWorld>
{
    public const float FLOAT_THRESHHOLD = 0.0001f;
    public enum eNeighborDirection
    {
        kNoNeighbor = -1,
        kLeft,
        kTL,//上左
        kTop,
        kTR,//上右
        kRight,
        KBR,//下右
        kBottom,
        kBL,//下左
        kNumNeighbors
    };

    public enum E_LayerType
    {
        e_ground = 0,
        e_middle = 1,
        e_hight = 2,
        e_airwall = 3
    };


    public struct CellCoordinate
    {
        public int row;
        public int column;

        public CellCoordinate(int defaultValue)
        {
            row = defaultValue;
            column = defaultValue;
        }
        public CellCoordinate(int r, int c)
        {
            row = r;
            column = c;
        }
        public bool IsEqual(CellCoordinate rhs)
        {
            return (row==rhs.row && column == rhs.column);
        }

        public string GetString()
        {
            string str = "[row:" + row+ ", column:" + column + "]";
            return str;
        }
    }

    public static float c_cellSize = 1.0f;
    public static float c_cellSizeFactor = 1.0f/ c_cellSize;
    //是否飞行
    //public static bool Flying = false;
    public static E_LayerType m_bflag = E_LayerType.e_ground;
    //记录阻挡信息的byte数组
    byte[,] m_solidList;
    //动态阻档
    bool[,] m_dynSolidList;

    public Dictionary<int, Block2D> mDicDynamicBlock = null;
    int mNextDynamicID = 1;

    //阻挡信息的长宽
    public int m_numberOfSide_wide = 0;
    public int m_numberOfSide_hight = 0;
    public float m_numberOfSide_widef = 0;
    public float m_numberOfSide_hightf = 0;
    public int m_numberOfSide_count = 0;

    //阻挡信息的起始位置
    int m_block_index = 4;

    List<Vector3> mListTempPos = new List<Vector3>(0);
    List<CellCoordinate> mListTempCellCoordinate = new List<CellCoordinate>();

    public bool mIsOnlyDynamicBlocked = false;
    public bool mCheckDynamicBlock = true;

    static Vector3 c_InvalidPos = Vector3.zero;

    static GameObject obj;
    #region 寻路权重
    public float GetHCost(int startIndex, int goalIndex)
    {
        Vector3 startPos = GetPosByIndex(startIndex);
        Vector3 goalPos = GetPosByIndex(goalIndex);
        float cost = 0.0f;
        float heuristicWeight = 2.0f;
        //float cost = heuristicWeight * Vector3.Distance(startPos, goalPos);
        if (IsAirWall(startIndex, m_bflag))
        {
            cost = heuristicWeight * Vector3.Distance(startPos, goalPos);
            cost = cost + Mathf.Abs(goalPos.y - startPos.y) * heuristicWeight;
        }
        else
        {
            cost = Vector3.Distance(startPos, goalPos);
            cost = cost + Mathf.Abs(goalPos.y - startPos.y) * 1.0f;
        }
        return cost;
    }

    //计算花费
    public float GetGCost(int startIndex, int goalIndex)
    {
        Vector3 startPos = GetPosByIndex(startIndex);
        Vector3 goalPos = GetPosByIndex(goalIndex);
        float cost = Vector3.Distance(startPos, goalPos);
        if (IsAirWall(goalIndex, m_bflag))
        {
            //GameLog.Error ("IsAirWall:"+ cost);
            cost += 2f;
        }

        return cost;
    }

    public float GetGCost(Vector3 startPos, Vector3 goalPos, bool checkBlock = true)
    {
        Vector3 offset = goalPos - startPos;
        offset.y = 0.0f;
        float length = offset.magnitude;
        if (length <= 0.0f)
        {
            return 0.0f;
        }
        float cost = length;
        List<CellCoordinate> list = GetAllCells(startPos, goalPos);
        if (list == null || list.Count <= 1)
        {
            return cost;
        }
        for (int i = 0; i < list.Count; ++i)
        {
            CellCoordinate cell = list[i];
            if (IsAirWall(cell))
            {
                //GameLog.Error ("IsAirWall:"+ cost);
                cost += 2.0f;
            }
            if (checkBlock && IsBlocked(cell))
            {
                return 100000000.0f;//blocked
            }
        }
        return cost;
    }

    public List<CellCoordinate> GetAllCells(Vector3 startPos, Vector3 goalPos, bool showLog = false)
    {
        mListTempPos.Clear();
        mListTempCellCoordinate.Clear();
        if (c_cellSize <= 0.0f)
        {
            return mListTempCellCoordinate;
        }
        Vector3 start = startPos * c_cellSizeFactor;
        start.y = 0.0f;
        Vector3 goal = goalPos * c_cellSizeFactor;
        goal.y = 0.0f;
        Vector3 dir = goal - start;
        if (dir.sqrMagnitude <= 0.0f)
        {
            mListTempPos.Add(start);
        }
        else
        {
            dir.Normalize();
            bool inverseXZ = false;
            if (Mathf.Abs(dir.x) < Mathf.Abs(dir.z))
            {
                float temp = dir.x;
                dir.x = dir.z;
                dir.z = temp;

                temp = start.x;
                start.x = start.z;
                start.z = temp;

                temp = goal.x;
                goal.x = goal.z;
                goal.z = temp;

                inverseXZ = true;
            }
            int xStep = (dir.x > 0.0f ? 1 : -1);
            int xStart = (int)Mathf.Floor(start.x) + (xStep > 0 ? xStep : 0);//included
            int xGoal = (int)Mathf.Floor(goal.x) + (xStep > 0 ? xStep : 0);//not included
            AddTempPos(start, dir, true);
            for (int x = xStart; x != xGoal; x += xStep)
            {
                float z = start.z + (x - start.x) / dir.x * dir.z;
                AddTempPos(new Vector3(x, 0.0f, z), dir, false);
            }
            AddTempPos(goal, dir, true);
            if (inverseXZ)
            {
                for (int i = 0; i < mListTempPos.Count; ++i)
                {
                    Vector3 pos = mListTempPos[i];
                    mListTempPos[i] = new Vector3(pos.z, pos.y, pos.x);
                }
            }
        }

        if (showLog)
        {
            GameLog.Error("[" + startPos.x + "," + startPos.z + "] -> [" + goalPos.x + "," + goalPos.z + "]");
        }
        for (int i = 0; i < mListTempPos.Count; ++i)
        {
            Vector3 realPos = mListTempPos[i] * c_cellSize;
            CellCoordinate cellCoordinate = GetCellCoordinateByPos(realPos);
            if (mListTempCellCoordinate.Count > 0 && mListTempCellCoordinate[mListTempCellCoordinate.Count - 1].IsEqual(cellCoordinate))
            {
                continue;
            }
            mListTempCellCoordinate.Add(cellCoordinate);
            if (showLog)
            {
                GameLog.Error(mListTempCellCoordinate.Count + 
                                ": [" + realPos.x + "," + realPos.z + "]  cell:" + cellCoordinate.GetString()+
                                " blocked:" + IsBlocked(cellCoordinate));
            }
        }
        return mListTempCellCoordinate;
    }

    public List<CellCoordinate> GetAllCells(Circle circle)
    {
        mListTempCellCoordinate.Clear();
        if (c_cellSize <= 0.0f)
        {
            return mListTempCellCoordinate;
        }
        if(circle==null || circle.radius<=0.0f)
        {
            GameLog.Error("circle is null or circle.radius is 0");
            return mListTempCellCoordinate;
        }
        Bounds2D bounds2D = new Bounds2D();
        bounds2D.Init(circle.position);
        bounds2D.Encapsulate(circle.position + circle.radius * Vector2.up);
        bounds2D.Encapsulate(circle.position + circle.radius * Vector2.down);
        bounds2D.Encapsulate(circle.position + circle.radius * Vector2.left);
        bounds2D.Encapsulate(circle.position + circle.radius * Vector2.right);

        Vector2 min = bounds2D.Min();
        Vector2 max = bounds2D.Max();
        int minColumn = Mathf.FloorToInt(min.x * c_cellSizeFactor);
        int maxColumn = Mathf.FloorToInt(max.x * c_cellSizeFactor);
        int minRow = Mathf.FloorToInt(min.y * c_cellSizeFactor);
        int maxRow = Mathf.FloorToInt(max.y * c_cellSizeFactor);
        for (int column = minColumn; column <= maxColumn; ++column)
        {
            for (int row = minRow; row <= maxRow; ++row)
            {
                CellCoordinate cell = new CellCoordinate();
                cell.row = row;
                cell.column = column;
                if (cell.row >= 0 &&
                    cell.row < m_numberOfSide_hight &&
                    cell.column >= 0 &&
                    cell.column < m_numberOfSide_wide)
                {
                    mListTempCellCoordinate.Add(cell);
                }
            }
        }

        float halfCellSize = c_cellSize * 0.5f;
        float edge_distance = halfCellSize + circle.radius + FLOAT_THRESHHOLD;
        float radiusSquare = circle.radius * circle.radius + FLOAT_THRESHHOLD;
        for (int j = 0; j < mListTempCellCoordinate.Count; ++j)
        {
            CellCoordinate cell = mListTempCellCoordinate[j];
            Vector2 cellCenter = new Vector2((cell.column + 0.5f) * c_cellSize, (cell.row + 0.5f) * c_cellSize);
            Vector2 offset = circle.position - cellCenter;
            if (Mathf.Abs(offset.x) < halfCellSize)
            {
                if (Mathf.Abs(offset.y) > edge_distance)
                {
                    mListTempCellCoordinate.RemoveAt(j);
                    --j;
                }
                continue;
            }
            if (Mathf.Abs(offset.y) < halfCellSize)
            {
                if (Mathf.Abs(offset.x) > edge_distance)
                {
                    mListTempCellCoordinate.RemoveAt(j);
                    --j;
                }
                continue;
            }
            Vector2 corner = cellCenter;
            corner.x += offset.x < 0 ? -halfCellSize : halfCellSize;
            corner.y += offset.y < 0 ? -halfCellSize : halfCellSize;
            float squareDistance = (corner - circle.position).sqrMagnitude;
            if(squareDistance > radiusSquare)
            {
                mListTempCellCoordinate.RemoveAt(j);
                --j;
            }
        }

        return mListTempCellCoordinate;
    }

    public List<CellCoordinate> GetAllCells(Rectangle rectangle)
    {
        mListTempCellCoordinate.Clear();
        if (c_cellSize <= 0.0f)
        {
            return mListTempCellCoordinate;
        }
        if (rectangle==null || rectangle.listCorners == null)
        {
            GameLog.Error("rectangle or rectangle.listCorners is null");
            return mListTempCellCoordinate;
        }
        if (rectangle.listCorners.Count != 4)
        {
            GameLog.Error("rectangle.listCorners.Count is not 4: " + rectangle.listCorners.Count);
            return mListTempCellCoordinate;
        }
        Bounds2D bounds2D = new Bounds2D();
        bounds2D.Init(rectangle.listCorners[0]);
        for (int i = 1; i < rectangle.listCorners.Count; ++i)
        {
            bounds2D.Encapsulate(rectangle.listCorners[i]);
        }

        if (bounds2D.Extents().x < FLOAT_THRESHHOLD && bounds2D.Extents().y < FLOAT_THRESHHOLD)
        {
            CellCoordinate cell = new CellCoordinate();
            cell.row = (int)(rectangle.listCorners[0].y * c_cellSizeFactor);
            cell.column = (int)(rectangle.listCorners[0].x * c_cellSizeFactor);
            if (cell.row >= 0 &&
                cell.row < m_numberOfSide_hight &&
                cell.column >= 0 &&
                cell.column < m_numberOfSide_wide)
            {
                mListTempCellCoordinate.Add(cell);
            }
            return mListTempCellCoordinate;
        }

        Vector2 min = bounds2D.Min();
        Vector2 max = bounds2D.Max();
        int minColumn = Mathf.FloorToInt(min.x * c_cellSizeFactor);
        int maxColumn = Mathf.FloorToInt(max.x * c_cellSizeFactor);
        int minRow = Mathf.FloorToInt(min.y * c_cellSizeFactor);
        int maxRow = Mathf.FloorToInt(max.y * c_cellSizeFactor);
        for (int column = minColumn; column <= maxColumn; ++column)
        {
            for (int row = minRow; row <= maxRow; ++row)
            {
                CellCoordinate cell = new CellCoordinate();
                cell.row = row;
                cell.column = column;
                if (cell.row >= 0 &&
                    cell.row < m_numberOfSide_hight &&
                    cell.column >= 0 &&
                    cell.column < m_numberOfSide_wide)
                {
                    mListTempCellCoordinate.Add(cell);
                }
            }
        }

        for (int i = 0; i < rectangle.listCorners.Count; ++i)
        {
            Vector2 pre = i > 0 ? rectangle.listCorners[i - 1] : rectangle.listCorners[rectangle.listCorners.Count - 1];
            Vector2 cur = rectangle.listCorners[i];
            Vector2 next = i < (rectangle.listCorners.Count - 1) ? rectangle.listCorners[i + 1] : rectangle.listCorners[0];
            Vector2 offset = cur - pre;
            if (offset.sqrMagnitude <= 0.0f)
            {
                continue;
            }
            Vector2 right = new Vector2(offset.y, -offset.x).normalized;
            float curDistance = Vector2.Dot(cur, right);
            float nextDistance = Vector2.Dot(next, right);
            if (nextDistance == curDistance)
            {
                GameLog.Error("SimpleWorld.GetAllCells(): nextDistance==curDistance");
                continue;
            }
            float discardDistance = c_cellSize;
            float temp = offset.x * offset.y;
            if (temp > 0.0f)
            {
                discardDistance = Mathf.Abs(Vector2.Dot(new Vector2(0.5f, -0.5f), right) * c_cellSize);
            }
            else if (temp < 0.0f)
            {
                discardDistance = Mathf.Abs(Vector2.Dot(new Vector2(0.5f, 0.5f), right) * c_cellSize);
            }
            else
            {
                discardDistance = c_cellSize;
            }
            discardDistance += FLOAT_THRESHHOLD;
            bool discardOutside = (nextDistance < curDistance);
            discardDistance = curDistance + (discardOutside ? discardDistance : -discardDistance);
            for (int j = 0; j < mListTempCellCoordinate.Count; ++j)
            {
                CellCoordinate cell = mListTempCellCoordinate[j];
                Vector2 center = new Vector2((cell.column + 0.5f) * c_cellSize, (cell.row + 0.5f) * c_cellSize);
                float centerDistance = Vector2.Dot(center, right);
                if ((discardOutside && centerDistance > discardDistance) ||
                   (!discardOutside && centerDistance < discardDistance))
                {
                    mListTempCellCoordinate.RemoveAt(j);
                    --j;
                }
            }
        }
        return mListTempCellCoordinate;
    }

    void AddTempPos(Vector3 pos, Vector3 dir, bool isStartOrGoal)
    {
        int xStep = (dir.x > 0.0f ? 1 : -1);
        int zStep = (dir.z > 0.0f ? 1 : -1);
        float xRound = Mathf.Round(pos.x);
        float zRound = Mathf.Round(pos.z);
        if (Mathf.Abs(zRound - pos.z) < FLOAT_THRESHHOLD)
        {
            if (Mathf.Abs(xRound - pos.x) < FLOAT_THRESHHOLD)
            {
                mListTempPos.Add(new Vector3(xRound - xStep * FLOAT_THRESHHOLD, 0.0f, zRound - zStep * FLOAT_THRESHHOLD));
                mListTempPos.Add(new Vector3(xRound - xStep * FLOAT_THRESHHOLD, 0.0f, zRound + zStep * FLOAT_THRESHHOLD));
                mListTempPos.Add(new Vector3(xRound + xStep * FLOAT_THRESHHOLD, 0.0f, zRound - zStep * FLOAT_THRESHHOLD));
                mListTempPos.Add(new Vector3(xRound + xStep * FLOAT_THRESHHOLD, 0.0f, zRound + zStep * FLOAT_THRESHHOLD));
            }
            else
            {
                mListTempPos.Add(new Vector3(pos.x, 0.0f, zRound - zStep * FLOAT_THRESHHOLD));
                mListTempPos.Add(new Vector3(pos.x, 0.0f, zRound + zStep * FLOAT_THRESHHOLD));
            }
            return;
        }
        if (isStartOrGoal)
        {
            if (Mathf.Abs(xRound - pos.x) < FLOAT_THRESHHOLD)
            {
                mListTempPos.Add(new Vector3(xRound - xStep * FLOAT_THRESHHOLD, 0.0f, pos.z));
                mListTempPos.Add(new Vector3(xRound + xStep * FLOAT_THRESHHOLD, 0.0f, pos.z));
            }
            else
            {
                mListTempPos.Add(pos);
            }
        }
        else
        {
            Vector3 newPos = new Vector3(pos.x + xStep * FLOAT_THRESHHOLD, 0.0f, pos.z);
            if (mListTempPos.Count > 0)
            {
                Vector3 lastPos = mListTempPos[mListTempPos.Count - 1];
                if (Mathf.FloorToInt(lastPos.z) != Mathf.FloorToInt(newPos.z))
                {
                    mListTempPos.Add(new Vector3(pos.x - xStep * FLOAT_THRESHHOLD, 0.0f, pos.z));
                }
            }
            mListTempPos.Add(newPos);
        }
    }

    public float GetDistance(int startIndex, int goalIndex)
    {
        Vector3 startPos = GetPosByIndex(startIndex);
        Vector3 goalPos = GetPosByIndex(goalIndex);
        return Vector3.Distance(startPos, goalPos);
    }

    #endregion

    #region pos与index的相互转换
    public Vector3 GetPosByIndex(int index)
    {
        if (!IsInBounds(index))
        {
            return c_InvalidPos;
        }
        int col = GetColumn(index);
        int row = GetRow(index);
        Vector3 cellPosition = new Vector3(row * c_cellSize + 0.5f, 0, col * c_cellSize + 0.5f);
        return cellPosition;
    }

    public void DebugToShow()
    {
        for (int i = 0; i < m_numberOfSide_wide * m_numberOfSide_hight; i++)
        {
            GameLog.Warn(i + ":" + GetPosByIndex(i) + "||");
        }
    }

    public int GetIndexByPos(Vector3 pos)
    {
        if (!IsInBounds(pos))
        {
            return PathNode.kInvalidIndex;
        }

        int row = (int)(pos.x * c_cellSizeFactor);
        int col = (int)(pos.z * c_cellSizeFactor);

        return (row * m_numberOfSide_hight + col);
    }

    public CellCoordinate GetCellCoordinateByPos(Vector3 pos)
    {
        CellCoordinate coordinate = new CellCoordinate(-1);
        if (!IsInBounds(pos))
        {
            return coordinate;
        }
        coordinate.row = (int)(pos.x * c_cellSizeFactor);
        coordinate.column = (int)(pos.z * c_cellSizeFactor);
        return coordinate;
    }
    #endregion



    #region 取得地图的一些信息如是否阻挡


    // 判断是否有阻挡
    public bool IsBlocked(int index, E_LayerType bflag)
    {
        mIsOnlyDynamicBlocked = false;
        if (m_numberOfSide_hight <= 0 || m_numberOfSide_wide <= 0 || c_cellSize <= 0.0f)
        {
            return true;
        }
        return IsBlocked(GetRow(index), GetColumn(index), bflag);
    }

    // 判断是否有阻挡
    bool IsBlocked(CellCoordinate cell)
    {
        return IsBlocked(cell.row, cell.column);
    }

    bool IsBlocked(int row, int column)
    {
        return IsBlocked(row, column, m_bflag);
    }
    bool IsBlocked(int row, int column, E_LayerType bflag)
    {
        mIsOnlyDynamicBlocked = false;
        if (row < 0 || row >= m_numberOfSide_wide || column < 0 || column >= m_numberOfSide_hight)
        {
            return true;
        }
        byte solid = m_solidList[row, column];
        bool isSolid = false;
        bool t_isairwall = false;
        switch (bflag)
        {
            case E_LayerType.e_ground:
                isSolid = BitHelper.BitCheck(solid, (int)E_LayerType.e_ground);
                //t_isairwall = BitHelper.BitCheck(solid, (int)E_LayerType.e_airwall);
                break;
            case E_LayerType.e_middle:
                isSolid = BitHelper.BitCheck(solid, (int)E_LayerType.e_middle);
                break;
            case E_LayerType.e_hight:
                isSolid = BitHelper.BitCheck(solid, (int)E_LayerType.e_hight);
                break;
            default:
                isSolid = false;
                break;
        }
        //GameLog.Warn ("IsBlocked(int index, E_LayerType bflag): " + isSolid + "   cellIndex:" + index);
        if (t_isairwall || isSolid)
        {
            return true;
        }
        if (mCheckDynamicBlock && m_dynSolidList[row, column])
        {
            mIsOnlyDynamicBlocked = true;
            return true;
        }
        return false;
    }

    public bool IsBlocked(Vector3 startPos, Vector3 goalPos, bool checkAirWall = false)
    {
        mIsOnlyDynamicBlocked = false;
        Vector3 offset = goalPos - startPos;
        offset.y = 0.0f;
        float length = offset.magnitude;
        if (length <= 0.0f)
        {
            return false;
        }
        if (c_cellSize <= 0.0f)
        {
            return false;
        }
        int num = (int)(5 * length * c_cellSizeFactor) + 1;
        Vector3 step = offset / num;
        int curIndex = GetIndexByPos(startPos);
        if (IsBlocked(curIndex))
        {
            return true;//blocked
        }
        Vector3 curPos = startPos;
        for (int i = 0; i < num; ++i)
        {
            curPos += step;
            int tempIndex = GetIndexByPos(curPos);
            if (tempIndex == curIndex)
            {
                continue;
            }
            curIndex = tempIndex;
            if (checkAirWall && IsAirWall(curIndex, m_bflag))
            {
                return true;//blocked
            }
            if (IsBlocked(curIndex))
            {
                return true;//blocked
            }
        }
        return false;
    }


    public bool GetBlockNeighbors(int index)
    {
        for (int i = 0; i < (int)eNeighborDirection.kNumNeighbors; i++)
        {

            int neighborIndex = GetNeighbor(index, (eNeighborDirection)i);
            if (neighborIndex == PathNode.kInvalidIndex)
            {
                continue;
            }

            if (IsBlocked(neighborIndex))
            {
                return true;
            }

        }
        return false;
    }

    public bool IsAirWall(int index, E_LayerType bflag)
    {
        return IsAirWall(GetRow(index), GetColumn(index), bflag);
    }

    public bool IsAirWall(CellCoordinate cell)
    {
        return IsAirWall(cell.row, cell.column, m_bflag);
    }

    public bool IsAirWall(int row, int column, E_LayerType bflag)
    {
        if (!IsInBounds(row, column))
        {
            return true;
        }
        byte solid = m_solidList[row, column];
        bool t_isairwall = false;
        if (bflag == E_LayerType.e_ground)
        {
            t_isairwall = BitHelper.BitCheck(solid, (int)E_LayerType.e_airwall);
        }
        return t_isairwall;
    }
    public bool IsBlocked(int cellIndex)
    {
        return IsBlocked(cellIndex, m_bflag);
    }

    public bool IsBlocked(Vector3 pos)
    {
        return IsBlocked(pos, m_bflag);
    }

    // 根据骑乘状态判断目标点是否有阻挡（用于下坐骑之前判断）;
    public bool IsBlocked(Vector3 pos, E_LayerType bflag)
    {
        if (!IsInBounds(pos))
        {
            return true;
        }

        int col = (int)((pos.x/*+0.5f*/) * c_cellSizeFactor);
        int row = (int)((pos.z/*+0.5f*/) * c_cellSizeFactor);
        //GameLog.Warn ("IsBlocked: " + pos + "   cellIndex:" + cellIndex);
        return IsBlocked(col,row, bflag);
    }

    //获取一个障碍点附近的可达点
    public bool GetNearbyPassablePosition(out Vector3 newPosition, Vector3 curPosition, int maxRadius = 2)
    {
        newPosition = curPosition;
        if (!IsBlocked(curPosition))
        {
            return true;
        }
        for (int radius = 1; radius <= maxRadius; ++radius)
        {
            {
                Vector3 leftBottom;
                leftBottom.y = curPosition.y;
                leftBottom.x = Mathf.FloorToInt(curPosition.x) + 0.5f - radius;
                leftBottom.z = Mathf.FloorToInt(curPosition.z) + 0.5f - radius;
                //bottom
                for (int i = 0; i < (radius * 2 + 1); ++i)
                {
                    Vector3 bottomPos = leftBottom;
                    bottomPos.x += i;
                    if (!IsBlocked(bottomPos))
                    {
                        newPosition = bottomPos;
                        return true;
                    }
                }
                //left
                for (int i = 1; i < (radius * 2 + 1); ++i)
                {
                    Vector3 leftPos = leftBottom;
                    leftPos.z += i;
                    if (!IsBlocked(leftPos))
                    {
                        newPosition = leftPos;
                        return true;
                    }
                }
            }

            {
                Vector3 rightTop;
                rightTop.y = curPosition.y;
                rightTop.x = Mathf.FloorToInt(curPosition.x) + 0.5f + radius;
                rightTop.z = Mathf.FloorToInt(curPosition.z) + 0.5f + radius;
                //top
                for (int i = 0; i < (radius * 2); ++i)
                {
                    Vector3 topPos = rightTop;
                    topPos.x -= i;
                    if (!IsBlocked(topPos))
                    {
                        newPosition = topPos;
                        return true;
                    }
                }
                //right
                for (int i = 1; i < (radius * 2); ++i)
                {
                    Vector3 rightPos = rightTop;
                    rightPos.z -= i;
                    if (!IsBlocked(rightPos))
                    {
                        newPosition = rightPos;
                        return true;
                    }
                }
            }
        }
        return false;
    }

    //向指定方向移动一段距离，如果遇到障碍，沿着障碍物的边缘向前移动
    //只在xz平面上移动，忽略offset的y值
    public Vector3 Move(Vector3 curPosition, Vector3 offset)
    {
        if (m_numberOfSide_wide <= 0 || m_numberOfSide_hight <= 0 || c_cellSize <= 0.0f)
        {
            return curPosition;
        }
        CellCoordinate curCell = new CellCoordinate((int)(curPosition.z * c_cellSizeFactor+1), (int)(curPosition.x * c_cellSizeFactor+1));
        if (IsBlocked(curPosition))
        {
            return curPosition;
        }
        offset.y = 0.0f;
        Vector3 targetPosition = curPosition + offset;
        CellCoordinate targetCell = new CellCoordinate((int)(targetPosition.z * c_cellSizeFactor), (int)(targetPosition.x * c_cellSizeFactor));
        if (targetCell.IsEqual(curCell))
        {
            //起始点与目标点在同一个格子内
            return targetPosition;
        }
        if (Math.Abs(targetCell.row - curCell.row) <= 1 && Math.Abs(targetCell.column - curCell.column) <= 1)
        {
            //两个格子紧挨着,是邻居
            if (!IsBlocked(targetCell))
            {
                return targetPosition;
            }
        }
        else
        {
            //目标格子很远，找到路上的第一个障碍格子,记录在targetCell
            float offsetDistance = offset.magnitude;
            if (offsetDistance <= 0.0f)
            {
                GameLog.Error("Vector3 SimpleWorld.Move(Vector3 curPosition, Vector3 offset): How does this happen? offsetDistance:" + offsetDistance);
                return curPosition;
            }
            CellCoordinate currentCell = new CellCoordinate(-1);
            CellCoordinate blockCell = new CellCoordinate(-1);
            bool blocked = false;
            List<CellCoordinate> list = GetAllCells(curPosition, targetPosition);
            for (int i = 0; i < list.Count; ++i)
            {
                CellCoordinate cell = list[i];
                if (IsBlocked(cell))
                {
                    blockCell = cell;
                    blocked = true;
                    break;
                }
                currentCell = cell;
            }
            if (!blocked)
            {
                return targetPosition;
            }
            targetCell = blockCell;
            curCell = currentCell;
        }
        //targetCell is blocked 
        if (Math.Abs(targetCell.row - curCell.row) > 1 || Math.Abs(targetCell.column - curCell.column) > 1)
        {
            GameLog.Error("Vector3 SimpleWorld.Move(Vector3 curPosition, Vector3 offset): current cell and target cell are not neighbors. [" + curCell.row + "," + curCell.column + "] -> " + "[" + targetCell.row + "," + targetCell.column + "]");
            return curPosition;
        }

        if (targetCell.IsEqual(curCell))
        {
            GameLog.Error("Vector3 SimpleWorld.Move(Vector3 curPosition, Vector3 offset): current cell is the same with target cell. [" + curCell.row + "," + curCell.column + "]");
            return curPosition;
        }

        Vector3 curCellCenterPosition = new Vector3((curCell.column + 0.5f) * c_cellSize, 0, (curCell.row + 0.5f) * c_cellSize);
        Vector3 curCellCornerPosition = curCellCenterPosition + new Vector3(targetCell.column - curCell.column, 0.0f, targetCell.row - curCell.row) * (0.5f - FLOAT_THRESHHOLD);//不用0.5时因为不想走到最角上，以免卡在不可达区域里。与边界保持0.0002米的距离。
        if (targetCell.row != curCell.row && targetCell.column != curCell.column)
        {
            //斜对角障碍
            if (Mathf.Abs(offset.z) > Mathf.Abs(offset.x))
            {
                if (!IsBlocked(targetCell.row, curCell.column))
                {
                    //Find it!
                    return new Vector3(curCellCornerPosition.x, curPosition.y, ClampPositionInCell(targetPosition.z, targetCell.row));
                }
                if (!IsBlocked(curCell.row, targetCell.column))
                {
                    //Find it!
                    return new Vector3(ClampPositionInCell(targetPosition.x, targetCell.column), curPosition.y, curCellCornerPosition.z);
                }
            }
            else
            {
                if (!IsBlocked(curCell.row, targetCell.column))
                {
                    //Find it!
                    return new Vector3(ClampPositionInCell(targetPosition.x, targetCell.column), curPosition.y, curCellCornerPosition.z);
                }
                if (!IsBlocked(targetCell.row, curCell.column))
                {
                    //Find it!
                    return new Vector3(curCellCornerPosition.x, curPosition.y, ClampPositionInCell(targetPosition.z, targetCell.row));
                }
            }
        }
        else if (targetCell.row != curCell.row)
        {
            //z方向障碍
            return new Vector3(ClampPositionInCell(targetPosition.x, curCell.column), curPosition.y, curCellCornerPosition.z);
        }
        else if (targetCell.column != curCell.column)
        {
            //x方向障碍
            return new Vector3(curCellCornerPosition.x, curPosition.y, ClampPositionInCell(targetPosition.z, curCell.row));
        }

        return curPosition;
    }

    float ClampPositionInCell(float data, int cellIndex, float threshhold = FLOAT_THRESHHOLD)
    {
        float min = cellIndex * c_cellSize + threshhold;
        float max = (cellIndex + 1) * c_cellSize - threshhold;
        if (data < min)
        {
            return min;
        }
        if (data > max)
        {
            return max;
        }
        return data;
    }
    // X
    private int GetRow(int index)
    {
        int row = index / m_numberOfSide_hight;
        return row;
    }
    // Z
    private int GetColumn(int index)
    {
        int col = index % m_numberOfSide_hight;
        return col;
    }
    #endregion
    public byte GetValue(int row, int column)
    {
        if (IsInBounds(row, column))
        {
            return m_solidList[row, column];
        }

        return 0;
    }
    #region 坐标合法性验证
    public bool IsInBounds(int index)
    {
        return (index >= 0 && index < m_numberOfSide_count);
    }

    public bool IsInBounds(Vector3 pos)
    {
        return (pos.x >= 0 &&
                    pos.x <= m_numberOfSide_widef &&
                    pos.z <= m_numberOfSide_hightf &&
                    pos.z >= 0);
    }
    public bool IsInBounds(int row, int column)
    {
        if (row >= 0 && 
            row < m_numberOfSide_wide && 
            column >= 0 &&
            column < m_numberOfSide_hight)
        {
            return true;
        }
        return false;

    }
    #endregion

    #region 获取邻居节点
    public int GetNeighbors(int index, ref int[] neighbors)
    {
        neighbors = new int[(int)eNeighborDirection.kNumNeighbors];

        for (int i = 0; i < (int)eNeighborDirection.kNumNeighbors; i++)
        {
            neighbors[i] = GetNeighbor(index, (eNeighborDirection)i);
        }

        return (int)eNeighborDirection.kNumNeighbors;
    }

    public int GetEndNeighbors(int index, ref int[] neighbors)
    {
        neighbors = new int[(int)eNeighborDirection.kNumNeighbors];
        int t_count = 0;
        for (int i = 0; i < (int)eNeighborDirection.kNumNeighbors; i++)
        {
            if ((eNeighborDirection)i == eNeighborDirection.kTL || (eNeighborDirection)i == eNeighborDirection.kTR || (eNeighborDirection)i == eNeighborDirection.kBL || (eNeighborDirection)i == eNeighborDirection.KBR)
            {
                continue;
            }
            neighbors[t_count] = GetNeighbor(index, (eNeighborDirection)i);
            t_count++;
        }

        return t_count;
    }

    private int GetNeighbor(int index, eNeighborDirection neighborDirection)
    {
        Vector3 neighborPos = GetPosByIndex(index);

        switch (neighborDirection)
        {
            case eNeighborDirection.kLeft:
                neighborPos.x -= c_cellSize;
                break;
            case eNeighborDirection.kTop:
                neighborPos.z += c_cellSize;
                break;
            case eNeighborDirection.kRight:
                neighborPos.x += c_cellSize;
                break;
            case eNeighborDirection.kBottom:
                neighborPos.z -= c_cellSize;
                break;
            case eNeighborDirection.kTL:
                neighborPos.z += c_cellSize;
                neighborPos.x -= c_cellSize;
                break;
            case eNeighborDirection.kTR:
                neighborPos.z += c_cellSize;
                neighborPos.x += c_cellSize;
                break;
            case eNeighborDirection.kBL:
                neighborPos.z -= c_cellSize;
                neighborPos.x -= c_cellSize;
                break;
            case eNeighborDirection.KBR:
                neighborPos.z -= c_cellSize;
                neighborPos.x += c_cellSize;
                break;
            default:
                System.Diagnostics.Debug.Assert(false);
                break;
        };

        int neighborIndex = GetIndexByPos(neighborPos);
        if (!IsInBounds(neighborIndex))
        {
            neighborIndex = (int)eNeighborDirection.kNoNeighbor;
        }

        return neighborIndex;
    }
    #endregion

    #region 加载阻挡信息
    public void LoadBlockDate(byte[] blockFile)
    {
        try
        {
            LoadBlockFile(blockFile);
        }
        catch (System.Exception ex)
        {
            GameLog.Error(ex.Message);
        }

    }

    public void LoadAStarInfo(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        // string[] paths = GetBlockPaths(sceneName);


        UnityEngine.Object resObj = Resources.Load(sceneName) as UnityEngine.Object;
        if (resObj != null)
        {
            TextAsset textAs = (TextAsset)resObj;
            SimpleWorld.Instance.LoadBlockDate(textAs.bytes);
        }
    }


    public void LoadBlockFile(byte[] blockFile)
    {
        if (blockFile == null || blockFile.Length < 2)
        {
            GameLog.Debug("load an empty blockfile");
            return;
        }
        m_numberOfSide_wide = (UInt16)(blockFile[0] << 8);
        m_numberOfSide_wide = (UInt16)(m_numberOfSide_wide | blockFile[1]);
        m_numberOfSide_widef = m_numberOfSide_wide * c_cellSize;
        m_numberOfSide_hight = (UInt16)(blockFile[2] << 8);
        m_numberOfSide_hight = (UInt16)(m_numberOfSide_hight | blockFile[3]);
        m_numberOfSide_hightf = m_numberOfSide_hight * c_cellSize;
        m_numberOfSide_count = m_numberOfSide_wide * m_numberOfSide_hight;

        if (m_numberOfSide_count + m_block_index != blockFile.Length)
        {
            GameLog.Debug("the length of the blockfile is not right");
            return;
        }
        m_solidList = new byte[m_numberOfSide_wide, m_numberOfSide_hight];
        m_dynSolidList = new bool[m_numberOfSide_wide, m_numberOfSide_hight];
        for (int i = m_block_index; i < blockFile.Length; i++)
        {
            //int col = GetColumn(i - m_block_index+1);
            //int row = GetRow(i - m_block_index+1);
            int col = (i - m_block_index) % m_numberOfSide_wide;
            int row = (i - m_block_index) / m_numberOfSide_wide;
            
            //jiabin modify
            m_solidList[col, row] = blockFile[i];
            m_dynSolidList[col, row] = false;
            //m_solidList[row, col] = blockFile[i];
            //m_dynSolidList[row, col] = false;
        }
        //		if (AStarMapPathShow.IsShow() && AStarMapPathShow.GetInstance != null)
        //        {
        //			AStarMapPathShow.GetInstance.InitData(m_numberOfSide_wide, m_numberOfSide_hight);
        //  }

        //Show ();
        //DebugToShow ();
    }
    public void Show()
    {
        if (obj != null)
        {
            GameObject.DestroyImmediate(obj);
        }
        obj = new GameObject("ShowCub");

        ShowCube m_ShowCub = obj.AddComponent<ShowCube>();
        if (m_ShowCub != null)
        {
            m_ShowCub.SetDate(m_solidList, m_numberOfSide_wide, m_numberOfSide_hight, 0f, 0f);

        }
    }

    public byte[,] GetSolidList() { return m_solidList; }
    public bool[,] GetDynSolidList() { return m_dynSolidList; }

    public int GetNumberOfSide_wide() { return m_numberOfSide_wide; }
    public int GetNumberOfSide_hight() { return m_numberOfSide_hight; }

    #endregion

    #region 从A点向一个方向做射线，获取最后一个非阻挡点。
    public Vector3 GetFinalPos(Vector3 currPos, Vector3 dir, float length, float step = 0.5f)
    {
        if (length < step)
        {
            return currPos;
        }

        if (step < 0.01f)
        {
            step = 0.01f;
        }

        dir = dir.normalized;

        float totalLength = length + step - 0.01f;
        Vector3 tmpPos;
        bool bFindFlag = false;
        float loop = step;
        for (; loop < totalLength; loop += step)
        {
            tmpPos = currPos + dir * loop;
            if (IsBlocked(tmpPos))
            {
                bFindFlag = true;
                break;
            }
        }
        if (bFindFlag)
        {
            tmpPos = currPos + dir * (loop - step);
        }
        else
        {
            tmpPos = currPos + dir * length;
        }
        return tmpPos;
    }

    #endregion

    #region 动态阻挡相关
    public void SetDynSolidity(int cellIndex, bool bSolid)
    {
        if (!IsInBounds(cellIndex))
        {
            return;
        }

        int col = GetColumn(cellIndex);
        int row = GetRow(cellIndex);
        m_dynSolidList[row, col] = bSolid;
    }

    public int SetDynSolidity(Block2D block, bool bSolid)
    {
        if (block == null)
        {
            return 0;
        }
        if (mDicDynamicBlock == null)
        {
            mDicDynamicBlock = new Dictionary<int, Block2D>();
        }
        if (bSolid && block.id == 0)
        {
            block.id = mNextDynamicID;
            ++mNextDynamicID;
        }
        Rectangle rectangle = block as Rectangle;
        if(rectangle!=null)
        {
            rectangle.direction.Normalize();
        }

        Block2D old = null;
        if(!mDicDynamicBlock.TryGetValue(block.id, out old))
        {
            old = null;
        }
        if (bSolid)
        {
            if(old != null && old.IsEqual(block))
            {
                return block.id;
            }
        }else
        {
            if (old == null)
            {
                return block.id;
            }
        }

        foreach (KeyValuePair<int, Block2D> temp in mDicDynamicBlock)
        {
            if (temp.Value.listCell != null)
            {
                foreach (CellCoordinate cell in temp.Value.listCell)
                {
                    m_dynSolidList[cell.row, cell.column] = false;
                }
            }
        }
        if (bSolid)
        {
            Block2D curBlock = old;
            if (block is Rectangle)
            {
                if (!(curBlock is Rectangle))
                {
                    curBlock = new Rectangle();
                }
                curBlock.Init(block);
                curBlock.SetCellList(GetAllCells(curBlock as Rectangle));
                
            }
            else if(block is Circle)
            {
                if (!(curBlock is Circle))
                {
                    curBlock = new Circle();
                }
                curBlock.Init(block);
                curBlock.SetCellList(GetAllCells(curBlock as Circle));
            }
            mDicDynamicBlock[curBlock.id] = curBlock;
        }
        else
        {
            mDicDynamicBlock.Remove(block.id);
        }
        foreach (KeyValuePair<int, Block2D> temp in mDicDynamicBlock)
        {
            if (temp.Value.listCell != null)
            {
                foreach (CellCoordinate cell in temp.Value.listCell)
                {
                    m_dynSolidList[cell.row, cell.column] = true;
                }
            }
        }
        return block.id;
    }

    public void DynRasterize(Collider obj, bool add)
    {
        if (null == obj)
        {
            return;
        }
        Bounds bounds = obj.bounds;
        int colMin = (int)(bounds.min.x * c_cellSizeFactor);
        int colMax = (int)(bounds.max.x * c_cellSizeFactor) + 1;
        int rowMin = (int)(bounds.min.z * c_cellSizeFactor);
        int rowMax = (int)(bounds.max.z * c_cellSizeFactor) + 1;
        if (colMin < 0 || colMax > m_numberOfSide_wide
            || rowMin < 0 || rowMax > m_numberOfSide_hight)
        {
            GameLog.Debug("the position of the door maybe wrong, or the stupid coder made some mistakes");
            return;
        }
        for (int column = colMin; column <= colMax; ++column)
        {
            for (int row = rowMin; row <= rowMax; ++row)
            {
                m_dynSolidList[column, row] = add;
                //m_dynSolidList[row, column] = add;
            }
        }
    }
    public void SetDynSolidity(float minX, float maxX, float minZ, float maxZ, bool bSolid)
    {
        int colMin = (int)(minX * c_cellSizeFactor);
        int colMax = (int)(maxX * c_cellSizeFactor) + 1;
        int rowMin = (int)(minZ * c_cellSizeFactor);
        int rowMax = (int)(maxZ * c_cellSizeFactor) + 1;

        if (colMin < 0 || colMax > m_numberOfSide_wide
               || rowMin < 0 || rowMax > m_numberOfSide_hight)
        {
            GameLog.Debug("the position of the door maybe wrong, or the stupid coder made some mistakes");
            return;
        }
        for (int column = colMin; column <= colMax; ++column)
        {
            for (int row = rowMin; row <= rowMax; ++row)
            {
                m_dynSolidList[column, row] = bSolid;
            }
        }
    }

    #region 获取优化路径，具体算法没看，直接拷过来的
    void ComputePortals(Vector3[] roughPath, out Vector3[] aLeftEndPts, out Vector3[] aRightEndPts)
    {
        aLeftEndPts = null;
        aRightEndPts = null;

        if (roughPath.Length < 2)
        {
            return;
        }

        aLeftEndPts = new Vector3[roughPath.Length - 1];
        aRightEndPts = new Vector3[roughPath.Length - 1];

        for (int i = 0; i < roughPath.Length - 1; i++)
        {
            Vector3 currentPos = roughPath[i];
            Vector3 nextPos = roughPath[i + 1];
            Vector3 leftPoint, rightPoint;
            ComputePortal(currentPos, nextPos, out leftPoint, out rightPoint);
            aLeftEndPts[i] = leftPoint;
            aRightEndPts[i] = rightPoint;
        }
    }

    void ComputePortal(Vector3 startPos, Vector3 endPos, out Vector3 leftPoint, out Vector3 rightPoint)
    {
        leftPoint = Vector3.zero;
        rightPoint = Vector3.zero;

        int startCellIndex = GetIndexByPos(startPos);
        int endCellIndex = GetIndexByPos(endPos);

        Bounds startCellBounds = GetCellBounds(startCellIndex);
        eNeighborDirection neighborDirection = GetNeighborDirection(startCellIndex, endCellIndex);
        switch (neighborDirection)
        {
            case eNeighborDirection.kTop:
                leftPoint = new Vector3(startCellBounds.min.x, startCellBounds.center.y, startCellBounds.max.z);
                rightPoint = new Vector3(startCellBounds.max.x, startCellBounds.center.y, startCellBounds.max.z);
                break;
            case eNeighborDirection.kRight:
                leftPoint = new Vector3(startCellBounds.max.x, startCellBounds.center.y, startCellBounds.max.z);
                rightPoint = new Vector3(startCellBounds.max.x, startCellBounds.center.y, startCellBounds.min.z);
                break;
            case eNeighborDirection.kBottom:
                leftPoint = new Vector3(startCellBounds.max.x, startCellBounds.center.y, startCellBounds.min.z);
                rightPoint = new Vector3(startCellBounds.min.x, startCellBounds.center.y, startCellBounds.min.z);
                break;
            case eNeighborDirection.kLeft:
                leftPoint = new Vector3(startCellBounds.min.x, startCellBounds.center.y, startCellBounds.min.z);
                rightPoint = new Vector3(startCellBounds.min.x, startCellBounds.center.y, startCellBounds.max.z);
                break;
            case eNeighborDirection.kTL:
                //float temp = startCellBounds.size.x / 2.8f;
                //leftPoint = new Vector3(startCellBounds.min.x - temp, startCellBounds.center.y, startCellBounds.max.z - temp);
                //rightPoint = new Vector3(startCellBounds.max.x - temp, startCellBounds.center.y, startCellBounds.max.z + temp);

                leftPoint = new Vector3(startCellBounds.min.x, startCellBounds.center.y, startCellBounds.center.z);
                rightPoint = new Vector3(startCellBounds.center.x, startCellBounds.center.y, startCellBounds.max.z);
                break;
            case eNeighborDirection.kTR:
                //float temp1 = startCellBounds.size.x / 2.8f;
                //leftPoint = new Vector3(startCellBounds.min.x + temp1, startCellBounds.center.y, startCellBounds.max.z + temp1);
                //rightPoint = new Vector3(startCellBounds.max.x + temp1, startCellBounds.center.y, startCellBounds.max.z - temp1);

                leftPoint = new Vector3(startCellBounds.center.x, startCellBounds.center.y, startCellBounds.max.z);
                rightPoint = new Vector3(startCellBounds.max.x, startCellBounds.center.y, startCellBounds.center.z);
                break;
            case eNeighborDirection.kBL:
                //float temp2 = startCellBounds.size.x / 2.8f;
                //leftPoint = new Vector3(startCellBounds.max.x - temp2, startCellBounds.center.y, startCellBounds.min.z - temp2);
                //rightPoint = new Vector3(startCellBounds.min.x - temp2, startCellBounds.center.y, startCellBounds.min.z + temp2);

                leftPoint = new Vector3(startCellBounds.center.x, startCellBounds.center.y, startCellBounds.min.z);
                rightPoint = new Vector3(startCellBounds.min.x, startCellBounds.center.y, startCellBounds.center.z);
                break;
            case eNeighborDirection.KBR:
                //float temp3 = startCellBounds.size.x / 2.8f;
                //leftPoint = new Vector3(startCellBounds.max.x + temp3, startCellBounds.center.y, startCellBounds.min.z + temp3);
                //rightPoint = new Vector3(startCellBounds.min.x + temp3, startCellBounds.center.y, startCellBounds.min.z - temp3);

                leftPoint = new Vector3(startCellBounds.max.x, startCellBounds.center.y, startCellBounds.center.z);
                rightPoint = new Vector3(startCellBounds.center.x, startCellBounds.center.y, startCellBounds.min.z);
                break;
            default:
                break;
        };
    }

    Bounds GetCellBounds(int index)
    {
        Vector3 cellCenterPos = GetPosByIndex(index);
        Bounds cellBounds = new Bounds(cellCenterPos, new Vector3(1, 1, 1));
        return cellBounds;
    }

    public eNeighborDirection GetNeighborDirection(int index, int neighborIndex)
    {
        for (int i = 0; i < (int)eNeighborDirection.kNumNeighbors; i++)
        {
            int testNeighborIndex = GetNeighbor(index, (eNeighborDirection)i);
            if (testNeighborIndex == neighborIndex)
            {
                return (eNeighborDirection)i;
            }
        }

        return eNeighborDirection.kNoNeighbor;
    }

    public Vector3[] GetSmoothPath(Vector3[] roughPath)
    {
        Int32 count = roughPath.Length;
        Vector3[] aLeftPortalEndPts;
        Vector3[] aRightPortalEndPts;
        ComputePortals(roughPath, out aLeftPortalEndPts, out aRightPortalEndPts);

        Vector3[] smoothPath = SimpleAI.Navigation.PathSmoother.Smooth(roughPath, roughPath[0], roughPath[count - 1], aLeftPortalEndPts, aRightPortalEndPts);
        return smoothPath;
    }

    public Vector3[] GetSmoothPathEx(Vector3[] roughPath)
    {
        if (roughPath == null || roughPath.Length < 1)
        {
            return null;
        }

        if (roughPath.Length == 2)
            return roughPath;

        System.Collections.Generic.List<Vector3> smoothList = new System.Collections.Generic.List<Vector3>();
        smoothList.Add(roughPath[0]);

        Vector3 lastDir = Vector3.zero;
        Vector3 curDir = Vector3.zero;
        int lastPos = 0;

        for (int i = 1; i < roughPath.Length; i++)
        {
            curDir = Vector3.Normalize(roughPath[i] - roughPath[i - 1]);

            if (i != 1 && Vector3.Equals(curDir, lastDir))
            {
                smoothList[lastPos] = roughPath[i];
            }
            else
            {
                smoothList.Add(roughPath[i]);
                lastPos++;
            }

            lastDir = curDir;
        }

        return smoothList.ToArray();
    }
    #endregion

    #endregion

    public Vector3 AutoEludeBlock(Vector3 curPosition, Vector3 curDir)
    {
        int index = GetIndexByPos(curPosition);
        if (index < 0)
            return curPosition;

        float angle = Vector3.Angle(curDir, Vector3.right);
        Vector3 cross = Vector3.Cross(curDir, Vector3.right);

        eNeighborDirection direction = eNeighborDirection.kNoNeighbor;

        int AVGAngle = 360 / 8;
        float halfAngle = 1.0f*AVGAngle/2;

        if (cross.y > 0)
        {
            if (angle <= 180 && angle >= 90)
                angle = 180 - angle + 180;
            else
                angle = 270 + 90 - angle;
        }

        List<int> list_direction = new List<int>();

        if (angle >= 360f - halfAngle && angle < 360 || angle >= 0 && angle < halfAngle)      // 337.5  22.5
            direction = eNeighborDirection.kRight;
        else if (angle >= halfAngle && angle < halfAngle + AVGAngle)    //22.5 67.5
            direction = eNeighborDirection.KBR;
        else if (angle >= halfAngle + AVGAngle && angle < halfAngle + AVGAngle * 2) //67.5 112.5
            direction = eNeighborDirection.kBottom;
        else if (angle >= halfAngle + AVGAngle * 2 && angle < halfAngle + AVGAngle * 3) //112.5 157.5
            direction = eNeighborDirection.kBL;
        else if (angle >= halfAngle + AVGAngle * 3 && angle < halfAngle + AVGAngle * 4) //157.5 202.5
            direction = eNeighborDirection.kLeft;
        else if (angle >= halfAngle + AVGAngle * 4 && angle < halfAngle + AVGAngle * 5) //202.5 247.5
            direction = eNeighborDirection.kTL;
        else if (angle >= halfAngle + AVGAngle * 5 && angle < halfAngle + AVGAngle * 6) //247.5 292.5
            direction = eNeighborDirection.kTop;
        else if (angle >= halfAngle + AVGAngle * 6 && angle < halfAngle + AVGAngle * 7) //292.5 337.5
            direction = eNeighborDirection.kTR;

        switch (direction)
        {
            case eNeighborDirection.kRight:
                {
                    list_direction.Add((int)eNeighborDirection.KBR);
                    list_direction.Add((int)eNeighborDirection.kTR);
                    list_direction.Add((int)eNeighborDirection.kBottom);
                    list_direction.Add((int)eNeighborDirection.kTop);
                }
                break;
            case eNeighborDirection.KBR:
                {
                    list_direction.Add((int)eNeighborDirection.kBottom);
                    list_direction.Add((int)eNeighborDirection.kRight);
                    list_direction.Add((int)eNeighborDirection.kBL);
                    list_direction.Add((int)eNeighborDirection.kTR);
                }
                break;
            case eNeighborDirection.kBottom:
                {
                    list_direction.Add((int)eNeighborDirection.kBL);
                    list_direction.Add((int)eNeighborDirection.KBR);
                    list_direction.Add((int)eNeighborDirection.kLeft);
                    list_direction.Add((int)eNeighborDirection.kRight);
                }
                break;
            case eNeighborDirection.kBL:
                {
                    list_direction.Add((int)eNeighborDirection.kLeft);
                    list_direction.Add((int)eNeighborDirection.kBottom);
                    list_direction.Add((int)eNeighborDirection.kTL);
                    list_direction.Add((int)eNeighborDirection.KBR);
                }
                break;
            case eNeighborDirection.kLeft:
                {
                    list_direction.Add((int)eNeighborDirection.kTL);
                    list_direction.Add((int)eNeighborDirection.kBL);
                    list_direction.Add((int)eNeighborDirection.kTop);
                    list_direction.Add((int)eNeighborDirection.kBottom);
                }
                break;
            case eNeighborDirection.kTL:
                {
                    list_direction.Add((int)eNeighborDirection.kTop);
                    list_direction.Add((int)eNeighborDirection.kLeft);
                    list_direction.Add((int)eNeighborDirection.kTR);
                    list_direction.Add((int)eNeighborDirection.kBL);
                }
                break;
            case eNeighborDirection.kTop:
                {
                    list_direction.Add((int)eNeighborDirection.kTR);
                    list_direction.Add((int)eNeighborDirection.kTL);
                    list_direction.Add((int)eNeighborDirection.kRight);
                    list_direction.Add((int)eNeighborDirection.kLeft);
                }
                break;
            case eNeighborDirection.kTR:
                {
                    list_direction.Add((int)eNeighborDirection.kRight);
                    list_direction.Add((int)eNeighborDirection.kTop);
                    list_direction.Add((int)eNeighborDirection.KBR);
                    list_direction.Add((int)eNeighborDirection.kTL);
                }
                break;
        }

        for (int i = 0; i < list_direction.Count; i++)
        {
            int getNeighbor = GetNeighbor(index, (eNeighborDirection)list_direction[i]);
            if (getNeighbor == (int)eNeighborDirection.kNoNeighbor)
                continue;

            if (IsBlocked(getNeighbor))
                continue;

            return GetPosByIndex(getNeighbor);
        }

        return curPosition;
    }
}