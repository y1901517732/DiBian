using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using SilkRoads.Blade.Bit;
using SimpleAI.Planning;
using System.Net;

public class DrawCubeByMapId
{
	private static SimpleWorld.E_LayerType m_blayer = SimpleWorld.E_LayerType.e_ground;
	public static SimpleWorld.E_LayerType GetBlockLayer
	{
		get{ return m_blayer; }
		set{ m_blayer = value; }
	}
	private static string m_mappath = string.Empty;
	static byte[,] m_solidList = null;
	static string mMapId;
	static UInt16 mObsSize_x = 0;
	static UInt16 mObsSize_z = 0;
	static UInt16 mPos_x = 0;
	static UInt16 mPos_z = 0;
	public static GameObject mCubeObject = null;
	public static GameObject[,] mCubes = null;
	static Vector3 tempVector3;
	//const byte BlockType = 1;

	static Material airwall = null;
	static Material open = null;
	static Material gree = null;
	static Material block = null;

	//清除所有格子
	static void ClearCube()
	{
		if (mCubeObject == null || mCubes == null)
		{
			return;
		}

		for (UInt16 i = 0; i < mObsSize_x; ++i)
		{
			for (UInt16 j = 0; j < mObsSize_z; ++j)
			{
				GameObject obj = mCubes[i, j];
				if (obj == null)
				{
					continue;
				}
				GameObject.DestroyObject(obj);
				mCubes[i, j] = null;
			}
		}
		mCubes = null;
		m_solidList = null;
		mObsSize_x = 0;
		mObsSize_z = 0;
	}

	public static void SetBlockState(GameObject selectObj, PathNode.eBlockType state)
	{
		if (selectObj == null || m_solidList == null)
		{
			return;
		}
		string[] index = selectObj.name.Split('_');
		if (index == null || index.Length < 2)
		{
			return;
		}
		int i = Convert.ToInt32(index[0]);
		int j = Convert.ToInt32(index[1]);
		SetLayerBlock(ref m_solidList[i, j],state);
		PathNode.eBlockType temp = GetLayerBlock(m_solidList[i, j]);
		UpdateCubeColor(selectObj, temp);

	}
	private static void SetLayerBlock(ref byte obs, PathNode.eBlockType state)
	{
		BitHelper.BitResetN (ref obs, (int)SimpleWorld.E_LayerType.e_airwall);
		switch (GetBlockLayer) 
		{
		case SimpleWorld.E_LayerType.e_ground:
			if (state == PathNode.eBlockType.kBlock) 
			{
					BitHelper.BitResetN(ref obs, (int)SimpleWorld.E_LayerType.e_airwall);
					BitHelper.BitSetN (ref obs, (int)SimpleWorld.E_LayerType.e_ground);
			} 
			else if(state == PathNode.eBlockType.kAirWall)
			{
					BitHelper.BitResetN(ref obs, (int)SimpleWorld.E_LayerType.e_ground);
					BitHelper.BitSetN (ref obs, (int)SimpleWorld.E_LayerType.e_airwall);
			}
			else 
			{
				BitHelper.BitResetN (ref obs, (int)SimpleWorld.E_LayerType.e_ground);
			}
			break;
		case SimpleWorld.E_LayerType.e_middle:
			if (state == PathNode.eBlockType.kBlock) 
			{
				 BitHelper.BitSetN (ref obs, (int)SimpleWorld.E_LayerType.e_middle);
			} 
			else 
			{
				 BitHelper.BitResetN (ref obs, (int)SimpleWorld.E_LayerType.e_middle);
			}
			break;
		case SimpleWorld.E_LayerType.e_hight:
			if (state == PathNode.eBlockType.kBlock) 
			{
				 BitHelper.BitSetN (ref obs, (int)SimpleWorld.E_LayerType.e_hight);
			} 
			else 
			{
				 BitHelper.BitResetN (ref obs, (int)SimpleWorld.E_LayerType.e_hight);
			}
			break;
		}
	}
	static void UpdateCubeData(int i, int j, PathNode.eBlockType state)
	{
		if (i < 0 || j < 0 || i >= mObsSize_x || j >= mObsSize_z)
		{
			return;
		}
		SetLayerBlock(ref m_solidList[i, j],state);
		//m_solidList[i, j] = state;
		PathNode.eBlockType temp = GetLayerBlock(m_solidList[i, j]);
		UpdateCubeColor(mCubes[i, j], temp);

		int i1 = i - 1;
		int i2 = i + 1;
		int j1 = j - 1;
		int j2 = j + 1;
		UpdateAllCubeData(i1, i2, j1, j2, state);
	}

	static void UpdateAllCubeData(int i1, int i2, int j1, int j2, PathNode.eBlockType state)
	{
		for (int x = i1; x <= i2; x++)
		{
			if (x < 0 || x >= mObsSize_x)
			{
				continue;
			}
			for (int y = j1; y <= j2; y++)
			{
				if (y < 0 || y >= mObsSize_z)
				{
					continue;
				}
				PathNode.eBlockType temp = GetLayerBlock (m_solidList [x, y]);
		
				if (temp == PathNode.eBlockType.kAirWall) 
				{
					break;
				}
				if (temp == state)
				{
					continue;
				}

				UpdateCubeData(x, y, state);
			}
		}
	}

	public static void SetAllState(GameObject selectObj, PathNode.eBlockType state)
	{
		if (selectObj == null || m_solidList == null)
		{
			return;
		}
		string[] index = selectObj.name.Split('_');
		if (index == null || index.Length < 2)
		{
			return;
		}
		int i = Convert.ToInt32(index[0]);
		int j = Convert.ToInt32(index[1]);
		UpdateCubeData(i, j, state);
	}
	
	public static void SaveBlockData()
	{
		string path = m_mappath;//GetObsFilePathByMapId(mMapId);
		FileStream fs = File.Create(path);
		BinaryWriter writer = new BinaryWriter(fs);
		// 写入阻挡信息的尺寸;
		byte[] pos_x = System.BitConverter.GetBytes (mPos_x);
		byte[] pos_z = System.BitConverter.GetBytes (mPos_z);
		byte[] net_x = System.BitConverter.GetBytes (mObsSize_x);
		byte[] net_z = System.BitConverter.GetBytes (mObsSize_z);
		if (BitConverter.IsLittleEndian) 
		{
			Array.Reverse (pos_x);
			Array.Reverse (pos_z);
			Array.Reverse (net_x);
			Array.Reverse (net_z);
		}
		writer.Write(pos_x);
		writer.Write(pos_z);
		writer.Write(net_x);
		writer.Write(net_z);
		for (UInt16 i = 0; i < mObsSize_x; ++i)
		{
			for (UInt16 j = 0; j < mObsSize_z; ++j)
			{
				writer.Write(m_solidList[i, j]);
			}
		}
		writer.Flush();
		writer.Close();
		fs.Close();
		GameLog.Debug("save block data end");
	}


	public static void DrawMergerMapCube(string path,string mapId)
	{
		m_mappath = path;
		if (mapId != mMapId)
		{
			ClearCube();
			mMapId = mapId;
		}
		if (mCubeObject == null)
		{
			mCubeObject = new GameObject();

			mCubeObject.name = "RootCube"+GetBlockLayer;
		}
		
		string obsFilePath = m_mappath;//GetObsFilePathByMapId(mapId);
		if (string.IsNullOrEmpty(obsFilePath))
		{
			GameLog.Debug("error mapName");
			return;
		}

		FileStream fs = File.Open(obsFilePath, FileMode.Open);
		BinaryReader srr = new BinaryReader(fs);
		mPos_x = srr.ReadUInt16();
		mPos_z = srr.ReadUInt16();
		mObsSize_x = srr.ReadUInt16();
		mObsSize_z = srr.ReadUInt16();
		//
		if (BitConverter.IsLittleEndian) 
		{
			byte[] net_px = System.BitConverter.GetBytes (mPos_x);
			byte[] net_pz = System.BitConverter.GetBytes (mPos_z);
			byte[] net_x = System.BitConverter.GetBytes (mObsSize_x);
			byte[] net_z = System.BitConverter.GetBytes (mObsSize_z);

			Array.Reverse (net_px);
			Array.Reverse (net_pz);
			Array.Reverse (net_x);
			Array.Reverse (net_z);
		
			mPos_x = System.BitConverter.ToUInt16 (net_px, 0);
			mPos_z = System.BitConverter.ToUInt16 (net_pz, 0);
			mObsSize_x = System.BitConverter.ToUInt16 (net_x, 0);
			mObsSize_z = System.BitConverter.ToUInt16 (net_z, 0);
		}
		if (m_solidList == null)
		{
			m_solidList = new byte[mObsSize_x, mObsSize_z];
		}

		if (mCubes == null)
		{
			mCubes = new GameObject[mObsSize_x, mObsSize_z];
		}
		
		for (UInt16 i = 0; i < mObsSize_x; ++i)
		{
			for (UInt16 j = 0; j < mObsSize_z; ++j)
			{
				byte obs = srr.ReadByte();//听说0表示非阻挡？

				tempVector3.x = mPos_x+j;
				tempVector3.z = mPos_z+i;
				float z = GetHeight(tempVector3);
				tempVector3.y = z;
				tempVector3.z += 0.5f;
				tempVector3.x += 0.5f;

				DrawCube(tempVector3, obs, i, j);
			}
		}
		srr.Close();
		fs.Close();
		GameLog.Debug("draw map cube end");
	}

	public static void RemoveAllCube()
	{
		if (mCubeObject != null)
		{
			GameObject.DestroyImmediate(mCubeObject);
			mCubeObject = null;
		}
		mCubes = null;
		m_solidList = null;
		mObsSize_x = 0;
		mObsSize_z = 0;
	}

	static void UpdateCubeColor(GameObject obj, PathNode.eBlockType obs)
	{
		if (obj == null)
		{
			return;
		}
		MeshRenderer render = null;
		switch (obs) 
		{
		case PathNode.eBlockType.kOpen:
			if (open == null)
			{
				open = Resources.Load<Material>("blockmat/open");
			}
			render = obj.GetComponent<MeshRenderer>();
			render.material = open;
			break;
		case PathNode.eBlockType.kBlock:
			if (block == null) 
			{
				block = Resources.Load<Material> ("blockmat/block");
			}
			render = obj.GetComponent<MeshRenderer> ();
			render.material = block;
			break;
		case PathNode.eBlockType.kAirWall:
			if (airwall == null) 
			{
				airwall = Resources.Load<Material> ("blockmat/airwall");
			}
			render = obj.GetComponent<MeshRenderer> ();
			render.material = airwall;
			break;
		}	
	}

	static void DrawCube(Vector3 pos, byte obs, int i, int j)
	{
		m_solidList[i, j] = obs;
		GameObject obj = mCubes[i, j];
		if (obj == null)
		{
			obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
			obj.name = string.Format("{0}_{1}", i, j);
			mCubes[i, j] = obj;
		}
		if (obj != null)
		{
			obj.transform.position = pos;
			obj.transform.parent = mCubeObject.transform;

			//jiabin
			PathNode.eBlockType temp = GetLayerBlock(obs);
			UpdateCubeColor(obj, temp);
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
	static string GetObsFilePathByMapId(string mapId)
	{
		string path = string.Format("{0}\\objs\\{1}.obs", Directory.GetCurrentDirectory(), mapId);
		return path;
	}

	static float GetHeight(Vector3 pos)
	{
		Ray mRay = new Ray();
		Vector3 dir = new Vector3(0, -1, 0);
		if (null == Terrain.activeTerrain)
		{
			return pos.y;
		}
		pos.y = 1000;
		mRay.direction = dir;
		mRay.origin = pos;
		RaycastHit[] hits;
		hits = Physics.RaycastAll(mRay, 2000);
		if (hits.Length == 0)
		{
			return pos.y;
		}
		float maxHeight = 0.0f;
		for (int index = 0; index < hits.Length; index++)
		{
			if (hits[index].collider.gameObject.layer == LayerMask.NameToLayer("PointToObject")
				|| hits[index].collider.gameObject.layer == LayerMask.NameToLayer("Terrain"))
			{
				// 一个循环至少应该跟地形碰撞;
				if (hits[index].point.y > maxHeight)
				{
					maxHeight = hits[index].point.y;
				}
			}
			else
			{
				continue;
			}
		}
		// 返回0说明出错了，连地形都没有碰撞上;
		return maxHeight + 0.1f;
	}


	public static void DrawMapCube(string path,string mapId)
	{
		m_mappath = path;
		if (mapId != mMapId)
		{
			ClearCube();
			mMapId = mapId;
		}
		if (mCubeObject == null)
		{
			mCubeObject = new GameObject();

			mCubeObject.name = "RootCube"+GetBlockLayer;
		}

		string obsFilePath = m_mappath;//GetObsFilePathByMapId(mapId);
		if (string.IsNullOrEmpty(obsFilePath))
		{
			GameLog.Debug("error mapName");
			return;
		}

		FileStream fs = File.Open(obsFilePath, FileMode.Open);
		BinaryReader srr = new BinaryReader(fs);
		//mPos_x = srr.ReadUInt16();
		//mPos_z = srr.ReadUInt16();
		mObsSize_x = srr.ReadUInt16();
		mObsSize_z = srr.ReadUInt16();

		//网络字节序
		if (BitConverter.IsLittleEndian)
		{
			byte[] net_x = System.BitConverter.GetBytes (mObsSize_x);
			byte[] net_z = System.BitConverter.GetBytes (mObsSize_z);
			Array.Reverse (net_x);
			Array.Reverse (net_z);
			mObsSize_x = System.BitConverter.ToUInt16 (net_x, 0);
			mObsSize_z = System.BitConverter.ToUInt16 (net_z, 0);
		}

		if (m_solidList == null)
		{
			m_solidList = new byte[mObsSize_x, mObsSize_z];
		}

		if (mCubes == null)
		{
			mCubes = new GameObject[mObsSize_x, mObsSize_z];
		}

		for (UInt16 i = 0; i < mObsSize_x; ++i)
		{
			for (UInt16 j = 0; j < mObsSize_z; ++j)
			{
				byte obs = srr.ReadByte();//听说0表示非阻挡？

				tempVector3.x = j;
				tempVector3.z = i;
				float z = GetHeight(tempVector3);
				tempVector3.y = z;
				tempVector3.z += 0.5f;
				tempVector3.x += 0.5f;

				DrawCube(tempVector3, obs, i, j);
			}
		}
		srr.Close();
		fs.Close();
		GameLog.Debug("draw map cube end");
	}

	public static void SaveMergerBlockData()
	{
		string path = m_mappath;//GetObsFilePathByMapId(mMapId);
		FileStream fs = File.Create(path);
		BinaryWriter writer = new BinaryWriter(fs);
		// 写入阻挡信息的尺寸;
		byte[] net_x = System.BitConverter.GetBytes (mObsSize_x);
		byte[] net_z = System.BitConverter.GetBytes (mObsSize_z);
		if (BitConverter.IsLittleEndian) 
		{
			Array.Reverse (net_x);
			Array.Reverse (net_z);
		}
		writer.Write(net_x);
		writer.Write(net_z);
		for (UInt16 i = 0; i < mObsSize_x; ++i)
		{
			for (UInt16 j = 0; j < mObsSize_z; ++j)
			{
				writer.Write(m_solidList[i, j]);
			}
		}
		writer.Flush();
		writer.Close();
		fs.Close();
		GameLog.Debug("save block data end");
	}

//	public static void CheckSaveBlockData()
//	{
//		if (mPos_x == 0 && mPos_z == 0) {
//			GameLog.Error ("CheckSaveBlockData  0");
//			SaveMergerBlockData ();
//		} 
//		else 
//		{
//			GameLog.Error ("CheckSaveBlockData  1");
//			SaveBlockData ();
//		}
//	}


	public static void DrawCubeDemo(Vector3 pos, Transform trf)
	{
		GameObject obj = null;
	
		obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
		obj.transform.position = pos;
		obj.transform.parent = trf;

		MeshRenderer render = null;
		if (gree == null) 
		{
			gree = Resources.Load<Material> ("blockmat/gree");
		}
		render = obj.GetComponent<MeshRenderer> ();
		render.material = gree;

	}

}
