#region Copyright
// ******************************************************************************************
//
// 							SimplePath, Copyright
//
// ******************************************************************************************
#endregion

using UnityEngine;
using System.Collections;
using SimpleAI.Navigation;
using System;
using System.IO;

//#if (!UNITY_IPHONE && !UNITY_ANDROID)

/// <summary>
/// This component allows you to add a heightmap to your terrain, using a Unity Terrain object. With this, the
/// agents can navigate across uneven terrain. Keep in mind that the Unity Terrain object does not work with Android
/// or iOS. If you want to create your own heightmap for either of those platforms, then you should create your own component
/// similar to this.
/// </summary>
public class HeightmapComponent_UnityTerrain : MonoBehaviour, IHeightmap 
{
	#region Unity Editor Fields
	public Terrain m_terrain;
	#endregion
	public static HeightmapComponent_UnityTerrain instance = null;
	#region MonoBehaviour Functions
	// Use this for initialization
	void Start () 
	{
	
	}
	
	public void Awake()
	{
		instance = this;
	}
	// Update is called once per frame
	void Update () 
	{
	
	}
	#endregion
	
	#region IHeightmap Implementation
	// 最简单的计算高度算法。直接取整数坐标点在高度图里面取;
	public float SampleHeight(Vector3 position)
	{
		//return m_terrain.SampleHeight(position);	
		int x = (int)position.x;
		int y = (int)position.z;
		if (x >= m_heightSize || y >= m_heightSize)
		{
			return 0.0f;
		}
		float h = (float)m_heightData[x, y];
		return h;
	}
	#endregion

	public void LoadHeightData(byte[] heightData)
	{
		if (null == heightData || heightData.Length < 2)
		{
			return;
		}
		m_heightSize = (heightData[1] << 8);
		m_heightSize = (m_heightSize | heightData[0]);

		m_heightData = new UInt16[m_heightSize, m_heightSize];

		for (int i = 0; i < m_heightSize; i++ )
		{
			for (int j = 0; j < m_heightSize; j++ )
			{
				Int32 pos = (i * m_heightSize + j)*2 + 2;
				UInt16 h = (UInt16)(heightData[pos + 1] << 8);
				h = (UInt16)(h | heightData[pos]);
				m_heightData[i, j] = h;
				//m_heightData[i, j] = (UInt16)(heightData[pos + 1] << 8);
				//m_heightData[i, j] = (UInt16)(m_heightData[i, j] | heightData[pos]);
			}
		}
	}

	private UInt16[,] m_heightData = null;
	private int m_heightSize = 0;
}

//#endif
