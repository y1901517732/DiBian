/**************************************************************************************************
	Copyright (C) 2016 - All Rights Reserved.
---------------------------------------------------------------------------------------------------
	版  本：1.0;
	文	件：AStarMapPathBrush.cs;
	注	释：刷A*地图数据用;
**************************************************************************************************/

using SimpleAI.Planning;
using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
//[RequireComponent(typeof(AStarMapPathShow))]
public class AStarMapPathBrush : MonoBehaviour
{
    private bool mIsMouseDown;
    private Vector3 mMouseDownPos;
    private Vector3 mPreMousePos;
    private bool mIsMouseDownHanded;
    private List<Vector3> m_PosList = new List<Vector3>();

    private const float BUTTON_WIDTH = 100f;
    private const float SLIDER_WIDTH = 100f;
    private const float HORIZONTAL_WIDTH = 350f;
    private string[] brushTypeName = {"kOpen",
            "kBlock",
            "kAirWall" };
    private string[] brusLayerName = {"e_ground",
            "e_middle",
            "e_hight" };
    private bool mGUIOptionShow;
    private string mapName = "mapid_1";
    private static float hight = 62;
    [Range(0, 1)]
    private float showAlpha = 0.5f;
    private PathNode.eBlockType blockType;
    private SimpleWorld.E_LayerType mBlockLayer = SimpleWorld.E_LayerType.e_ground;

    private bool m_isEditor = false;
    private Material mMaterial = null;
#if UNITY_EDITOR
    [MenuItem("SilkRoads/Map Editor/Brush Map Path")]
#endif
    static void Brush_Map()
    {
        GameObject cameraGO = GameObject.FindGameObjectWithTag("MainCamera");
        if (cameraGO == null)
        {
            cameraGO = new GameObject("MainCamera");
            cameraGO.tag = "MainCamera";
            Camera camera = cameraGO.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 200;
            camera.transform.localEulerAngles = new Vector3(90, camera.transform.localEulerAngles.y, camera.transform.localEulerAngles.z);
            camera.transform.localPosition = new Vector3(camera.transform.localPosition.x, camera.transform.localPosition.y + 300, camera.transform.localPosition.z);
            GameLog.Error("没有找到主摄像机");
            //return;
        }

        if (!Application.isPlaying)
        {
            GameLog.Error("请运行游戏在执行这个命令");
            return;
        }

        AStarMapPathBrush brushMapPath = cameraGO.GetComponent<AStarMapPathBrush>();
        if (brushMapPath == null)
        {
            cameraGO.AddComponent<AStarMapPathBrush>();
        }
        else
        {
            GameLog.Debug("已加刷地图脚本");
            return;
        }
    }
#if UNITY_EDITOR
    [MenuItem("SilkRoads/Map Editor/Brush Map Path Remove")]
#endif
    static void Brush_Map_Remove()
    {
        GameObject cameraGO = GameObject.FindGameObjectWithTag("MainCamera");
        if (cameraGO == null)
        {
            GameLog.Error("没有找到主摄像机");
            return;
        }

        if (!Application.isPlaying)
        {
            GameLog.Error("请运行游戏在执行这个命令");
            return;
        }

        AStarMapPathBrush brushMapPath = cameraGO.GetComponent<AStarMapPathBrush>();
        if (brushMapPath != null)
        {
            Destroy(brushMapPath);
        }

    }


    void OnGUI()
    {
        if (mGUIOptionShow = GUILayout.Toggle(mGUIOptionShow, mGUIOptionShow ? "隐藏" : "显示"))
        {
            m_isEditor = true;
            GUIStart();
            GUILayout.FlexibleSpace();
            GUIMapName();
            GUILayout.FlexibleSpace();
            GUIMapHight();
            GUILayout.FlexibleSpace();
            GUIMapAlpha();
            GUILayout.FlexibleSpace();
            GUIMapBrushType();
            GUILayout.FlexibleSpace();

            GUIMapBrushLayer();
            GUILayout.FlexibleSpace();
            GUIMapBrushRadius();
            GUILayout.FlexibleSpace();

            GUISave();
            return;
        }
        m_isEditor = false;
    }

    private void GUIStart()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(BUTTON_WIDTH));
        if (GUILayout.Button("开始"))
        {
            AStarMapPathShow.GetInstance.ReadMapData(mapName);
        }
        GUILayout.EndHorizontal();
    }

    private void GUIMapName()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(HORIZONTAL_WIDTH));
        GUILayout.Label("地图名称：");
        mapName = GUILayout.TextField(mapName);
        AStarMapPathShow.GetInstance.m_MapName = mapName;
        GUILayout.EndHorizontal();
    }

    private void GUIMapHight()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(HORIZONTAL_WIDTH));
        GUILayout.Label("地图高度(" + hight + ")：");
        hight = GUILayout.HorizontalSlider(hight, 0f, 100f, GUILayout.Width(SLIDER_WIDTH));
        AStarMapPathShow.GetInstance.m_Hight = hight;
        GUILayout.EndHorizontal();
    }

    private void GUIMapAlpha()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(HORIZONTAL_WIDTH));
        GUILayout.Label("显示透明(" + showAlpha + ")：");
        showAlpha = GUILayout.HorizontalSlider(showAlpha, 0f, 1f, GUILayout.Width(SLIDER_WIDTH));
        AStarMapPathShow.GetInstance.m_ShowAlpha = showAlpha;
        GUILayout.EndHorizontal();
    }

    private void GUIMapBrushType()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(HORIZONTAL_WIDTH));
        GUILayout.Label("刷子类型(" + blockType + ")：");
        blockType = (PathNode.eBlockType)GUILayout.SelectionGrid((int)blockType, brushTypeName, 3);
        GUILayout.EndHorizontal();
    }



    private void GUIMapBrushLayer()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(HORIZONTAL_WIDTH));
        GUILayout.Label("刷子层(" + mBlockLayer + ")：");
        mBlockLayer = (SimpleWorld.E_LayerType)GUILayout.SelectionGrid((int)mBlockLayer, brusLayerName, 3);
        AStarMapPathShow.GetInstance.m_BlockLayer = mBlockLayer;
        GUILayout.EndHorizontal();
    }
    private void GUIMapBrushRadius()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(HORIZONTAL_WIDTH));
        GUILayout.Label("刷子大小:");
        if (GUILayout.Button("增加"))
        {
            AStarMapPathShow.GetInstance.UpdateBrushRaduis(1);
        }
        if (GUILayout.Button("减小"))
        {
            AStarMapPathShow.GetInstance.UpdateBrushRaduis(-1);
        }
        GUILayout.EndHorizontal();
    }
    private void GUISave()
    {
        GUILayout.BeginHorizontal(GUILayout.Width(BUTTON_WIDTH));
        if (GUILayout.Button("保存"))
        {
            AStarMapPathShow.GetInstance.WriteMapData(mapName);
        }
        GUILayout.EndHorizontal();
    }




    void OnDestroy()
    {

    }

    void Update()
    {
        if (m_isEditor)
        {
            return;
        }
        //检查鼠标状态
        CheckMouseDown();

        if (mIsMouseDown)
        {
            if (mPreMousePos != Input.mousePosition)
            {
                HandMouseDrag();
                mPreMousePos = Input.mousePosition;
            }
            else
            {
                if (!mIsMouseDownHanded)
                {
                    HandMouseDown();
                    mIsMouseDownHanded = true;
                }
            }

        }        
    }




    /// <summary>
    /// 鼠标拖拽的坐标
    /// </summary>
    private void HandMouseDrag()
    {
        Vector3 startPos = GetHitTerrainPoint(mPreMousePos);
        Vector3 endPos = GetHitTerrainPoint(Input.mousePosition);
        Vector3 offsetPos = endPos - startPos;
        Vector3 dir = offsetPos.normalized;

        m_PosList.Clear();

        if (offsetPos.magnitude > 1f)
        {
            int num = (int)offsetPos.magnitude;
            for (int i = 0; i < num; i++)
            {
                Vector3 pos = startPos + dir * (i + 1);
                MouseDragAddPos(pos);
            }

            if (m_PosList[m_PosList.Count - 1] != endPos)
            {
                MouseDragAddPos(endPos);
            }
        }
        else
        {
            MouseDragAddPos(startPos);
            MouseDragAddPos(endPos);
        }

        for (int i = 0; i < m_PosList.Count; i++)
        {
            AStarMapPathShow.GetInstance.SetLayerBlock((int)m_PosList[i].x, (int)m_PosList[i].z, mBlockLayer, blockType);
        }
    }
    //
    private void MouseDragAddPos(Vector3 pos)
    {
        int radius = AStarMapPathShow.GetInstance.brushRadius;
        int half = (radius - 1) / 2;
        Vector3 beginPos = new Vector3(pos.x - half <= 0 ? 0 : pos.x - half, pos.y, pos.z - half <=0 ? 0 : pos.z - half);
        Vector3 tempPos = beginPos;
        for (int i = 0; i < radius; i++)
        {
            tempPos.x = beginPos.x + i;
            if (tempPos.x  >= SimpleWorld.Instance.GetNumberOfSide_wide())
            {
                tempPos.x = SimpleWorld.Instance.GetNumberOfSide_wide() - 1;
            }
            for (int j = 0; j < radius; j++)
            {
                tempPos.z = beginPos.z + j;
                if (tempPos.z >= SimpleWorld.Instance.GetNumberOfSide_hight())
                {
                    tempPos.z = SimpleWorld.Instance.GetNumberOfSide_hight() - 1;
                }
                if (!m_PosList.Contains(tempPos))
                {
                    m_PosList.Add(tempPos);
                }
            }
        }
    }

    /// <summary>
    /// 鼠标按下
    /// </summary>
    private void HandMouseDown()
    {
        Vector3 pos = GetHitTerrainPoint(mMouseDownPos);
        m_PosList.Clear();
        MouseDragAddPos(pos);
        for (int i = 0; i < m_PosList.Count; i++)
        {
            AStarMapPathShow.GetInstance.SetLayerBlock((int)m_PosList[i].x, (int)m_PosList[i].z, mBlockLayer, blockType);
        }
        //AStarMapPathShow.GetInstance.SetLayerBlock((int)pos.z, (int)pos.x, mBlockLayer, blockType);
    }
    /// <summary>
    /// 鼠标状态
    /// </summary>
    /// <returns><c>true</c>, if mouse down was checked, <c>false</c> otherwise.</returns>
    private bool CheckMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mIsMouseDown = true;
            mMouseDownPos = Input.mousePosition;
            mPreMousePos = mMouseDownPos;
            mIsMouseDownHanded = false;
        }
        if (Input.GetMouseButtonUp(0))
        {
            mIsMouseDown = false;
            mMouseDownPos = Vector3.zero;
            mPreMousePos = mMouseDownPos;
        }

        return mIsMouseDown;
    }

    /// <summary>
    /// 返回碰撞的坐标
    /// </summary>
    /// <returns>The hit terrain point.</returns>
    /// <param name="mousePos">Mouse position.</param>
    public static Vector3 GetHitTerrainPoint(Vector3 mousePos)
    {
        if (Camera.main != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit[] hits;
            hits = Physics.RaycastAll(ray, 2000);
            if (hits == null || hits.Length <= 0)
            {
                return Vector3.zero;
            }

            float tempY = float.MinValue;
            int findIndex = -1;
            for (int index = 0; index < hits.Length; index++)
            {
                //if (hits[index].collider.gameObject.layer == LayerMask.NameToLayer("Terrain") || hits[index].collider.gameObject.name.Equals("mycustomcube"))
                {
                    if (hits[index].point.y > tempY)
                    {
                        tempY = hits[index].point.y;
                        findIndex = index;
                    }
                }
            }
            if (findIndex != -1)
            {
                return hits[findIndex].point;
            }
        }
        return Vector3.zero;
    }
}
