using System.Collections.Generic;
using UnityEngine;
using System;

public class AIController : Singleton<AIController>, I_OnInit, I_OnDestroy
{
    private Dictionary<long, AStarBaseEvent> actions = new Dictionary<long, AStarBaseEvent>();

    #region Override
    public  void OnInit()
    {
        actions = new Dictionary<long, AStarBaseEvent>();
    }

    public void OnUpdate(float deltaTime)
    {
        foreach (var action in actions)
        {
            if (action.Value != null)
            {
                action.Value.Update(deltaTime);
            }
        }

    }
    public void OnDestroy()
    {
        StopAllAIAction();
    }
    #endregion

    #region Action
    public bool DoMove<T>(CharacterEntity entity, Vector3 targetPos, float offset, params System.Object[] args) where T : AStarBaseEvent, new()
    {
        if (entity == null)
        {
            return false;
        }
        //开始自动寻路
        T action = null;
        bool isContain = false;
        if (actions.ContainsKey(entity.entityId))
        {
            action = actions[entity.entityId] as T;
            isContain = true;
        }
        if (action == null)
        {
            action = new T();
            if (isContain)
            {
                actions[entity.entityId] = action;
            }
            else
            {
                actions.Add(entity.entityId, action);
            }
        }
        action.Create(entity, targetPos, offset, args);
        action.Start();
        return true;
    }
    #endregion

    #region Interface
    public void PauseAIAction()
    {
        foreach (var action in actions)
        {
            if (action.Value != null)
            {
                action.Value.Pause();
            }
        }
    }

    public void ResumeAIAction()
    {
        foreach (var action in actions)
        {
            if (action.Value != null)
            {
                action.Value.Resume();
            }
        }
    }

    public void StopAllAIAction()
    {
        foreach (var action in actions)
        {
            if (action.Value != null)
            {
                action.Value.Stop();
            }
        }
        actions.Clear();
    }

    public void StopAIAction(long entityId)
    {
        AStarBaseEvent action = null;
        if (actions.TryGetValue(entityId, out action))
        {
            action.Stop();
            action = null;
            actions.Remove(entityId);
        }
    }

    public void Reset()
    {
        //StopAIAction(EntityManager.GetInstance().userEntity.entityId);
    }
    #endregion
}
