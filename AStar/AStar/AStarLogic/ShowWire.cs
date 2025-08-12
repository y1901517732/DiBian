/**************************************************************************************************
    注	释：显示寻路可达图网格
**************************************************************************************************/

using UnityEngine;
using System.Collections;
using SilkRoads.Blade.Bit;
using SimpleAI.Planning;
using System.Collections.Generic;
using SilkRoads.Common.Utility;

public class ShowWire : MonoBehaviour
{
    public static ShowWire GetInstance()
    {
        if (Camera.main == null || Camera.main.gameObject == null)
        {
            return null;
        }
        ShowWire showWire = Camera.main.gameObject.GetComponent<ShowWire>();
        if(showWire == null)
        {
            showWire = Camera.main.gameObject.AddComponent<ShowWire>();
        }
        return showWire;
    }
    
    static bool mShow = false;
    public static bool IsShow()
    {
        return mShow;
    }

    public float mHeight = 10.1f;
    public SimpleWorld.E_LayerType mBlockLayer = SimpleWorld.E_LayerType.e_ground;
    Dictionary<long, RuntimePathSmoother> mDicRuntimePathSmoother = null;
    Material mMaterial = null;
    
	float m_x = 0f;
	float m_z = 0f;
    CharacterEntity user = null;

    public void Init(CharacterEntity characterEntity)
	{
        if (SimpleWorld.Instance.GetSolidList() == null )
        {
            return;
        }
        if (SimpleWorld.Instance.GetNumberOfSide_wide() <= 0 || 
            SimpleWorld.Instance.GetNumberOfSide_hight() <= 0)
        {
            Debug.LogError("ShowWire wrong parameters "+ 
                            SimpleWorld.Instance.GetNumberOfSide_wide() + " "+ 
                            SimpleWorld.Instance.GetNumberOfSide_hight());
            return;
        }
		m_x = 0.0f;
		m_z = 0.0f;

        if(mMaterial==null)
        {
            mMaterial = new Material(Shader.Find("Particles/Alpha Blended"));
        }
        user = characterEntity;
	}

    void OnPostRender()
    {
        if(mMaterial==null || SimpleWorld.Instance.GetSolidList()==null)
        {
            return;
        }
        GL.PushMatrix();
        mMaterial.SetPass(0);
        //for (int row = 0; row < SimpleWorld.GetInstance().GetNumberOfSide_wide(); ++row)
        for (int row = (int)user.position.x - 50 ; row < (int)user.position.x + 50; ++row)
        {
            //for (int column = 0; column < SimpleWorld.GetInstance().GetNumberOfSide_hight(); ++column)
            for (int column = (int)user.position.z - 50; column < (int)user.position.z + 50; ++column)
            {
                if (row >= 0 && column >= 0 && row < SimpleWorld.Instance.GetNumberOfSide_wide() && column < SimpleWorld.Instance.GetNumberOfSide_hight())
                {
                    PathNode.eBlockType blockType = GetLayerBlock(SimpleWorld.Instance.GetSolidList()[row,column]);
                    if (blockType != PathNode.eBlockType.kBlock)
                    {
                        Vector3 pos = new Vector3((row + 0.5f) * SimpleWorld.c_cellSize + m_x,
                                                mHeight,
                                                (column + 0.5f) * SimpleWorld.c_cellSize + m_z);
                        DrawWireCube(pos, (blockType == PathNode.eBlockType.kOpen ? Color.green : Color.black));
                    }
                }

            }
        }

        //for (int row = 0; row < SimpleWorld.GetInstance().GetNumberOfSide_wide(); ++row)
        //{
        //    for (int column = 0; column < SimpleWorld.GetInstance().GetNumberOfSide_hight(); ++column)
        //    {
        //        PathNode.eBlockType blockType = GetLayerBlock(SimpleWorld.GetInstance().GetSolidList()[row, column]);
        //        if (blockType != PathNode.eBlockType.kBlock)
        //        {
        //            if (SimpleWorld.GetInstance().GetDynSolidList() != null && SimpleWorld.GetInstance().GetDynSolidList()[row, column])
        //            {
        //                Vector3 pos = new Vector3((row + 0.5f) * SimpleWorld.c_cellSize + m_x,
        //                                    mHeight,
        //                                    (column + 0.5f) * SimpleWorld.c_cellSize + m_z);
        //                DrawWireCube(pos, Color.red);
        //            }
        //        }
        //    }
        //}

        if (SimpleWorld.Instance.mDicDynamicBlock != null)
        {
            foreach (KeyValuePair<int, Block2D> temp in SimpleWorld.Instance.mDicDynamicBlock)
            {
                Rectangle rectangle = temp.Value as Rectangle;
                if (rectangle != null && rectangle.listCorners != null)
                {
                    GL.Begin(GL.LINES);
                    GL.Color(Color.yellow);
                    if(rectangle.listCorners.Count > 0)
                    {
                        for (int i = 0; i < rectangle.listCorners.Count; ++i)
                        {
                            Vector2 pre = i > 0 ? rectangle.listCorners[i - 1] : rectangle.listCorners[rectangle.listCorners.Count - 1];
                            Vector2 cur = rectangle.listCorners[i];
                            GL.Vertex(new Vector3(pre.x, mHeight, pre.y));
                            GL.Vertex(new Vector3(cur.x, mHeight, cur.y));
                        }
                    }
                    GL.End();
                }

                Circle circle = temp.Value as Circle;
                if (circle != null && circle.radius>0.0f)
                {
                    GL.Begin(GL.LINES);
                    GL.Color(Color.yellow);
                    for (int i = 0; i < 20; ++i)
                    {
                        float radian = (i-1) / 20.0f * 2*Mathf.PI;
                        Vector2 pre = circle.position;
                        pre.x += circle.radius * Mathf.Sin(radian);
                        pre.y += circle.radius * Mathf.Cos(radian);
                        GL.Vertex(new Vector3(pre.x, mHeight, pre.y));

                        radian = i / 20.0f * 2 * Mathf.PI;
                        Vector2 cur = circle.position;
                        cur.x += circle.radius * Mathf.Sin(radian);
                        cur.y += circle.radius * Mathf.Cos(radian);
                        GL.Vertex(new Vector3(cur.x, mHeight, cur.y));
                    }
                    GL.End();
                }
            }
        }

        //if(mDicRuntimePathSmoother!=null)
        //{
        //    foreach (KeyValuePair<long, RuntimePathSmoother> kv in mDicRuntimePathSmoother)
        //    {
        //        RenderPath(kv.Value, Color.white);
        //    }
        //}
        RenderPathMgr();

        GL.PopMatrix();
    }

    void RenderPathMgr()
    {
        if (user == null || user.astarController.pathManager == null)
        {
            return;
        }
        Vector3[] showPath = user.astarController.pathManager.GetSmoothPath();
        if (showPath != null && showPath.Length > 1)
        {
            int lineNum = showPath.Length - 1;
            for (int i = 0; i < lineNum; ++i)
            {
                GL.Begin(GL.LINES);
                GL.Color(Color.white);
                Vector3 v1 = showPath[i];
                v1.y = mHeight;
                GL.Vertex(v1);
                Vector3 v2 = showPath[i + 1];
                v2.y = mHeight;
                GL.Vertex(v2);
                GL.End();
            }
        }
    }

    void RenderPath(RuntimePathSmoother runtimePathSmoother, Color color)
    {
        if(runtimePathSmoother==null)
        {
            return;
        }
        List<Vector3> showPath = runtimePathSmoother.GetShowPath();
        if (showPath != null && showPath.Count > 1)
        {
            int lineNum = showPath.Count - 1;
            for (int i = 0; i < lineNum; ++i)
            {
                GL.Begin(GL.LINES);
                GL.Color(color);
                Vector3 v1 = showPath[i];
                v1.y = mHeight;
                GL.Vertex(v1);
                Vector3 v2 = showPath[i + 1];
                v2.y = mHeight;
                GL.Vertex(v2);
                GL.End();
            }
        }
    }

    void DrawWireCube(Vector3 pos, Color color, float size=1.0f)
    {
        Vector3 v1 = pos + new Vector3(-size/2.0f, 0, -size / 2.0f);
        Vector3 v2 = pos + new Vector3(size / 2.0f, 0, -size / 2.0f);
        Vector3 v3 = pos + new Vector3(size / 2.0f, 0, size / 2.0f);
        Vector3 v4 = pos + new Vector3(-size / 2.0f, 0, size / 2.0f);

        GL.Begin(GL.LINES);
        GL.Color(color);

        GL.Vertex(v1);
        GL.Vertex(v2);

        GL.Vertex(v2);
        GL.Vertex(v3);

        GL.Vertex(v3);
        GL.Vertex(v4);

        GL.Vertex(v4);
        GL.Vertex(v1);

        GL.End();
    }

    PathNode.eBlockType GetLayerBlock(byte obs)
	{
		if (BitHelper.BitCheck (obs, (int)SimpleWorld.E_LayerType.e_airwall)) 
		{
			return PathNode.eBlockType.kAirWall;
		}
		bool isblock = false;
		switch (mBlockLayer) 
		{
		case SimpleWorld.E_LayerType.e_ground:
			isblock = BitHelper.BitCheck (obs, (int)SimpleWorld.E_LayerType.e_ground);
			break;
		case SimpleWorld.E_LayerType.e_middle:
			isblock = BitHelper.BitCheck (obs, (int)SimpleWorld.E_LayerType.e_middle);
			break;
		case SimpleWorld.E_LayerType.e_hight:
			isblock = BitHelper.BitCheck (obs, (int)SimpleWorld.E_LayerType.e_hight);
			break;
		}
		if (isblock) 
		{
			return PathNode.eBlockType.kBlock;
		}
		return PathNode.eBlockType.kOpen;
	}

    public void Show(bool show, CharacterEntity characterEntity)
    {
        if(mShow == show)
        {
            return;
        }
        Init(characterEntity);
        enabled = show;
        mShow = show;
        mHeight = user.position.y + 0.2f;
    }


    public void SetRuntimePathSmoother(long id, RuntimePathSmoother ps)
    {
        if (mDicRuntimePathSmoother == null)
        {
            mDicRuntimePathSmoother = new Dictionary<long, RuntimePathSmoother>();
        }
        mDicRuntimePathSmoother[id] = ps;
    }

}
