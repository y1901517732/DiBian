using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public  class AStarBaseEvent
{
    public long entityId { get; set; }
    protected AStarController _controller;
    protected CharacterEntity _entity;
    protected System.Object[] _param = null;
    public AStarBaseEvent()
    {

    }

    public void Create(CharacterEntity entity, Vector3 targetPos, float targetOffset, params System.Object[] args)
    {
        if (entity == null)
        {
            
            return;
        }
        _controller = entity.astarController;
        if (_controller == null)
        {
           
            return;
        }
        _controller.OnFindWaySuccess = OnFindWaySuccess;
        _controller.position = targetPos;
        _controller.offset = targetOffset;
        //entityId = entity.entityId;
        _entity = entity;
        _param = args;
    }

    private void OnFindWaySuccess()
    {
        if (_entity != null)
        {
            //_entity.EnterState(EntityLogicStateType.Run);
        }
    }
    //private EPathState GetPathState()
    //{
    //    if(_controller != null)
    //    {
    //        return _controller.state;
    //    }
    //    return EPathState.None;
    //}

    //private List<Vector3> GetPath()
    //{
    //    if(_controller != null && _controller.state == EPathState.Finding)
    //    {
    //        return _controller.smoothPathPos;
    //    }
    //    return null;
    //}

    public void Test()
    {

    }

    public virtual void Start()
    {
        if(_controller != null)
        {
            _controller.Start();
        }
    }

    public virtual void Pause()
    {
        if (_controller != null)
        {
            _controller.Pause();
        }
    }

    public virtual void Update(float deltaTime)
    {
        if (_controller != null)
        {
            _controller.Update(deltaTime);
        }
    }

    public virtual void Resume()
    {
        if (_controller != null)
        {
            _controller.Resume();
        }
    }

    public virtual void Stop()
    {
        if (_controller != null)
        {
            _controller.Stop();
        }
    }

   
}
