#region Copyright
// ******************************************************************************************
//
// 							SimplePath, Copyright © 2011,  
//
// ******************************************************************************************
#endregion

using UnityEngine;
using System.Collections;
using SimpleAI.Navigation;
using System;
using System.IO;
//using T3GameClient;

[RequireComponent(typeof(PathGridComponent))]
public class ObstacleGridComponent : MonoBehaviour
{
	#region Unity Editor Fields
	public Color			m_obstructedCellColor = Color.red;
	public bool 			m_show = false;
	public bool 			m_rasterizeEveryFrame = false;
	#endregion
	
	#region Fields
	private PathGrid		m_pathGrid;
	#endregion
	
	#region MonoBehaviour Functions
	void Start()
	{
		m_pathGrid = GetComponent<PathGridComponent>().PathGrid;
		
		//Rasterize(null);
	}

	void Update () 
	{
        //if ( m_rasterizeEveryFrame )
        //{
        //    Rasterize();
        //}
	}
	/*
	/// <summary>
	/// Rasterize the obstacles into the grid.
	/// </summary>
	public void Rasterize()
	{
		// Clear the path grid from all blockages
		for (int i = 0; i < m_pathGrid.NumberOfCells; i++)
		{
			m_pathGrid.SetSolidity(i, false);
		}
		
		// Render all of the footprints into the path grid as blocked
		FootprintComponent[] footprintArray = (FootprintComponent[])GameObject.FindObjectsOfType(typeof(FootprintComponent));
		foreach (FootprintComponent footprint in footprintArray)
		{	
			int numObstructedCells = 0;
			int[] obstructedCells = footprint.GetObstructedCells(m_pathGrid, out numObstructedCells);
			
			for ( int i = 0; i < numObstructedCells; i++ )
			{
				int obstructedCellIndex = obstructedCells[i];
				if ( m_pathGrid.IsInBounds(obstructedCellIndex) )
				{
					m_pathGrid.SetSolidity(obstructedCellIndex, true);
				}
			}
		}	
	}
     */
	/// <summary>
	/// 设置动态阻挡;
	/// </summary>
	/// <param name="obj">动态阻挡的物件</param>
	/// <param name="add">treu表示是添加动态阻挡，false表示把动态阻挡去除</param>
	public void DynRasterize(GameObject obj, bool add)
	{
		// 因为关键代码已经被注释掉了，本接口已经没有任何实际意义，而且还会报出warning。注释掉本接口，有需要的请再打开;
//        if (null == obj)
//        {
//            return;
//        }
//        FootprintComponent footprint = obj.AddComponent<FootprintComponent>();
//        if (null == footprint)
//        {
//            return;
//        }
//        int numObstructedCells = 0;
//        int[] obstructedCells = footprint.GetObstructedCells(m_pathGrid, out numObstructedCells);

//        if (add == true)
//        {
//            for (int i = 0; i < numObstructedCells; i++)
//            {
//                int obstructedCellIndex = obstructedCells[i];
////				SimpleWorld.GetInstance().SetDynSolidity(obstructedCellIndex, true);
//            }
//        } 
//        else
//        {
//            for (int i = 0; i < numObstructedCells; i++)
//            {
//                int obstructedCellIndex = obstructedCells[i];
////				SimpleWorld.GetInstance().SetDynSolidity(obstructedCellIndex, true);
//            }
//        }
	}

    
    /// <summary>
    /// Rasterize the obstacles into the grid.
    /// </summary>
    public void Rasterize(byte[] BlockFile)
    {
        // Clear the path grid from all blockages
        for (int i = 0; i < m_pathGrid.NumberOfCells; i++)
        {
			m_pathGrid.SetSolidity(i, (byte)SimpleAI.Planning.PathNode.eBlockType.kOpen);
        }

       if (BlockFile == null)
       {
           GameLog.Debug("Obs Empty!");
           return;
       }
        //Int32 column = BitConverter.ToInt16(BlockFile,0);
        Int32 size = BlockFile.Length;
        //byte[] BlockInfo = new byte[size-2];
        for (Int32 i=2;i<size;++i)
        {
            if (BlockFile[i] == 0)
            {
				m_pathGrid.SetSolidity(i - 2, (byte)SimpleAI.Planning.PathNode.eBlockType.kBlock);
            }
        }
        
        // Render all of the footprints into the path grid as blocked
        //FootprintComponent[] footprintArray = (FootprintComponent[])GameObject.FindObjectsOfType(typeof(FootprintComponent));
        //foreach (FootprintComponent footprint in footprintArray)
        //{
        //    int numObstructedCells = 0;
        //    int[] obstructedCells = footprint.GetObstructedCells(m_pathGrid, out numObstructedCells);

        //    for (int i = 0; i < numObstructedCells; i++)
        //    {
        //        int obstructedCellIndex = obstructedCells[i];
        //        if (m_pathGrid.IsInBounds(obstructedCellIndex))
        //        {
        //            m_pathGrid.SetSolidity(obstructedCellIndex, true);
        //        }
        //    }
        //}
    }

	void OnDrawGizmos()
	{
		Gizmos.color = m_obstructedCellColor;
		if ( m_show && m_pathGrid != null )
		{
			for ( int i = 0; i < m_pathGrid.NumberOfCells; i++ )
			{
				if ( m_pathGrid.IsBlocked(i) )
				{
					Vector3 cellPos = m_pathGrid.GetCellCenter(i);
					cellPos.y = m_pathGrid.GetTerrainHeight(cellPos);
					Vector3 cellSize3 = new Vector3(m_pathGrid.CellSize, 0.1f, m_pathGrid.CellSize);
					Gizmos.DrawCube(cellPos, cellSize3);
				}
			}
		}
	}
	#endregion
}