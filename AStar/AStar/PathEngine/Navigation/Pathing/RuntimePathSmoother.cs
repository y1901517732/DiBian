/**************************************************************************************************
    注	释：路径平滑，主要用于自动寻路
**************************************************************************************************/

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SilkRoads.Common;
using System;

public class RuntimePathSmoother
{
    class Segment
    {
        public Vector3 startPos = Vector3.zero;
        public Vector3 direction = Vector3.forward;
        public float length = 0.0f;
        public float weight = 0.0f;//todo: 每一段权重值不变，才能直接算比例 [liudong]
        public float accumulateWeight = 0.0f;

        public void Clear()
        {
            startPos = Vector3.zero;
            direction = Vector3.forward;
            length = 0.0f;
            weight = 0.0f;
            accumulateWeight = 0.0f;
        }

        public void SubtractLength(float len)
        {
            if (len <= 0.0f)
            {
                return;
            }
            if (length <= 0.0f)
            {
                return;
            }
            if (len <= length)
            {
                startPos += direction * len;
                weight -= weight * len / length;
                length -= len;
            }
            else
            {
                startPos += direction * length;
                weight = 0.0f;
                length = 0.0f;
            }
        }
    }
    const float CHECK_SECONDS = 0.3f;
    const float PATH_STEP_DISTANCE = 3.0f;
    const float RAY_STEP_DISTANCE = 0.2f;

    float mSmoothDistance = 0.0f;
    List<Segment> mListSegment = null;
    float mLastCheckTime = 0.0f;
    List<Vector3> mShowPath = null;
    List<Vector3> mListPath = null;

    int mID = 0;
    static int sID = 1;

    public RuntimePathSmoother()
    {
        mID = sID;
        ++sID;
    }

    public void Init(Vector3 curPos, Vector3[] pathPos, float smoothDistance = 10.0f)
    {
        if (pathPos == null || pathPos.Length <= 0)
        {
            Clear();
            return;
        }
        mSmoothDistance = smoothDistance;
        if (mSmoothDistance < 0.0f)
        {
            mSmoothDistance = 0.0f;
        }
        if (mListSegment == null)
        {
            mListSegment = new List<Segment>(pathPos.Length);
        }
        else
        {
            mListSegment.Clear();
        }

        Vector3 startPos = curPos;
        startPos.y = 0.0f;
        for (int i = 0; i < pathPos.Length; ++i)
        {
            Vector3 endPos = pathPos[i];
            endPos.y = 0.0f;
            Vector3 offset = endPos - startPos;
            float distance = offset.magnitude;
            if (distance > 0.0f)
            {
                Segment segment = new Segment();
                segment.startPos = startPos;
                segment.direction = offset / distance;
                segment.length = distance;
                segment.weight = SimpleWorld.Instance.GetGCost(segment.startPos, endPos, false);
                mListSegment.Add(segment);
                startPos = endPos;
            }
        }

        //初始化时平滑一次路径
        Update();
    }

    public void Init(Vector3 curPos, Vector3 pathPos, float smoothDistance = 10.0f)
    {
        Vector3[] path = new Vector3[1];
        path[0] = pathPos;
        Init(curPos, path, smoothDistance);
    }

    public void Append(Vector3[] pathPos)
    {
        if (pathPos == null || pathPos.Length <= 0)
        {
            return;
        }
        if (mListSegment == null)
        {
            mListSegment = new List<Segment>(pathPos.Length);
        }

        Vector3 startPos;
        int iStart = 0;
        if (mListSegment.Count > 0)
        {
            startPos = GetEndPosition();
        }
        else
        {
            startPos = pathPos[0];
            iStart = 1;
        }
        startPos.y = 0.0f;
        for (int i = iStart; i < pathPos.Length; ++i)
        {
            Vector3 endPos = pathPos[i];
            endPos.y = 0.0f;
            Vector3 offset = endPos - startPos;
            float distance = offset.magnitude;
            if (distance > 0.0f)
            {
                Segment segment = new Segment();
                segment.startPos = startPos;
                segment.direction = offset / distance;
                segment.length = distance;
                segment.weight = SimpleWorld.Instance.GetGCost(segment.startPos, endPos, false);
                mListSegment.Add(segment);
                startPos = endPos;
            }
        }

        //初始化时平滑一次路径
        Update();
    }

    public void Append(Vector3 pathPos)
    {
        Vector3[] path = new Vector3[1];
        path[0] = pathPos;
        Append(path);
    }

    public void Clear()
    {
        if (mListSegment != null)
        {
            mListSegment.Clear();
        }
        mSmoothDistance = 0.0f;
        mLastCheckTime = 0.0f;
    }

    public List<Vector3> GetShowPath()
    {
        if (mShowPath == null)
        {
            mShowPath = new List<Vector3>();
        }
        mShowPath.Clear();
        if (mListSegment == null || mListSegment.Count <= 0)
        {
            return mShowPath;
        }
        for (int i = 0; i < mListSegment.Count; ++i)
        {
            Segment segment = mListSegment[i];
            if (segment != null)
            {
                mShowPath.Add(segment.startPos);
                mShowPath.Add(segment.startPos + segment.direction * segment.length);
            }
        }
        return mShowPath;
    }

    public bool Move(out Vector3 position, out Vector3 direction, float distance)
    {
        position = Vector3.zero;
        direction = Vector3.forward;
        if (IsFinished() || distance <= 0.0f)
        {
            return false;
        }
        float leftDistance = distance;
        int i = 0;
        for (i = 0; i < mListSegment.Count; ++i)
        {
            Segment segment = mListSegment[i];
            if (segment.length <= 0.0f)
            {
                continue;
            }
            if (leftDistance <= segment.length)
            {
                break;
            }
            leftDistance -= segment.length;
        }
        if (i >= mListSegment.Count)
        {
            Segment lastSegment = mListSegment[mListSegment.Count - 1];
            position = lastSegment.startPos + lastSegment.direction * lastSegment.length;
            direction = lastSegment.direction;
            Clear();
        }
        else
        {
            if (i > 0)
            {
                mListSegment.RemoveRange(0, i);
            }
            Segment segment = mListSegment[0];
            segment.SubtractLength(leftDistance);
            position = segment.startPos;
            direction = segment.direction;
        }

        return true;
    }

    void FixPath(int segmentIndex, Vector3 rayTarget, float rayWeight)
    {
        if (segmentIndex <= 0)
        {
            Debug.LogError("RuntimePathSmoother error. FixPath:" + segmentIndex);
            return;
        }
        if (mListSegment.Count <= 1)
        {
            Debug.LogError("RuntimePathSmoother error. mListSegment.Count:" + mListSegment.Count);
            return;
        }
        Vector3 rayOffset = rayTarget - mListSegment[0].startPos;
        float rayDistance = rayOffset.magnitude;
        if (rayDistance <= 0.0f)
        {
            return;
        }
        if (segmentIndex > 1)
        {
            mListSegment.RemoveRange(1, segmentIndex - 1);
        }

        Segment segment0 = mListSegment[0];
        segment0.length = rayDistance;
        segment0.direction = rayOffset / rayDistance;
        segment0.weight = rayWeight;

        mListSegment[1].SubtractLength((rayTarget - mListSegment[1].startPos).magnitude);
    }

    public bool IsFinished()
    {
        return (mListSegment == null || mListSegment.Count <= 0);
    }

    public void Update()
    {
        if (IsFinished() || mListSegment.Count < 2 || mSmoothDistance <= 0.0f)
        {
            return;
        }
        float curTime = Time.time;
        if (curTime < (mLastCheckTime + CHECK_SECONDS))
        {
            return;
        }
        mLastCheckTime = curTime;

        float pathWeight = 0.0f;
        float segmentOffsetDistance = mSmoothDistance;
        int i;
        for (i = 0; i < mListSegment.Count; ++i)
        {
            Segment segment = mListSegment[i];
            segment.accumulateWeight = pathWeight;
            if (segment.length <= 0.0f)
            {
                continue;
            }
            if (segmentOffsetDistance > segment.length)
            {
                segmentOffsetDistance -= segment.length;
                pathWeight += segment.weight;
                continue;
            }
            break;
        }
        if (i >= mListSegment.Count)
        {
            i = mListSegment.Count - 1;
            segmentOffsetDistance = mListSegment[i].length;
        }

        while (i > 0)
        {
            Segment segment = mListSegment[i];
            if (segment.length <= 0.0f)
            {
                --i;
                continue;
            }
            if (segmentOffsetDistance < 0.0f)
            {
                segmentOffsetDistance += segment.length;
                if (segmentOffsetDistance < 0.0f)
                {
                    --i;
                    continue;
                }
            }
            Vector3 rayEndPos = segment.startPos + segment.direction * segmentOffsetDistance;
            if (!SimpleWorld.Instance.IsBlocked(rayEndPos))
            {
                float rayWeight = SimpleWorld.Instance.GetGCost(mListSegment[0].startPos, rayEndPos);
                float curWeight = segment.accumulateWeight + segment.weight * segmentOffsetDistance / segment.length;
                if (rayWeight < curWeight)
                {
                    //找到近路了
                    //Debug.LogError("pos0:" +mListSegment[0].startPos + " pos"+i+":"+segment.startPos + " rayEndPos:" + rayEndPos+" rayWeight:" + rayWeight + " < curWeight:"+ curWeight);
                    FixPath(i, rayEndPos, rayWeight);
                    break;
                }
            }
            segmentOffsetDistance -= PATH_STEP_DISTANCE;
            if (segmentOffsetDistance < 0.0f)
            {
                --i;
            }
        }
    }


    public Vector3 GetEndPosition()
    {
        if (mListSegment != null && mListSegment.Count > 0)
        {
            Segment segment = mListSegment[mListSegment.Count - 1];
            if (segment != null)
            {
                return (segment.startPos + segment.direction * segment.length);
            }
        }
        return Vector3.zero;
    }

    public List<Vector3> GetPath(float stepDistance = 10.0f, bool reverse = true)
    {
        if (mListPath == null)
        {
            mListPath = new List<Vector3>();
        }
        else
        {
            mListPath.Clear();
        }
        if (mListSegment == null || mListSegment.Count <= 0)
        {
            return mListPath;
        }

        if (reverse)
        {
            float expectDistance = stepDistance;
            for (int i = mListSegment.Count - 1; i >= 0; --i)
            {
                Segment segment = mListSegment[i];
                if (segment.length < expectDistance)
                {
                    expectDistance -= segment.length;
                    continue;
                }
                float leftDistance = segment.length;
                while (leftDistance >= expectDistance)
                {
                    leftDistance -= expectDistance;
                    expectDistance = stepDistance;
                    mListPath.Add(segment.startPos + segment.direction * leftDistance);
                }
                expectDistance -= leftDistance;
            }
            //if (expectDistance > 0.0f)
            //{
            //    Segment segment = mListSegment[0];
            //    mListPath.Add(segment.startPos);
            //}
        }
        else
        {
            float expectDistance = stepDistance;
            for (int i = 0; i < mListSegment.Count; ++i)
            {
                Segment segment = mListSegment[i];
                if (segment.length < expectDistance)
                {
                    expectDistance -= segment.length;
                    continue;
                }
                float leftDistance = segment.length;
                while (leftDistance >= expectDistance)
                {
                    leftDistance -= expectDistance;
                    expectDistance = stepDistance;
                    mListPath.Add(segment.startPos + segment.direction * (segment.length - leftDistance));
                }
                expectDistance -= leftDistance;
            }
            //if (expectDistance > 0.0f)
            //{
            //    Segment segment = mListSegment[mListSegment.Count - 1];
            //    mListPath.Add(segment.startPos + segment.direction * segment.length);
            //}
        }
        return mListPath;
    }
}
