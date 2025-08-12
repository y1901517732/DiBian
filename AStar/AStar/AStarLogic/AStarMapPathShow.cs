/**************************************************************************************************
	Copyright (C) 2016 - All Rights Reserved.
---------------------------------------------------------------------------------------------------
	版  本：1.0;
	文	件：AStarMapPathShow.cs;
	注	释：显示A*地图数据并提供数据ＩＯ接口;
**************************************************************************************************/

using SilkRoads.Blade.Bit;
using SimpleAI.Planning;
using System;
using UnityEngine;
using System.IO;
using SilkRoads.Blade.FileAPI;

public class AStarMapPathShow : MonoBehaviour
{

	public string m_MapName;
	public float m_ShowAlpha;
	public float m_Hight;
	public bool m_open = true;
	public bool m_block = true;
	public bool m_airwall = true;
	public bool m_IsAutoSave = true;
	public SimpleWorld.E_LayerType m_BlockLayer = SimpleWorld.E_LayerType.e_ground;
   
    private Material m_Material = null;
    private GameObject m_Cube = null;
    private int m_ColSize;
    private int m_RowSize;
    private int m_PreColSize;
    private int m_PreRowSize;
    
    
    private float m_PreHight;
    private float m_PreShowAlpha;
    private Color m_ShowWhiteColor = Color.white;
    private Color m_ShowRedColor = Color.red;
    private Color m_ShowYellowColor = Color.yellow;
	private bool m_IsHaveDate = false;
	public bool IsHaveDate
	{
		get{ return m_IsHaveDate;}
		set{ m_IsHaveDate = value;}
	}
	static bool mShow = true;
	public static bool IsShow()
	{
		return mShow;
	}

    private const int BRUSH_MAX_RADIUS = 21;
    private int mBrushRadius = 1;
    private Vector3 mMouseHoverPos = Vector3.zero;
    public int brushRadius {get { return mBrushRadius; } }
    //static AStarMapPathShow m_instance = null;
    void Start()
	{
		InvokeRepeating ("AutoSave", 1, 10);
	}
	void OnDestroy()
	{
		Clear ();
	}
	void AutoSave()
	{
		if (m_IsAutoSave) 
		{
			//WriteMapData ();
		}
	}
    public void UpdateBrushRaduis(int num)
    {
        mBrushRadius += num;
        if (mBrushRadius > BRUSH_MAX_RADIUS)
        {
            mBrushRadius = BRUSH_MAX_RADIUS;
        }
        if (mBrushRadius < 1)
        {
            mBrushRadius = 1;
        }
    }
	public static AStarMapPathShow GetInstance
	{
		get
		{ 
			if (Camera.main == null || Camera.main.gameObject == null)
			{
				return null;
			}
			AStarMapPathShow m_instance = Camera.main.gameObject.GetComponent<AStarMapPathShow>();
			if(m_instance == null)
			{
				m_instance = Camera.main.gameObject.AddComponent<AStarMapPathShow>();
			}
			return m_instance;
		}
	}
	#region IO Option
	public void ReadMapData()
	{
		if (string.IsNullOrEmpty (m_MapName)) 
		{
			return;
		}
		string path = "Assets/Resources/AStarFile/" + m_MapName + ".bytes";
		byte[] t_byte;
		FileHelper.LoadByteFile(path, out t_byte);
        SimpleWorld.Instance.LoadBlockDate(t_byte);
		SimpleWorld.m_bflag = SimpleWorld.E_LayerType.e_ground;
        InitData(SimpleWorld.Instance.GetNumberOfSide_wide(), SimpleWorld.Instance.GetNumberOfSide_hight());
	}
	public void ReadMapData(string _mapname)
	{
		if (string.IsNullOrEmpty (_mapname)) 
		{
			return;
		}
		string path = "Assets/Resources/AStarFile/" + _mapname + ".bytes";
		byte[] t_byte;
		FileHelper.LoadByteFile(path, out t_byte);
        SimpleWorld.Instance.LoadBlockDate(t_byte);
		SimpleWorld.m_bflag = SimpleWorld.E_LayerType.e_ground;
        InitData(SimpleWorld.Instance.GetNumberOfSide_wide(), SimpleWorld.Instance.GetNumberOfSide_hight());
	}

	public void WriteMapData()
	{
		if (!m_IsHaveDate) 
		{
			//GameLog.Error ("没有数据!!!");
			return;
		}
        if (string.IsNullOrEmpty(m_MapName) || SimpleWorld.Instance.GetSolidList() == null)
		{
			return;
		}

		string path = "Assets/Resources/AStarFile/" + m_MapName + ".bytes";
		FileStream fs = File.Create(path);
		BinaryWriter writer = new BinaryWriter(fs);

        int colSize = SimpleWorld.Instance.GetNumberOfSide_wide();
        int rowSize = SimpleWorld.Instance.GetNumberOfSide_hight();

		byte[] net_x = System.BitConverter.GetBytes((UInt16)colSize);
		byte[] net_z = System.BitConverter.GetBytes((UInt16)rowSize);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(net_x);
			Array.Reverse(net_z);
		}

		writer.Write(net_x);
		writer.Write(net_z);

        byte[,] solidList = SimpleWorld.Instance.GetSolidList();

		for (UInt16 i = 0; i < rowSize; ++i)
		{
			for (UInt16 j = 0; j < colSize; ++j)
			{
				writer.Write(solidList[j, i]);
			}
		}
		writer.Flush();
		writer.Close();
		fs.Close();
		GameLog.Debug("save block data end");

	}

	public void WriteMapData(string _mapname)
	{
		if (!m_IsHaveDate) 
		{
			GameLog.Error ("没有数据!!!");
			return;
		}
        if (string.IsNullOrEmpty(_mapname) || SimpleWorld.Instance.GetSolidList() == null)
		{
			return;
		}

		string path = "Assets/Resources/AStarFile/" + _mapname + ".bytes";
		FileStream fs = File.Create(path);
		BinaryWriter writer = new BinaryWriter(fs);

        int colSize = SimpleWorld.Instance.GetNumberOfSide_wide();
        int rowSize = SimpleWorld.Instance.GetNumberOfSide_hight();

		byte[] net_x = System.BitConverter.GetBytes((UInt16)colSize);
		byte[] net_z = System.BitConverter.GetBytes((UInt16)rowSize);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(net_x);
			Array.Reverse(net_z);
		}

		writer.Write(net_x);
		writer.Write(net_z);

        byte[,] solidList = SimpleWorld.Instance.GetSolidList();

		for (UInt16 i = 0; i < colSize; ++i)
		{
			for (UInt16 j = 0; j < rowSize; ++j)
			{
				writer.Write(solidList[j, i]);
			}
		}
		writer.Flush();
		writer.Close();
		fs.Close();
		GameLog.Debug("save block data end");

	}
	#endregion

    public void InitData(int colSize, int rowSize)
    {
        m_ColSize = colSize;
        m_RowSize = rowSize;
        m_PreColSize = m_ColSize;
        m_PreRowSize = m_RowSize;
        m_IsHaveDate = true;
        GameObject t_obj = GameObject.Find ("mycustomcube");
		if( t_obj != null)
		{
			DestroyImmediate (t_obj);
		}
        m_Cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material mat = new Material(Shader.Find("Unlit/Transparent Colored"));
        m_Cube.GetComponent<MeshRenderer>().material = mat;
        m_Cube.name = "mycustomcube";
        m_Cube.transform.localPosition = new Vector3(colSize / 2, m_Hight - 0.6f, rowSize / 2);
        m_Cube.transform.localScale = new Vector3(colSize, 1, rowSize);
        m_PreHight = m_Hight;
        m_PreShowAlpha = m_ShowAlpha;
        UpdateColor();

        if (m_Material == null)
        {
            m_Material = new Material(Shader.Find("Particles/Alpha Blended"));
        }
    }

    public void Clear()
    {
        m_Material = null;
        GameObject.Destroy(m_Cube);
    }

    void Update()
    {
        mMouseHoverPos = AStarMapPathBrush.GetHitTerrainPoint(Input.mousePosition);

        if (!m_IsHaveDate) 
		{
			//GameLog.Error ("没有数据!!!");
			return;
		}
        if (m_PreHight != m_Hight)
        {
            m_Cube.transform.localPosition = new Vector3(m_ColSize / 2, m_Hight - 0.6f, m_RowSize / 2);
            m_PreHight = m_Hight;
        }

        if (m_PreShowAlpha != m_ShowAlpha)
        {
            UpdateColor();
            m_PreShowAlpha = m_ShowAlpha;
        }

        if(m_PreColSize != m_ColSize || m_PreRowSize != m_RowSize)
        {
            m_Cube.transform.localPosition = new Vector3(m_ColSize / 2, m_Hight - 0.6f, m_RowSize / 2);
            m_PreColSize = m_ColSize;
            m_PreRowSize = m_RowSize;
        }
    }

    public void Show()
    {
        if (!mShow)
        {
            return;
        }
        if (m_Material == null)
        {
            return;
        }
        if (SimpleWorld.Instance.GetNumberOfSide_hight() == 0) 
		{
			return;
		}

        GL.PushMatrix();
        m_Material.SetPass(0);

        m_ColSize = SimpleWorld.Instance.GetNumberOfSide_wide();
        m_RowSize = SimpleWorld.Instance.GetNumberOfSide_hight();

        Vector3 pos = Vector3.zero;
        for (int colIndex = 0; colIndex < m_ColSize; colIndex++)
        {
            for (int rowIndex = 0; rowIndex < m_RowSize; rowIndex++)
            {

                pos.x = colIndex + 0.5f;
                pos.y = m_Hight;
                pos.z = rowIndex + 0.5f;
                PathNode.eBlockType temp = GetLayerBlock(colIndex, rowIndex, m_BlockLayer);
                if (temp == PathNode.eBlockType.kBlock || temp == PathNode.eBlockType.kAirWall)
                {
                    DrawQuads(pos, temp);
                }
            }
        }

        GL.PopMatrix();
    }
	public PathNode.eBlockType GetLayerBlock(int colIndex, int rowIndex, SimpleWorld.E_LayerType blockLayer)
	{
        byte obs = SimpleWorld.Instance.GetValue(colIndex, rowIndex);

		if (BitHelper.BitCheck(obs, (int)SimpleWorld.E_LayerType.e_airwall) && m_BlockLayer == SimpleWorld.E_LayerType.e_ground)
		{
			return PathNode.eBlockType.kAirWall;
		}

		bool isblock = BitHelper.BitCheck(obs, (int)blockLayer);

		if (isblock)
		{
			return PathNode.eBlockType.kBlock;
		}

		return PathNode.eBlockType.kOpen;
	}


    public bool CheckInScreen(Vector3 pos)
    {
        if (Camera.main == null)
        {
            return false; 
        }
        Vector3 viewPos = Camera.main.WorldToViewportPoint(pos);
        if (viewPos.x >= 0 && viewPos.x <= 1f && viewPos.y >= 0f && viewPos.y <= 1f)
        {
            return true;
        }

        return false;
    }

    private void DrawQuads(Vector3 pos, PathNode.eBlockType type)
    {
        Vector3 v1 = new Vector3(pos.x - 0.5f, pos.y, pos.z - 0.5f);
        Vector3 v2 = new Vector3(pos.x + 0.5f, pos.y, pos.z - 0.5f);
        Vector3 v3 = new Vector3(pos.x + 0.5f, pos.y, pos.z + 0.5f);
        Vector3 v4 = new Vector3(pos.x - 0.5f, pos.y, pos.z + 0.5f);

        if (!CheckInScreen(v1) && !CheckInScreen(v2) && !CheckInScreen(v3) && !CheckInScreen(v4))
        {
            return;
        }

        Color color = Color.white;
        switch (type)
        {
            case PathNode.eBlockType.kOpen:
				if(!m_open)
				{
					return;
				}
                color = m_ShowWhiteColor;
                break;
            case PathNode.eBlockType.kBlock:
				if(!m_block)
				{
					return;
				}
                color = m_ShowRedColor;
                break;
		case PathNode.eBlockType.kAirWall:
				if (!m_airwall) {
					return;
				}
				
                color = m_ShowYellowColor;
                break;
        }

        GL.Begin(GL.QUADS);
        GL.Color(color);

        GL.Vertex(v1);
        GL.Vertex(v2);
        GL.Vertex(v3);
        GL.Vertex(v4);

        GL.End();

//        GL.Begin(GL.LINES);
//        GL.Color(color);
//
//        GL.Vertex(v1);
//        GL.Vertex(v2);
//
//        GL.Vertex(v2);
//        GL.Vertex(v3);
//
//        GL.Vertex(v3);
//        GL.Vertex(v4);
//
//        GL.Vertex(v4);
//        GL.Vertex(v1);
//
//        GL.End();

    }
    
    private void UpdateColor()
    {
        m_ShowWhiteColor = new Color(m_ShowWhiteColor.r, m_ShowWhiteColor.g, m_ShowWhiteColor.b, m_ShowAlpha);
        m_ShowRedColor = new Color(m_ShowRedColor.r, m_ShowRedColor.g, m_ShowRedColor.b, m_ShowAlpha);
        m_ShowYellowColor = new Color(m_ShowYellowColor.r, m_ShowYellowColor.g, m_ShowYellowColor.b, m_ShowAlpha);
    }

	public void SetLayerBlock(int colIndex, int rowIndex, SimpleWorld.E_LayerType blockLayer, PathNode.eBlockType blockType)
	{
		int t_x = colIndex;
		int t_y = rowIndex;
        if (t_y >= SimpleWorld.Instance.GetNumberOfSide_wide() || t_x >= SimpleWorld.Instance.GetNumberOfSide_hight())
		{
			return;
		}

		switch (blockLayer)
		{
		case SimpleWorld.E_LayerType.e_ground:
			if (blockType == PathNode.eBlockType.kBlock)
			{
                BitHelper.BitSetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)blockLayer);
			}
			else
			{
                BitHelper.BitResetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)blockLayer);
			}
			if (blockType == PathNode.eBlockType.kAirWall)
			{
                BitHelper.BitSetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)SimpleWorld.E_LayerType.e_airwall);
			}
			else
			{
                BitHelper.BitResetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)SimpleWorld.E_LayerType.e_airwall);
			}

			break;
		case SimpleWorld.E_LayerType.e_middle:
			if (blockType == PathNode.eBlockType.kBlock)
			{
                BitHelper.BitSetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)SimpleWorld.E_LayerType.e_middle);
			}
			else
			{
                BitHelper.BitResetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)SimpleWorld.E_LayerType.e_middle);
			}

			break;
		case SimpleWorld.E_LayerType.e_hight:
			if (blockType == PathNode.eBlockType.kBlock)
			{
                BitHelper.BitSetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)SimpleWorld.E_LayerType.e_hight);
			}
			else
			{
                BitHelper.BitResetN(ref SimpleWorld.Instance.GetSolidList()[t_x, t_y], (int)SimpleWorld.E_LayerType.e_hight);
			}

			break;
		}

	}
	void OnPostRender()
	{
        if (m_Material == null)
        {
            m_Material = new Material(Shader.Find("Particles/Alpha Blended"));
        }
        AStarMapPathShow.GetInstance.Show();
       
        DrawMousePenBrush();
        
    }

    private void DrawMousePenBrush()
    {
        Vector3 pos = mMouseHoverPos;
        if (pos == Vector3.zero)
        {
            return;
        }
        GL.PushMatrix();
        m_Material.SetPass(0);
        //Vector3 v1 = new Vector3(pos.x - 0.5f, pos.y, pos.z - 0.5f);
        //Vector3 v2 = new Vector3(pos.x + 0.5f, pos.y, pos.z - 0.5f);
        //Vector3 v3 = new Vector3(pos.x + 0.5f, pos.y, pos.z + 0.5f);
        //Vector3 v4 = new Vector3(pos.x - 0.5f, pos.y, pos.z + 0.5f);
        float y = pos.y + m_Hight  + 0.1f;
        float raduis = mBrushRadius / 2f;
        Vector3 v1 = new Vector3(pos.x - raduis, y, pos.z - raduis);
        Vector3 v2 = new Vector3(pos.x + raduis, y, pos.z - raduis);
        Vector3 v3 = new Vector3(pos.x + raduis, y, pos.z + raduis);
        Vector3 v4 = new Vector3(pos.x - raduis, y, pos.z + raduis);
        Color color = Color.red;
        GL.Begin(GL.QUADS);
        GL.Color(color);

        GL.Vertex(v1);
        GL.Vertex(v2);
        GL.Vertex(v3);
        GL.Vertex(v4);

        GL.End();
        GL.PopMatrix();
    }
}
