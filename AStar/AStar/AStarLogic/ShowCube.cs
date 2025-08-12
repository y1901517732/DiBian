using UnityEngine;
using System.Collections;
using SilkRoads.Blade.Bit;
using SimpleAI.Planning;
//[ExecuteInEditMode]
public class ShowCube : MonoBehaviour {
	public bool m_open = true;
	public bool m_block = false;
	public bool m_airwall = false;
	public float hight = -0.1f;
	private byte[,] m_solidList;
	private int m_colsize = 0;//行
	private int m_rowsize = 0;//列
	private float m_x = 0f;
	private float m_y = 0f;
	public SimpleWorld.E_LayerType show;
	private static SimpleWorld.E_LayerType m_blayer = SimpleWorld.E_LayerType.e_ground;
	public static SimpleWorld.E_LayerType GetBlockLayer
	{
		get{ return m_blayer; }
		set{ m_blayer = value; }
	}

	public void SetDate(byte[,] solidList, int colsize, int rowsize, float x, float y)
	{
		m_solidList = solidList;
		m_colsize = colsize;
		m_rowsize = rowsize;
		m_x = x;
		m_y = y;
		//m_start = true;
	}


	void OnDrawGizmos()
	{
		//show = GetBlockLayer;

        if (show != GetBlockLayer)
            GetBlockLayer = show;

		for (int colIndex = 0; colIndex < m_colsize; colIndex++) 
		{
			for (int rowIndex = 0; rowIndex < m_rowsize; rowIndex++) 
			{
				PathNode.eBlockType temp = GetLayerBlock(m_solidList[colIndex,rowIndex]);

				UpdateCubeColor (new Vector3 (rowIndex+m_x+0.5f, hight, colIndex+m_y+0.5f), temp);
			}
		}
	}

	private void UpdateCubeColor(Vector3 pos, PathNode.eBlockType type)
	{
		switch (type) 
		{
			case PathNode.eBlockType.kOpen:
				if (m_open) 
				{
					Gizmos.color = Color.white;
					Gizmos.DrawCube (pos, new Vector3 (1, 0, 1));
				}
				break;
			case PathNode.eBlockType.kBlock:
				if (m_block) 
				{
					Gizmos.color = Color.red;
					Gizmos.DrawCube (pos, new Vector3 (1, 0, 1));
				}
				break;
			case PathNode.eBlockType.kAirWall:
				if (m_airwall) 
				{
					Gizmos.color = Color.yellow;
					Gizmos.DrawCube (pos, new Vector3 (1, 0, 1));
				}
				break;
		}	
	
	}
	private static PathNode.eBlockType GetLayerBlock(byte obs)
	{
		if (BitHelper.BitCheck (obs, (int)SimpleWorld.E_LayerType.e_airwall)) 
		{
			return PathNode.eBlockType.kAirWall;
		}
		bool isblock = false;
		switch (GetBlockLayer) 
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


	void Update () {
		//GameLog.Error ("Input.GetKeyDown(\"1\")" + Input.GetKey(KeyCode.Alpha1) + "Input.GetMouseButtonDown(0)" + Input.GetMouseButtonDown (0));
		if (Input.GetKey(KeyCode.Alpha1) &&Input.GetMouseButton(0) ) //open
		{
			PayCastTerrain (false, false);
		}
		else if (Input.GetKey(KeyCode.Alpha2) &&Input.GetMouseButton(0) ) //block
		{
			PayCastTerrain (true, false);
		}
		else if (Input.GetKey(KeyCode.Alpha3) &&Input.GetMouseButton(0) ) //airwall
		{
			PayCastTerrain (false, true);
		}

		//PathManager.Instance.OnUpdate ();
	}

	private void PayCastTerrain(bool isblock, bool isairwall)
	{
		Ray rqy = Camera.main.ScreenPointToRay (Input.mousePosition);
		RaycastHit hit;
		if (Physics.Raycast (rqy, out hit)) 
		{
			if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Terrain")) 
			{
				//GameLog.Error ("hit.point:" + hit.point+"  transform.localPosition:"+transform.localPosition);
				//ExportObs.SetCubflag(hit.point,m_blayer,isblock,isairwall);
				SetCubflag (hit.point, m_blayer, isblock, isairwall);
			}
		}
	}

	private void SetCubflag(Vector3 pos, SimpleWorld.E_LayerType blcoklayer, bool isblock, bool isairwall)
	{
		int t_x = (int)pos.z;
		int t_y = (int)pos.x;
		if (t_y >= m_colsize || t_x >= m_rowsize) 
		{
			return;
		}
		switch (blcoklayer)
		{
		case SimpleWorld.E_LayerType.e_ground:
			if (isblock) 
			{
				BitHelper.BitSetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_ground);
			} else {
				BitHelper.BitResetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_ground);
			}
			if (isairwall) 
			{
				BitHelper.BitSetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_airwall);
			} 
			else 
			{
				BitHelper.BitResetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_airwall);
			}

			break;
		case SimpleWorld.E_LayerType.e_middle:
			if (isblock) 
			{
				BitHelper.BitSetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_middle);
			} else {
				BitHelper.BitResetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_middle);
			}

			break;
		case SimpleWorld.E_LayerType.e_hight:
			if (isblock) 
			{
				BitHelper.BitSetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_hight);
			} else {
				BitHelper.BitResetN (ref m_solidList [t_x, t_y], (int)SimpleWorld.E_LayerType.e_hight);
			}

			break;
		}
	}

}
