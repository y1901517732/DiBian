/**************************************************************************************************
	Copyright (C) 2016 - All Rights Reserved.
--------------------------------------------------------------------------------------------------------
	文	件：AStarControllerEx.cs;
	注	释：;
**************************************************************************************************/

using UnityEngine;
using System;
using System.Collections.Generic;
using com.mile.common.message;

public enum EPathState
{
    None = 0,
    Start = 1,
    Finding = 2,
    Pause = 3,
    Stop = 5,
    Complete = 6,
}

public class AStarController
{
    public delegate void MoveArrived(bool result);
    public MoveArrived OnMoveArrived = null;
    public delegate void FindWaySuccess();
    public FindWaySuccess OnFindWaySuccess = null;
    public PathManager pathManager = null;
    private RuntimePathSmoother mAutoPathSmoother;
    //private RuntimePathSmoother_Path mAutoPathSmootherPath;

    private Vector3 m_NextPos = Vector3.zero;
    private Vector3 m_NextDir = Vector3.zero;

    public RuntimePathSmoother GetRuntimePathSmoother()
    {
        return mAutoPathSmoother;
    }

    //public RuntimePathSmoother_Path GetRuntimePathSmoother()
    //{
    //    return mAutoPathSmootherPath;
    //}

    /// <summary>
    /// 寻路状态;
    /// </summary>
    private EPathState mState = EPathState.None;
    public EPathState state
    {
        get
        {
            return mState;
        }
    }

    /// <summary>
    /// 寻路目标点;
    /// </summary>
    private Vector3 mPosition = Vector3.zero;
    public Vector3 position
    {
        set
        {
            mPosition = value;
        }
        get { return mPosition; }
    }

    /// <summary>
    /// 寻路终点offet;
    /// </summary>
    private float mOffset = 0f;
    public float offset
    {
        set
        {
            mOffset = value;
        }
    }

    /// <summary>
    /// 寻路对象;
    /// </summary>
    private CharacterEntity mEntity = null;
    public CharacterEntity entity
    {
        set
        {
            mEntity = value;
        }
        get
        {
            return mEntity;
        }
    }

    public List<Vector3> smoothPathPos
    {
        get
        {
            if (mAutoPathSmoother != null)
            {
                return mAutoPathSmoother.GetPath(5f);
            }

            //if (mAutoPathSmootherPath != null)
            //    mAutoPathSmootherPath.GetPath();
            return null;
        }
    }
                
    public AStarController(CharacterEntity entity)
    {
        mEntity = entity;
        mState = EPathState.None;
        mAutoPathSmoother = new RuntimePathSmoother();
        pathManager = new PathManager();
        //mAutoPathSmootherPath = new RuntimePathSmoother_Path();
        //ShowWire.GetInstance().Show(true, mEntity);
        //ShowWire.GetInstance().SetRuntimePathSmoother(mEntity.entityId, mAutoPathSmoother);
    }

    #region LifeCycle
    public void Start()
    {
        if(mEntity == null)
        {
            GameLog.Error("Entity is null!!!");
            return;
        }
        pathManager.OnFindWay = OnFindWay;
        pathManager.OnFindFailed = OnFindFailed;
        mState = EPathState.Start;
        StartInternal(mPosition);
    }  

    public void Update(float deltaTime)
    {
        if (mState == EPathState.Finding)
        {
            OnUpdateFinding(deltaTime);
        }

        pathManager.OnUpdate();
    }

    public void Pause()
	{
		if (mState != EPathState.Finding)
		{
			return;
		}
		mState = EPathState.Pause;
	}

	public void Resume()
	{
		if (mState != EPathState.Pause)
		{
			return;
		}
		mState = EPathState.Finding;
	}

	public void Stop()
	{
        if (mState == EPathState.Stop || mState == EPathState.Complete)
		{
			return;
		}
		mState = EPathState.Stop;
		StopMove();
	}
    #endregion

    #region Internal
    List<Vector3> sendPath = new List<Vector3>();
    private void OnFindWay(Vector3[] pathPos)
	{    
		mAutoPathSmoother.Init(mEntity.position, pathPos);
        //mAutoPathSmootherPath.Init(mEntity.position, pathPos);

        float distance = mEntity.GetCurSpeed() * Time.deltaTime;
        if(mAutoPathSmoother.Move(out m_NextPos, out m_NextDir, distance))
        {
            if (mEntity != null)
                mEntity.SetServerPosition(m_NextPos);
        }

        if (OnFindWaySuccess != null)
        {
            OnFindWaySuccess();
        }

        //发送消息
        if (entity.logicControl == FacadeGlobal.ObjLogicControlSingleton.Script_ObjLogicControl || FacadeGlobal.ObjLogicControlSingleton.IsMainPlayerPet(entity.logicControl))
        {
            sendPath.Clear();
            for (int i = 0; i < pathPos.Length; i++)
            {
                pathPos[i].y = entity.logicControl.mTransform.position.y;
                sendPath.Add(pathPos[i]);

                //GameLog.Error("findWay " + i + "\t" + pathPos[i]);
            }

            //CM_Moveing command = new CM_Moveing();
            //command.param.startPos = entity.logicControl.mTransform.position;
            ////command.param.endPos = endPos;
            ////command.param.startDir = startDir;
            ////command.param.endDir = endDir;
            //command.param.moveType = StatusManager.ControlType.NavMesh;
            //command.param.isTickCall = false;
            //command.param.speed = FacadeGlobal.ObjLogicControlSingleton.Script_ObjLogicControl.GetIntAttribute(EnumSpriteProperties.MoveSpeed);
            //command.param.isOperation = true;
            //command.param.audoMoveStop = true;
            //FacadeGlobal.ObjLogicControlSingleton.Script_ObjLogicControl.contorlCommand.OnPushCommand(command);


           // CGSendMove msg = (CGSendMove)PacketDistributed.CreatePacket(MessageID.CGSendMove);
           // msg.SetObjectId(entity.logicControl.uid);
           // msg.SetStartPos(GameUtil.ToServerVector3(entity.logicControl.mTransform.position));

           // for (int i = 0; i < sendPath.Count; i++)
           //     msg.AddTargetPos(GameUtil.ToServerVector3(sendPath[i]));

           // msg.SetClientTime(FacadeGlobal.HearteatManager.CurServerTime);
           // msg.SetType((int)StatusManager.ControlType.NavMesh);
           // msg.SetSpeed(entity.logicControl.GetIntAttribute(EnumSpriteProperties.MoveSpeed));
           //msg.SetFlow(entity.isFollow ? 1 : 0);

            FacadeGlobal.NetWorkManager.Send(MessageID.CGSendMove, entity.logicControl.uid, entity.logicControl.mTransform.position, sendPath, (int)MoveingType.move, entity.logicControl.GetIntAttribute(EnumSpriteProperties.MoveSpeed), entity.isFollow, entity.isAudoRotate);




            /*寻路修改*/
            if (entity.logicControl == FacadeGlobal.ObjLogicControlSingleton.Script_ObjLogicControl)
                MessageController.Instance.SendNotification(NotificationNames.BIGMAP_POSREFRESH, this, sendPath);

            //FacadeGlobal.NetWorkManager.Send(com.mile.common.message.MessageID.CGSendMove, entity.logicControl.uid, entity.logicControl.mTransform.position, sendPath, (int)MoveingType.move, entity.logicControl.MoveSpeed(), entity.isFollow);
            /**/
        }
    }

	private void OnFindFailed()
	{
		if (OnMoveArrived != null)
		{
            OnMoveArrived(false);
		}

		//提示错误信息;
		
		Stop();
	}

    private void StartInternal(Vector3 position)
    {
        if (mState == EPathState.Finding)
        {
            return;
        }

        if (IsArrivedRange())
        {
            SetArrived();
            return;
        }
        mAutoPathSmoother.Clear();
        //mAutoPathSmootherPath.Clear();

        pathManager.MoveToPosition(mEntity.position, position);
        mState = EPathState.Finding;
    }

    private Vector3 nextPosition = Vector3.zero;

    private void OnUpdateFinding(float deltaTime)
	{
		if (mState != EPathState.Finding)
		{
			return;
		}

		if (IsArrivedRange())
		{
			SetArrived();
			return;
		}

        if (mAutoPathSmoother == null)
        {
            return;
        }
        mAutoPathSmoother.Update();
        if (mAutoPathSmoother.IsFinished())
        {
            //SetArrived();
            return;
        }
        float distance = mEntity.GetCurSpeed() * deltaTime;
        if (mEntity.IsFinished() && mAutoPathSmoother.Move(out m_NextPos, out m_NextDir, distance))
        {
            if (mEntity != null)
                mEntity.SetServerPosition(m_NextPos);
        }


        //if (mAutoPathSmootherPath == null)
        //{
        //    return;
        //}
        //mAutoPathSmootherPath.Update();
        //if (mAutoPathSmootherPath.IsFinished())
        //{
        //    //SetArrived();
        //    return;
        //}
        //float distance = mEntity.GetCurSpeed() * deltaTime;
        //if (mAutoPathSmootherPath.Move(out m_NextPos, mEntity.position, distance))
        //{
        //    if (mEntity != null)
        //        mEntity.SetServerPosition(m_NextPos);
        //}
    }

	private bool IsArrivedRange()
	{
		float height = mEntity.position.y;
		float dist = Vector3.Distance(mEntity.position, new Vector3(mPosition.x, height, mPosition.z));
		float range = mOffset;
		if (dist <= range)
		{
			return true;
		}
		return false;
	}

	// 设置达到状态;
	private void SetArrived()
	{
		mPosition = Vector3.zero;
        Stop();

		mState = EPathState.Complete;
		if (OnMoveArrived != null)
		{
			OnMoveArrived(true);
		}
	}

	private void StopMove()
	{
		if (mEntity != null)
		{
            mEntity.MoveToStop();
        }
	}
    #endregion
}