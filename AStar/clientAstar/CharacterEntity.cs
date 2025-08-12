using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SilkRoads.Common;
using com.mile.common.message;

public class CharacterEntity
{
    public long entityId = 1;

    //玩家当前坐标
    public Vector3 position
    {
        get
        {
            if(selfGameObject == null)
                return Vector3.zero;

            return selfGameObject.transform.position;
        }

        private set
        {
            if(selfGameObject == null)
                return;

            selfGameObject.transform.position = value;

        }
    }

    //当前在服务端的坐标;
    public Vector3 serverPosition;

    //当前朝向
    public Vector3 forword;

    //当前移动速度
    public float speed = 5f;

    //旋转速度
    public float rotateAngleSpeed = 15.0f;
    public Quaternion _rotation;   // 实体朝向,弧度;


    public AStarController _astarController = null;
    public bool _startSyncMove = false;
    public float _startSyncMoveTime = 0f;
    public GameObject selfGameObject = null;
    public GameObjLogicControl logicControl = null;
    public bool isAutoStopMove = false;
    public bool isAudoRotate = false;
    public bool isFollow = false;

    public AStarController astarController
    {
        get
        {
            if (_astarController == null)
            {
                _astarController = new AStarController(this);
            }
            return _astarController;
        }
    }

    private float nowSendMsgTime = 0f;
    private float sendMsgTimeLimit = 0.2f;

    public CharacterEntity(GameObjLogicControl logicControl)
    {
        if (logicControl == null)
            return;

        this.logicControl = logicControl;
        selfGameObject = logicControl.mGameObject;

        SetServerPosition(position);
    }

    public void SetServerPosition(Vector3 pos)
    {
        serverPosition = pos;
    }

    public float GetCurSpeed()
    {
        if (logicControl == null)
            return 0;

        if(logicControl.Bid == (int)EnumBaseAttrType.Attr_Pet)
        {
            GameObjLogicControl ownerLogic = FacadeGlobal.ObjLogicControlSingleton.GetLogicControl(logicControl.petUid);
            if(ownerLogic == null)
                return logicControl.GetIntAttribute(EnumSpriteProperties.MoveSpeed);

            return ownerLogic.GetIntAttribute(EnumSpriteProperties.MoveSpeed);
        }
        return logicControl.GetIntAttribute(EnumSpriteProperties.MoveSpeed);
        //return speed;
    }
    public void MoveToPosition(Vector3 pos)
    {
        //if (SimpleWorld.Instance.IsBlocked(pos))
        //{
        //    GameLog.DebugFormat("要移动的位置是阻挡 {0}", pos);
        //    return;
        //}
        SetPosition(pos);
    }
    public void MoveToStop()
    {
        //SetPosition(serverPosition);
        //SyncPosition();

        if (isAutoStopMove)
        {
            logicControl.Script_StatusManager.SetStatus(Status.StatusValue.Idle);
            logicControl.Script_StatusManager.StopMove(StatusManager.ControlType.All);

            if (logicControl == FacadeGlobal.ObjLogicControlSingleton.Script_ObjLogicControl || FacadeGlobal.ObjLogicControlSingleton.IsMainPlayerPet(logicControl))
            {
                CM_MoveStop command = new CM_MoveStop();
                command.param.endPos = position;
                command.param.endDir = logicControl.mTransform.forward;
                command.param.moveType = 0;

                logicControl.contorlCommand.OnPushCommand(command);
            }
        }
    }
    protected void SetPosition(Vector3 pos)
    {
        if(isAudoRotate)
         Util.LookAtTargetSlerp(selfGameObject.transform, pos, rotateAngleSpeed);

        position = Util.GetGroundPoint(pos, logicControl);

        if (Time.realtimeSinceStartup - nowSendMsgTime < sendMsgTimeLimit)
            return;

        nowSendMsgTime = Time.realtimeSinceStartup;

        if(logicControl == FacadeGlobal.ObjLogicControlSingleton.Script_ObjLogicControl)
            FacadeGlobal.NetWorkManager.Send(MessageID.CGSynPlayerPos, position, selfGameObject.transform.forward);
    }

    protected virtual void OnUpdatePosition(float deltaTime)
    {
        if (Mathf.Abs(position.x - serverPosition.x) < 0.01f && Mathf.Abs(position.z - serverPosition.z) < 0.01f)
            return;

        //如果已经到了服务器所在位置
        serverPosition.y = position.y;
        float distance = Vector3.Distance(serverPosition, position);
        float fpsDistance = GetCurSpeed() * deltaTime;
        //GameLog.DebugFormat("3333 distance {0}", distance);


        // 如果一帧可以走完;
        if (distance <= fpsDistance)
        {
            MoveToPosition(serverPosition);
        }
        else
        {
            Vector3 tempPos = Vector3.MoveTowards(position, serverPosition, (GetCurSpeed() * deltaTime));
            MoveToPosition(tempPos);
        }
    }

    public  void OnUpdate(float deltaTime)
    {
        if (_astarController != null)
            _astarController.Update(deltaTime);

        OnUpdatePosition(deltaTime);
    }

    public void Stop()
    {
        if (_astarController == null)
            return;

        _astarController.Stop();
    }

    public bool IsFinished()
    {
        //if (FacadeGlobal.SimpleWorld.IsBlocked(serverPosition))
        //    return true;

        Vector3 curServerPos = serverPosition;
        curServerPos.y = logicControl.mTransform.position.y;

        return Vector3.Distance(logicControl.mTransform.position, curServerPos) <= GetCurSpeed() * Time.deltaTime;
    }

    public void SyncPosition(bool checkDis = false)
    {
        Vector3 curServerPos = serverPosition;
        curServerPos.y = logicControl.mTransform.position.y;
        if (checkDis && Vector3.Distance(position, curServerPos) <= 2)
            return;

        serverPosition = position;
    }
}
