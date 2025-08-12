using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameObjAStarObstacle : MonoBehaviour
{
    private float colMin = 0;
    private float colMax = 0;
    private float rowMin = 0;
    private float rowMax = 0;

    private bool isCollider = false;
    public bool isGongCheng = false;
    private GongChengModule gongChengModule = null;
    private Collider m_Collider;

    void Awake ()
    {
        gongChengModule = ModuleManager.Instance.GetModule<GongChengModule>();
        m_Collider = GetComponent<Collider>();
    }

    void Update()
    {
        if (isGongCheng)
        {
            if (gongChengModule._gongChengState == GongChengState.BreakingDoor && !isCollider)
                ShowCollider();

            if (gongChengModule._gongChengState != GongChengState.BreakingDoor && isCollider)
                HideCollider();
        }
    }

    void OnEnable()
    {
        ShowCollider();
    }

    void OnDisable()
    {
        HideCollider();
    }

    void OnDestroy()
    {
        HideCollider();
    }

    private void ShowCollider()
    {
        FacadeGlobal.SimpleWorld.SetDynSolidity(colMin, colMax, rowMin, rowMax, false);
        colMin = m_Collider.bounds.min.x;
        colMax = m_Collider.bounds.max.x;
        rowMin = m_Collider.bounds.min.z;
        rowMax = m_Collider.bounds.max.z;
        FacadeGlobal.SimpleWorld.SetDynSolidity(colMin, colMax, rowMin, rowMax, true);
        isCollider = true;
    }

    private void HideCollider()
    {
        FacadeGlobal.SimpleWorld.SetDynSolidity(colMin, colMax, rowMin, rowMax, false);
        isCollider = false;
    }
}
