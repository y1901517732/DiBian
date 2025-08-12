/**************************************************************************************************
    注	释：路径平滑，主要用于自动寻路
**************************************************************************************************/

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SilkRoads.Common;
using System;

public class RuntimePathSmoother_Path
{
    public List<Vector3> mPath = new List<Vector3>();
    private int movePathIndex = -1;

    public void Init(Vector3 curPos, Vector3[] pathPos, float smoothDistance = 10.0f)
    {

        Vector3[] smoothPath = SimpleWorld.Instance.GetSmoothPathEx(pathPos);
        if (smoothPath == null || smoothPath.Length == 0)
        {
            GameLog.Error("路径点错误");
            return;
        }

        mPath = null;
        mPath = new List<Vector3>(smoothPath);
        movePathIndex = 0;
    }

    public void Init(Vector3 curPos, Vector3 pathPos, float smoothDistance = 10.0f)
    {
        Vector3[] path = new Vector3[1];
        path[0] = pathPos;
        Init(curPos, path, smoothDistance);
    }

    public void Clear()
    {
        if (mPath != null)
            mPath.Clear();

        movePathIndex = -1;
    }

    public List<Vector3> GetShowPath()
    {
        return mPath;
    }

    public bool Move(out Vector3 position, Vector3 curPosition, float distance)
    {
        position = curPosition;
        if (IsFinished())
            return false;

        Vector3 targetPos = Vector3.zero;
        if (!GetTargetPosition(out targetPos))
            return false;

        curPosition.y = 0;
        curPosition = Vector3.MoveTowards(curPosition, targetPos, distance);

        //位置验证 有飞行
        if (SimpleWorld.Instance.IsBlocked(curPosition))
        {
            movePathIndex = -1;
            return false;
        }

        position = curPosition;
        if (IsArrivedRange(curPosition, targetPos))
            movePathIndex += 1;

        return true;
    }

    public bool IsFinished()
    {
        return movePathIndex < 0 || (mPath != null && movePathIndex >= mPath.Count);
    }

    public void Update()
    {
        if (IsFinished())
            return;
    }


    public Vector3 GetEndPosition()
    {
        if (mPath == null || mPath.Count == 0)
            return Vector3.zero;

        return mPath[mPath.Count - 1];
    }

    public List<Vector3> GetPath(float stepDistance = 10.0f, bool reverse = true)
    {
        return mPath;
    }

    public bool GetTargetPosition(out Vector3 targetPos)
    {
        targetPos = Vector3.zero;
        if (mPath == null || mPath.Count == 0)
            return false;

        if (movePathIndex < 0 || movePathIndex >= mPath.Count)
            return false;

        targetPos = mPath[movePathIndex];

        return true;
    }

    private bool IsArrivedRange(Vector3 curPos, Vector3 targetPos)
    {
        float dist = Vector3.Distance(curPos, targetPos);
        float range = 0.1f;
        if (dist <= range)
            return true;

        return false;
    }

}
