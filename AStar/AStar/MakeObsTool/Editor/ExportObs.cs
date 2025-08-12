using UnityEditor;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SimpleAI.Navigation;
using SilkRoads.Blade.Bit;
using System.Net;

public class ExportObs
{
	//static int m_cellSize = 1;
	static GameObject obj;
	static byte[,] m_solidList;
	static int m_colsize = 0;
	static int m_rowsize = 0;
	static Vector3 m_terrainpos = Vector3.zero;
	static bool HaveObj(Vector3 pos)
	{
		Ray mRay = new Ray();
		Vector3 dir = new Vector3(0, -1, 0);
		if (null == Terrain.activeTerrain)
		{
			return false;
		}
		pos.y = 1000;
		mRay.direction = dir;
		mRay.origin = pos;
		RaycastHit[] hits;
		hits = Physics.RaycastAll(mRay, 2000);
		if (hits.Length == 0)
		{
			return false;
		}
		for (int index = 0; index < hits.Length; index++)
		{
			if (hits[index].collider.gameObject.layer == LayerMask.NameToLayer("Open")
                || hits[index].collider.gameObject.layer == LayerMask.NameToLayer("Object")
				|| hits[index].collider.gameObject.layer == LayerMask.NameToLayer("PointToObject"))
			{
				return true;
			}
			else
			{
				continue;
			}
		}
		return false;
	}

	static bool IsAirwall(Vector3 pos)
	{
		Ray mRay = new Ray();
		Vector3 dir = new Vector3(0, -1, 0);
		if (null == Terrain.activeTerrain)
		{
			return false;
		}
		pos.y = 1000;
		mRay.direction = dir;
		mRay.origin = pos;
		RaycastHit[] hits;
		hits = Physics.RaycastAll(mRay, 2000);
		if (hits.Length == 0)
		{
			return false;
		}
		for (int index = 0; index < hits.Length; index++)
		{
			if (hits[index].collider.gameObject.layer == LayerMask.NameToLayer("AirWall"))
			{
				return true;
			}
			else
			{
				continue;
			}
		}
		return false;
	}


	static bool IsBlock(Vector3 pos)
	{
		Ray mRay = new Ray();
		Vector3 dir = new Vector3(0, -1, 0);
		if (null == Terrain.activeTerrain)
		{
			return false;
		}
		pos.y = 1000;
		mRay.direction = dir;
		mRay.origin = pos;
		RaycastHit[] hits;
		hits = Physics.RaycastAll(mRay, 2000);
		if (hits.Length == 0)
		{
			return false;
		}
		for (int index = 0; index < hits.Length; index++)
		{
			if (hits[index].collider.gameObject.layer == LayerMask.NameToLayer("Block"))
			{
				return true;
			}
			else
			{
				continue;
			}
		}
		return false;
	}
	[MenuItem("SilkRoads/Map Editor/ExportObs")]
	static void Execute_Map()
	{

		TerrainData data = null;
		Terrain terrain = Terrain.activeTerrain;
		if(null == terrain)
		{
			GameLog.Error("没有选择场景，请先选择场景");
			return;
		}
		data = terrain.terrainData;
		if(null == data)
		{
			GameLog.Error("没有选择场景，请先选择场景");
			return;
		}

		m_colsize = (int)data.size.z;
		m_rowsize = (int)data.size.x;
		m_solidList = null;
		m_solidList = new byte[m_colsize,m_rowsize];
		Vector3 pos = new Vector3(0, 0, 0);	
		m_terrainpos = new Vector3 (terrain.transform.position.x, 0, terrain.transform.position.z);
		for (int colIndex = 0; colIndex < m_colsize; colIndex++)
		{
			for (int rowIndex = 0; rowIndex < m_rowsize; rowIndex++)
			{
				pos.x = rowIndex+m_terrainpos.x+0.1f;
				pos.z = colIndex+m_terrainpos.z+0.1f;
				switch (ShowCube.GetBlockLayer) 
				{
				case SimpleWorld.E_LayerType.e_ground:
					SetBlock (ref m_solidList[colIndex,rowIndex]);
					break;
				case SimpleWorld.E_LayerType.e_middle:
				case SimpleWorld.E_LayerType.e_hight:
                    SetBlock(ref m_solidList[colIndex, rowIndex]);
					//SetOpen (ref m_solidList [colIndex, rowIndex]);
					break;
				}
//				byte t_temp = 0;
//				SetAllLayerBlock (ref t_temp);
//				m_solidList[colIndex,rowIndex] =  t_temp;
				if (ShowCube.GetBlockLayer == SimpleWorld.E_LayerType.e_ground) 
				{
					bool t_airwall = IsAirwall (pos);
					if (t_airwall) 
					{
						//byte temp = 0;
						SetAirWall (ref m_solidList [colIndex, rowIndex]);
						//m_solidList[colIndex,rowIndex] = temp;
					}
//					bool haveobj = HaveObj (pos);
//					if (haveobj) 
//					{
//						//byte temp = 0;
//						SetOpen (ref m_solidList [colIndex, rowIndex]);
//						//m_solidList[colIndex,rowIndex] =  temp;
//					}

				} 
				bool haveobj = HaveObj (pos);
				if (haveobj)
				{

					SetOpen (ref m_solidList[colIndex,rowIndex]);
					//m_solidList[colIndex,rowIndex] =  temp;
				}



				bool haveblock = IsBlock (pos);
				if (haveblock)
				{

					SetBlock (ref m_solidList[colIndex,rowIndex]);
					//m_solidList[colIndex,rowIndex] =  temp;
				}

			}
		}

        //注释选择层级代码，直接默认为groud层级。直接显示ObsCube
        MarkObsAsCube.Select_Layer ();
        //int temp = (int)MakeObsWindow.E_eLayerType.e_ground;
        //ShowCube.GetBlockLayer = (SimpleWorld.E_LayerType)temp;
        Show();
    }

	[MenuItem("SilkRoads/Map Editor/Update")]
	static void Execute_UpdateMap()
	{
		MarkObsAsCube.Update_Layer ();
	}

	[MenuItem("SilkRoads/Map Editor/CheckMapData")]
	public static void CheckData()
	{
		for (int colIndex = 0; colIndex < m_colsize; colIndex++)
		{
			for (int rowIndex = 0; rowIndex < m_rowsize; rowIndex++)
			{
				if (BitHelper.BitCheck(m_solidList[colIndex, rowIndex], (int)SimpleWorld.E_LayerType.e_ground) && BitHelper.BitCheck(m_solidList[colIndex, rowIndex], (int)SimpleWorld.E_LayerType.e_airwall))
				{
					SetAirWall(ref m_solidList[colIndex, rowIndex]);
				}
            }
		}
		SaveBlockData(false);
    }
	public static void UpdateAllMap()
	{
		GameLog.Warn("UpdateAllMap");
		Vector3 pos = new Vector3(0, 0, 0);
		for (int colIndex = 0; colIndex < m_colsize; colIndex++)
		{
			for (int rowIndex = 0; rowIndex < m_rowsize; rowIndex++)
			{
				pos.x = rowIndex+m_terrainpos.x+0.1f;
				pos.z = colIndex+m_terrainpos.z+0.1f;
				switch (ShowCube.GetBlockLayer) 
				{
				case SimpleWorld.E_LayerType.e_ground:
					SetBlock (ref m_solidList[colIndex,rowIndex]);
					break;
				case SimpleWorld.E_LayerType.e_middle:
				case SimpleWorld.E_LayerType.e_hight:
                    SetBlock(ref m_solidList[colIndex, rowIndex]);
					break;
				}

				bool haveobj = HaveObj (pos);
				if (haveobj)
				{

					SetOpen (ref m_solidList[colIndex,rowIndex]);
					//m_solidList[colIndex,rowIndex] =  temp;
				}
				if (SimpleWorld.E_LayerType.e_ground == ShowCube.GetBlockLayer) 
				{
					bool t_airwall = IsAirwall(pos);
					if (t_airwall)
					{

						SetAirWall (ref m_solidList[colIndex,rowIndex]);
						//m_solidList[colIndex,rowIndex] = temp;
					}
				}




				bool haveblock = IsBlock (pos);
				if (haveblock)
				{

					SetBlock (ref m_solidList[colIndex,rowIndex]);
					//m_solidList[colIndex,rowIndex] =  temp;
				}
			}
		}
		//Show ();
	}
	public static void DrawMapCube(string path,string mapId,bool IsMerger)
	{

		if (string.IsNullOrEmpty(path))
		{
			GameLog.Debug("error mapName");
			return;
		}

		FileStream fs = File.Open(path, FileMode.Open);
		BinaryReader srr = new BinaryReader(fs);
		if (IsMerger) 
		{
			int mPos_x = srr.ReadUInt16();
			int mPos_z = srr.ReadUInt16();
			byte[] net_px = System.BitConverter.GetBytes ((Int16)mPos_x);
			byte[] net_pz = System.BitConverter.GetBytes ((Int16)mPos_z);
			if (BitConverter.IsLittleEndian) 
			{
				Array.Reverse (net_px);
				Array.Reverse (net_pz);

			}
			mPos_x = System.BitConverter.ToUInt16 (net_px, 0);
			mPos_z = System.BitConverter.ToUInt16 (net_pz, 0);
			m_terrainpos = new Vector3 (mPos_x, 0, mPos_z);
		}

		m_rowsize = srr.ReadUInt16();
		m_colsize = srr.ReadUInt16();
		//
		byte[] net_x = System.BitConverter.GetBytes ((Int16)m_rowsize);
		byte[] net_z = System.BitConverter.GetBytes ((Int16)m_colsize);
		if (BitConverter.IsLittleEndian) 
		{
			Array.Reverse (net_x);
			Array.Reverse (net_z);
		}
		m_rowsize = System.BitConverter.ToUInt16 (net_x, 0);
		m_colsize = System.BitConverter.ToUInt16 (net_z, 0);

		if (m_solidList == null)
		{
			m_solidList = new byte[m_colsize, m_rowsize];
		}

	

		for (UInt16 i = 0; i < m_colsize; ++i)
		{
			for (UInt16 j = 0; j < m_rowsize; ++j)
			{
				byte obs = srr.ReadByte();//听说0表示非阻挡？
			
				m_solidList[i, j] = obs;
			}
		}
		srr.Close();
		fs.Close();
		Show ();
		GameLog.Debug("draw map cube end");
	}
	public static void Show()
	{
		if (obj != null) 
		{
			GameObject.DestroyImmediate(obj);
		}
		obj = new GameObject("ShowCub");

		ShowCube m_ShowCub = obj.AddComponent<ShowCube>();
		if (m_ShowCub != null) 
		{
			m_ShowCub.SetDate (m_solidList, m_colsize, m_rowsize,m_terrainpos.x,m_terrainpos.z);

		}
	}

	public static void SaveBlockData(bool IsMerger)
	{

        // TODO 写文件;
        //string path = EditorUtility.SaveFilePanel("Export Obs", "", "mapid", "obs");
        //由于单层数据和刷a*网格数据一致，讲文件名从obs改为bytes,以后有问题再改回去。
        string path = EditorUtility.SaveFilePanel("Export Obs", "", "mapid", "bytes");
        if (path.Length == 0)
		{
			return;
		}
		FileStream fs = File.Create(path);
		BinaryWriter writer = new BinaryWriter(fs);
		//GameLog.Error (m_terrainpos.x);
		if (IsMerger) 
		{
			byte[] pos_x = System.BitConverter.GetBytes ((UInt16)m_terrainpos.x);
			byte[] pos_z = System.BitConverter.GetBytes ((UInt16)m_terrainpos.z);
			if (BitConverter.IsLittleEndian) 
			{
				Array.Reverse (pos_x);
				Array.Reverse (pos_z);
			}
			writer.Write (pos_x);
			writer.Write (pos_z);
		}
		//地型大小
		byte[] net_x = System.BitConverter.GetBytes ((UInt16)m_rowsize);

		byte[] net_z = System.BitConverter.GetBytes ((UInt16)m_colsize);
		if (BitConverter.IsLittleEndian) 
		{
			Array.Reverse (net_x);
			Array.Reverse (net_z);
		}
		writer.Write(net_x);
		writer.Write(net_z);
		for (int colIndex = 0; colIndex < m_colsize; colIndex++) 
		{
			for (int rowIndex = 0; rowIndex < m_rowsize; rowIndex++) 
			{
				writer.Write(m_solidList[colIndex, rowIndex]);
			}
		}
		writer.Flush();
		writer.Close();
		fs.Close ();
		GameLog.Debug("save block data end");
	}

	public static void SetCubflag(Vector3 pos, SimpleWorld.E_LayerType blcoklayer, bool isblock, bool isairwall)
	{
		int t_x = (int)pos.z;
		int t_y = (int)pos.x;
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


//	public static void ResetAllLayerBlock(ref byte temp)
//	{
//		BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_airwall);
//		BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_ground);
//		BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_middle);
//		BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_hight);
//	}
//
	public static void SetAllLayerBlock(ref byte temp)
	{
		BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_ground);
		BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_middle);
		BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_hight);
	}
//
//
//	static void SetAirWallBlock(ref byte temp)
//	{
//		BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_airwall);
//		BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_middle);
//		BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_hight);
//		BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_ground);
//	}
	public static void SetOpen(ref byte temp)
	{
		switch (ShowCube.GetBlockLayer) 
		{
			case SimpleWorld.E_LayerType.e_ground:
				BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_ground);
				BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_airwall);
				break;
			case SimpleWorld.E_LayerType.e_middle:
				BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_middle);
				break;
			case SimpleWorld.E_LayerType.e_hight:
				BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_hight);
				break;
		}

	}
	public static void SetBlock(ref byte temp)
	{
		switch (ShowCube.GetBlockLayer) 
		{
		case SimpleWorld.E_LayerType.e_ground:
			BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_ground);
			BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_airwall);
			break;
		case SimpleWorld.E_LayerType.e_middle:
			BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_middle);
			break;
		case SimpleWorld.E_LayerType.e_hight:
			BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_hight);
			break;
		}

	}

	public static void SetAirWall(ref byte temp)
	{
		switch (ShowCube.GetBlockLayer) 
		{
		case SimpleWorld.E_LayerType.e_ground:
			BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_ground);
			BitHelper.BitSetN (ref temp, (int)SimpleWorld.E_LayerType.e_airwall);
			break;
		case SimpleWorld.E_LayerType.e_middle:
			BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_middle);
			break;
		case SimpleWorld.E_LayerType.e_hight:
			BitHelper.BitResetN (ref temp, (int)SimpleWorld.E_LayerType.e_hight);
			break;
		}
	}
}

