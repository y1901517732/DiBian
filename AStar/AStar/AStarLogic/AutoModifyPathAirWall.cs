using UnityEngine;
using System.Collections;
using SilkRoads.Blade.Bit;
using SimpleAI.Planning;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class AutoModifyPathAirWall {
#if UNITY_EDITOR
    [MenuItem("SilkRoads/Map Editor/ModifyPathAirWall")]
#endif
    static void ModifyPathAirWall()
	{
		if (!AStarMapPathShow.GetInstance.IsHaveDate) 
		{
			GameLog.Error ("没有数据!!!");
			return;
		}
		SimpleWorld.E_LayerType blockLayer = AStarMapPathShow.GetInstance.m_BlockLayer;
        SimpleWorld simpleWorld = SimpleWorld.Instance;
		for (int i = 0; i < simpleWorld.GetNumberOfSide_wide(); i++)
		{
			for (int j = 0; j < simpleWorld.GetNumberOfSide_hight(); j++)
			{
				PathNode.eBlockType blockType = AStarMapPathShow.GetInstance.GetLayerBlock(i, j, blockLayer);
				if (blockType == PathNode.eBlockType.kBlock || blockType == PathNode.eBlockType.kAirWall)
				{
					continue;
				}
				Vector3 pos = new Vector3(j + 0.5f, 0, i + 0.5f);
				if (simpleWorld.GetBlockNeighbors(simpleWorld.GetIndexByPos(pos)))
				{
                    BitHelper.BitResetN(ref SimpleWorld.Instance.GetSolidList()[i, j], (int)blockLayer);
                    BitHelper.BitSetN(ref SimpleWorld.Instance.GetSolidList()[i, j], (int)SimpleWorld.E_LayerType.e_airwall);
				}

			}
		}
	}
}
