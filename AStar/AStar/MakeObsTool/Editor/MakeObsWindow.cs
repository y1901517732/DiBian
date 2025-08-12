#define NET_SORT

using UnityEngine;
using System.Collections;
using UnityEditor;
using System.Xml;
using System.Collections.Generic;
using System.IO;
using System;
using SilkRoads.Blade.FileAPI;
using SilkRoads.Blade.ErrCode;


public class MakeObsWindow : EditorWindow {
	public enum E_eLayerType
	{
		e_ground = 0,
		e_middle = 1,
		e_hight  = 2
	};

	private enum E_mapsize
	{
		e_64   = 64,
		e_128  = 128,
		e_256  = 256,
		e_512  = 512,
		e_1024 = 1024,
		e_2048 = 2048
	};

	//定义一个静态的clickWindwo对象
	private static MakeObsWindow editWindow;

	//定义窗口的ID号和窗口名称
	private static int Windows_id = 0;
	private static string m_windowName = "";
	private static E_eLayerType m_SelectType = E_eLayerType.e_ground;
	private static E_mapsize m_MapSize_x = E_mapsize.e_512;
	private static E_mapsize m_MapSize_y = E_mapsize.e_512;
	private static string m_text;
	public static List<string> nameArray = new List<string>();
	public static bool isMerger = false;
	static byte[,] m_solidList; 
	private int c_cellSize = 1;
	//创建窗口
	public static void addWindow(int windowsid, string windowName)
	{
		Windows_id = windowsid;
		m_windowName = windowName;
		Rect rWindow = new Rect (Screen.width/2, Screen.height/2, 300, 200);
		editWindow = (MakeObsWindow)EditorWindow.GetWindowWithRect(typeof(MakeObsWindow),rWindow,true,windowName);
		editWindow.Show ();
	}

	void OnGUI()
	{
		switch (Windows_id) 
		{
		case 0:
			winOfOpenSelectLayer ();
			break;
		
		case 1:
			winOfMergeMap ();
			break;

		case 2:
			winOfSelectLayer ();
			break;

		case 3:
			winOfUpdateLayer ();
			break;
		}

	}

	/***********************
	 * 函数功能：选择层级
	 * **********************************/
	private void winOfOpenSelectLayer()
	{
		GUI.Label (new Rect (30, 50, 200, 50), m_windowName+" :");

		m_SelectType = (E_eLayerType)EditorGUI.EnumPopup (new Rect (180, 50, 80, 30),m_SelectType);

		if (GUI.Button(new Rect(50, 120, 80, 30), "确定"))
		{
				int temp = (int)m_SelectType;
			if(temp >= (int)E_eLayerType.e_ground && temp <= (int)E_eLayerType.e_hight)
				{
					//DrawCubeByMapId.RemoveAllCube ();
					ShowCube.GetBlockLayer = (SimpleWorld.E_LayerType)temp;
					if (isMerger)
					{
						MarkObsAsCube.DrawMergerCube ();
					} 
					else 
					{
						MarkObsAsCube.DrawCube ();
					}
					//isMerger = false;
					//ExportObs.Show();
					destroy();
				}
		}
		if (GUI.Button(new Rect(170, 120, 80, 30), "取消"))
		{
			destroy();
		}
	}

	private void winOfSelectLayer()
	{
		GUI.Label (new Rect (30, 50, 200, 50), m_windowName+" :");

		m_SelectType = (E_eLayerType)EditorGUI.EnumPopup (new Rect (180, 50, 80, 30),m_SelectType);

		if (GUI.Button(new Rect(50, 120, 80, 30), "确定"))
		{
			int temp = (int)m_SelectType;
			if(temp >= (int)E_eLayerType.e_ground && temp <= (int)E_eLayerType.e_hight)
			{
				//DrawCubeByMapId.RemoveAllCube ();
				ShowCube.GetBlockLayer = (SimpleWorld.E_LayerType)temp;

				ExportObs.Show();
				destroy();
			}
		}
		if (GUI.Button(new Rect(170, 120, 80, 30), "取消"))
		{
			destroy();
		}
	}

	private void winOfUpdateLayer()
	{
		GUI.Label (new Rect (30, 50, 200, 50), m_windowName+" :");

		m_SelectType = (E_eLayerType)EditorGUI.EnumPopup (new Rect (180, 50, 80, 30),m_SelectType);

		if (GUI.Button(new Rect(50, 120, 80, 30), "确定"))
		{
			int temp = (int)m_SelectType;
			if(temp >= (int)E_eLayerType.e_ground && temp <= (int)E_eLayerType.e_hight)
			{
				//DrawCubeByMapId.RemoveAllCube ();
				ShowCube.GetBlockLayer = (SimpleWorld.E_LayerType)temp;

				ExportObs.UpdateAllMap();
				destroy();
			}
		}
		if (GUI.Button(new Rect(170, 120, 80, 30), "取消"))
		{
			destroy();
		}
	}

	//合并地图
	private void winOfMergeMap()
	{
		GUI.Label (new Rect (120, 10, 60, 50), m_windowName);

		GUI.Label (new Rect (10, 30, 60, 50), "地图宽度:");
		m_MapSize_x= (E_mapsize)EditorGUI.EnumPopup (new Rect (70, 30, 60, 50),m_MapSize_x);

		GUI.Label (new Rect (170, 30, 60, 50), "地图高度:");
		m_MapSize_y= (E_mapsize)EditorGUI.EnumPopup (new Rect (230, 30, 60, 50),m_MapSize_y);


		GUI.Box (new Rect (30, 80, 160, 30),m_text);
		if (GUI.Button(new Rect(190, 80, 80, 30), "选择文件夹"))
		{
			m_text = EditorUtility.OpenFolderPanel ("选择合并地图文件夹", "", "");
		}


		if (GUI.Button(new Rect(50, 150, 80, 30), "确定"))
		{
			//创建合并的地图数据
			//if (m_solidList == null)
			{
				m_solidList = new byte[(int)m_MapSize_x, (int)m_MapSize_y];
			}
			byte temp = 0;
			ExportObs.SetAllLayerBlock (ref temp);
			//把所有格子都填充成阻挡
			for (int i = 0; i < (int)m_MapSize_x; i++) 
			{
				for (int j = 0; j < (int)m_MapSize_y; j++) 
				{
					m_solidList[i,j] = temp;
				}
			}
			//得到所有文件
			GetFileNameFromFolder ();
			for (int i = 0; i < nameArray.Count; i++) 
			{
				MergeMapFile (nameArray [i]);
			}

			string path = EditorUtility.SaveFilePanel("Export Obs", "", "mapid", "obs");
			if (path.Length == 0)
			{
				return;
			}
			FileStream fs = File.Create(path);
			BinaryWriter writer = new BinaryWriter(fs);
			// 写入阻挡信息的尺寸;

			byte[] net_x = System.BitConverter.GetBytes ((UInt16)m_MapSize_x);

			byte[] net_z = System.BitConverter.GetBytes ((UInt16)m_MapSize_y);
			//网络字节序
			if (BitConverter.IsLittleEndian) 
			{
				Array.Reverse (net_x);
				Array.Reverse (net_z);
			}
			writer.Write(net_x);
			writer.Write(net_z);
			for (int i = 0; i < (int)m_MapSize_x; i++) 
			{
				for (int j = 0; j < (int)m_MapSize_y; j++) 
				{
					writer.Write (m_solidList [i,j]);
				}
			}
			writer.Flush();
			writer.Close();
			destroy();
		}
		if (GUI.Button(new Rect(170, 150, 80, 30), "取消"))
		{
			destroy();
		}
	}

	private void MergeMapFile(string Path)
	{
		FileStream fs = File.Open(Path, FileMode.Open);
		BinaryReader srr = new BinaryReader(fs);
		//起始点坐标
		UInt16 t_pos_x = srr.ReadUInt16();
		UInt16 t_pos_z = srr.ReadUInt16();
		//地图宽高
		UInt16 mObsSize_x = srr.ReadUInt16();
		UInt16 mObsSize_z = srr.ReadUInt16();
		if (BitConverter.IsLittleEndian) 
		{
			byte[] net_px = System.BitConverter.GetBytes (t_pos_x);
			byte[] net_pz = System.BitConverter.GetBytes (t_pos_z);
			byte[] net_x = System.BitConverter.GetBytes (mObsSize_x);
			byte[] net_z = System.BitConverter.GetBytes (mObsSize_z);
			Array.Reverse (net_px);
			Array.Reverse (net_pz);
			Array.Reverse (net_x);
			Array.Reverse (net_z);
			t_pos_x = System.BitConverter.ToUInt16 (net_px, 0);
			t_pos_z = System.BitConverter.ToUInt16 (net_pz, 0);
			mObsSize_x = System.BitConverter.ToUInt16 (net_x, 0);
			mObsSize_z = System.BitConverter.ToUInt16 (net_z, 0);
		}

		int t_index_x = (int)(t_pos_x / c_cellSize);
		int t_index_z = (int)(t_pos_z / c_cellSize);

		for (UInt16 i = 0; i < mObsSize_z; i++) 
		{
			for (UInt16 j = 0; j < mObsSize_x; j++) 
			{
				byte obs = srr.ReadByte ();
				m_solidList [i +t_index_z ,j + t_index_x] = obs;
			}
		}
		srr.Close();
		fs.Close();
		GameLog.Debug(string.Format("MergeMapFile{0}end",Path));
	}

	/// <summary>
	/// 根据指定的 Assets下的文件路径 返回这个路径下的所有文件名//
	/// </summary>
	/// <returns>文件名数组</returns>
	private void GetFileNameFromFolder()
	{   
		nameArray.Clear ();
		bool typefolderExists = Directory.Exists(m_text);
		if (typefolderExists) 
		{
			string[] files = Directory.GetFiles (m_text);
			for (int i = 0; i < files.Length; i++) 
			{  
				if(files[i].EndsWith(".meta"))
					continue;
				nameArray.Add (files [i]);
			}
		}
	}



	/***********************
	 * 函数功能：关闭窗口
	 * **********************************/
	private void destroy()
	{
		editWindow.EndWindows();
		editWindow.Close();
		editWindow = null;
	}

}
