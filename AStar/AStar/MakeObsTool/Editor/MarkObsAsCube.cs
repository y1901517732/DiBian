using System.Collections.Generic;
using UnityEditor;
using System;
using System.IO;
using System.Xml;
using UnityEngine;
using SimpleAI.Planning;

public class MarkObsAsCube
{
	
	private static string m_filepath = string.Empty; 
	private static string m_mapId = string.Empty;
	#region 设置格子
//	[MenuItem("T3/Map Editor/MakeBlock/Block #1")]
//	public static void SetBlock()
//	{
//		GameObject[] selectobjs = Selection.gameObjects;
//		foreach (GameObject obj in selectobjs) 
//		{
//			if(obj.GetComponent<MeshFilter> () == null)
//			{
//				continue;
//			}
//			if(obj.GetComponent<MeshFilter> ().sharedMesh.name.Contains("Cube"))
//			{
//				DrawCubeByMapId.SetBlockState(obj, PathNode.eBlockType.kBlock);
//			}
//		}
//	}
//
//	[MenuItem("T3/Map Editor/MakeBlock/Open #2")]
//	public static void SetOpen()
//	{
//		GameObject[] selectobjs = Selection.gameObjects;
//		foreach (GameObject obj in selectobjs) 
//		{
//			if(obj.GetComponent<MeshFilter> () == null)
//			{
//				continue;
//			}
//			if(obj.GetComponent<MeshFilter> ().sharedMesh.name.Contains("Cube"))
//			{
//				DrawCubeByMapId.SetBlockState(obj, PathNode.eBlockType.kOpen);
//			}
//			
//		}
//	}
//	
//
//
//	[MenuItem("T3/Map Editor/MakeBlock/AirWall #3")]
//	public static void SetAirWall()
//	{
//		GameObject[] selectobjs = Selection.gameObjects;
//		foreach (GameObject obj in selectobjs) 
//		{
//			if(obj.GetComponent<MeshFilter> () == null)
//			{
//				continue;
//			}
//			if(obj.GetComponent<MeshFilter> ().sharedMesh.name.Contains("Cube"))
//			{
//				DrawCubeByMapId.SetBlockState(obj, PathNode.eBlockType.kAirWall);
//			}
//		}
//	}
//	[MenuItem("T3/Map Editor/MakeBlock/AllOpen #a")]
//	public static void SetAllOpen()
//	{
//		GameObject selectObj = Selection.activeGameObject;
//		DrawCubeByMapId.SetAllState(selectObj, PathNode.eBlockType.kOpen);
//	}
//
//	[MenuItem("T3/Map Editor/MakeBlock/AllBlock #b")]
//	public static void SetAllBlock()
//	{
//		GameObject selectObj = Selection.activeGameObject;
//		DrawCubeByMapId.SetAllState(selectObj, PathNode.eBlockType.kBlock);
//	}
	#endregion


		

	[MenuItem("SilkRoads/Map Editor/Single Map/Save")]
	public static void SaveSingleMapBlockData()
	{
		ExportObs.SaveBlockData(false);
	}
	[MenuItem("SilkRoads/Map Editor/Combined Map/Save")]
	public static void SaveCombinedMapBlockData()
	{
		ExportObs.SaveBlockData(true);
	}


	[MenuItem("SilkRoads/Map Editor/Single Map/Open")]
	static void Execute()
	{
		m_filepath = EditorUtility.OpenFilePanel("Open Obs", "", "obs");
		string fileName = System.IO.Path.GetFileName(m_filepath);
		if (string.IsNullOrEmpty(fileName) || fileName.Length <= 4)
		{
			return;
		}
		MakeObsWindow.isMerger = false;
		m_mapId = fileName.Substring(0, (fileName.Length - 4));
		Execute_Layer ();

	}



	[MenuItem("SilkRoads/Map Editor/Combined Map/Open")]
	public static void ExecuteCheckMerger()
	{
		m_filepath = EditorUtility.OpenFilePanel("Open Obs", "", "obs");
		string fileName = System.IO.Path.GetFileName(m_filepath);
		if (string.IsNullOrEmpty(fileName) || fileName.Length <= 4)
		{
			return;
		}
		MakeObsWindow.isMerger = true;
		m_mapId = fileName.Substring(0, (fileName.Length - 4));
		Execute_Layer ();

	}
	public static void Select_Layer()
	{
		MakeObsWindow.addWindow (2,"请选择要编辑的层级");
	}

	public static void Update_Layer()
	{
		MakeObsWindow.addWindow (3,"请选择要编辑的层级");
	}

	[MenuItem("SilkRoads/Map Editor/Single Map/SelectBlockLayer")]
	public static void Execute_Layer()
	{
				if (string.IsNullOrEmpty (m_filepath) || string.IsNullOrEmpty (m_mapId)) 
				{
					Execute ();
				}
		MakeObsWindow.addWindow (0,"请选择要编辑的层级");

	}

	[MenuItem("SilkRoads/Map Editor/Combined Map/SelectBlockLayer")]
	public static void Execute_CombinedLayer()
	{
		if (string.IsNullOrEmpty (m_filepath) || string.IsNullOrEmpty (m_mapId)) 
		{
			Execute ();
		}
		MakeObsWindow.addWindow (0,"请选择要编辑的层级");

	}



	public static void DrawCube ()
	{
		ExportObs.DrawMapCube(m_filepath,m_mapId,false);
	}
	public static void DrawMergerCube ()
	{
		ExportObs.DrawMapCube(m_filepath,m_mapId,true);
	}


	[MenuItem("SilkRoads/Map Editor/Combined Map/MergeMap")]
	static void Execute_MergeMap()
	{
		
		MakeObsWindow.addWindow (1,"合并地图");

	}
}
