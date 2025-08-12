using UnityEngine;
using SimpleAI.Planning;
using System;
using System.Collections.Generic;

public class PathManager :  I_OnUpdate
{
	public delegate void FindTheWay(Vector3[] pathPos);
	public delegate void FindFailed();

	public event FindTheWay OnFindWayOnce;

	public FindTheWay OnFindWay = null;
    public FindFailed OnFindFailed = null;

	public int m_maxNumberOfCyclesPerPlanner = 1000;

	public static bool s_Use_Smooth = true;
	public static bool s_Use_PrecisionSeeking = false;
 
    #region Override

    public void OnUpdate()
    {
        if (!mIsFindingWay)
        {
            return;
        }

        /*--------------------------------------------------------*/
        // 保持寻路算法自始至终的SimpleWorld.Flying是一样，路径不会歪歪扭扭;
        /*--------------------------------------------------------*/
        if (SimpleWorld.m_bflag != m_LayerFindWay)
        {
            mIsFindingWay = false;
			MoveToPosition(mBeginPos, mEndPos, s_Use_PrecisionSeeking);
            return;
        }

        mPathPanner.Update(m_maxNumberOfCyclesPerPlanner);

        if (mPathPanner.HasPlanFailed())
        {
            mIsFindingWay = false;
			//do something
			if (OnFindFailed != null)
			{
				OnFindFailed();
			}
			//if (OnFindWay != null)
			//{
			//    Vector3[] points = new Vector3[1];
			//    points[0] = mEndPos;
			//    OnFindWay(points);
			//}
		}
        else if (mPathPanner.HasPlanSucceeded())
        {
			mIsFindingWay = false;
            if (OnFindWayOnce != null)
            {
                OnFindWayOnce(GetSmoothPath());
                OnFindWayOnce = null;
            }
            if (OnFindWay != null)
            {
                OnFindWay(GetSmoothPath());
            }
        }
    }

    #endregion

    protected string[] GetBlockPaths(string sceneName)
    {
        string[] paths = new string[1];
        paths[0] = string.Format("prefab/block/{0}", sceneName);
        return paths;
    }



    //A星算法
    AStarPlannerEx mPathPanner = new AStarPlannerEx();
	//是否已经在寻路了
	bool mIsFindingWay = false;
    
	SimpleWorld.E_LayerType m_LayerFindWay = SimpleWorld.E_LayerType.e_ground;
	public SimpleWorld.E_LayerType LayerFindWay
	{
		get { return m_LayerFindWay; }
		set { m_LayerFindWay = value; }
	}
	//开始/结束点
	Vector3 mBeginPos;
	Vector3 mEndPos;

	public void MoveToPosition(Vector3 beginPos, Vector3 endPos, bool PrecisionSeeking = false)
	{

        if (mIsFindingWay)
		{
			return;
		}
		s_Use_PrecisionSeeking = PrecisionSeeking;
		m_LayerFindWay = SimpleWorld.m_bflag;
        mBeginPos = beginPos;
        mEndPos = endPos;
		mPathPanner.StartANewPlan(beginPos, endPos);
		mIsFindingWay = true;
	}

    public bool HasPlanFailed()
    {
        return mPathPanner!=null ? mPathPanner.HasPlanFailed() : false;
    }

	public Vector3[] GetSmoothPath()
	{
		Vector3[] roughPath = mPathPanner.GetRoughPath();
		//for (int i = 0; i < roughPath.Length; i++)
		//{
		//	CreatePath("Sphere1", i, roughPath[i], rootTran1);
		//}

		if (s_Use_Smooth)
		{
            Vector3[] smothPath = SimpleWorld.Instance.GetSmoothPathEx(roughPath);

			//for ( int i=0; i<smothPath.Length; i++ )
			//{
			//	CreatePath("Sphere2", i, smothPath[i], rootTran2);
			//}

			return smothPath;
		}
		else
		{
			return roughPath;
		}
	}

	protected Transform m_RootTran;
	protected Transform rootTran
	{
		get
		{
			if (m_RootTran == null)
			{
				GameObject gObj = new GameObject("PathRoot");
				GameObject.DontDestroyOnLoad(gObj);

				m_RootTran = gObj.transform;
			}

			return m_RootTran;
		}

	}

	protected Transform m_RootTran1;
	protected Transform m_RootTran2;



	protected Transform rootTran1
	{
		get
		{
			if (m_RootTran1 == null)
			{
				GameObject gObj = new GameObject("PathRoot1");
				GameObject.DontDestroyOnLoad(gObj);

				m_RootTran1 = gObj.transform;
				m_RootTran1.parent = rootTran;
            }

			return m_RootTran1;
		}

	}


	protected Transform rootTran2
	{
		get
		{
			if (m_RootTran2 == null)
			{
				GameObject gObj = new GameObject("PathRoot2");
				GameObject.DontDestroyOnLoad(gObj);

				m_RootTran2 = gObj.transform;
				m_RootTran2.parent = rootTran;
            }

			return m_RootTran2;
		}

	}

	protected void CreatePath( string sphereName, int index, Vector3 pos, Transform root )
	{
		GameObject gObj = Resources.Load<GameObject>(sphereName);
		if ( gObj == null )
		{
			return;
		}

		GameObject pointObj = GameObject.Instantiate(gObj);
		if ( pointObj == null )
		{
			return;
		}

		pointObj.transform.parent = root;
		pos.y = 100;
        pointObj.transform.position = pos;

		pointObj.name = string.Format("{0}_{1}", gObj.name, index);
	}

}