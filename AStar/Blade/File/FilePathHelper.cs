#region 模块信息
/*----------------------------------------------------------------
// Copyright (C) 2015 北京，SilkRoads
//
// 模块名：FilePathHelper
// 模块描述：文件路径接口
//----------------------------------------------------------------*/
#endregion
using System;
using System.Collections.Generic;
using System.IO;

namespace SilkRoads.Blade.FileAPI
{
	/// <summary>
	/// 文件路径的规范:统一使用/,比如D:/abc/a.txt
	/// 不准使用D:\\abc\\a.txt这种模式
	/// 如果获取的路径的是这种模式,使用本类中的PathNormalize函数,把\\转为/
	/// </summary>
	public static class FilePathHelper
	{
		#region 文件路径处理
		/// <summary>
		/// 获取文件的目录路径
		/// </summary>
		/// <param name="path">路径</param>
		/// <returns>该文件所在的目录</returns>
		public static string GetDirectoryName(string path)
		{
			return Path.GetDirectoryName(path);
		}


		/// <summary>  
		/// 取后缀名  
		/// </summary>  
		/// <param name="path">文件名</param>  
		/// <returns>.gif|.html格式</returns>  
		public static string GetFileExtension(string path)
		{
			return Path.GetExtension(path);
		}

		/// <summary>
		/// 把文件的后缀替换为指定后缀
		/// </summary>
		/// <param name="path">路径</param>
		/// <param name="extension">后缀</param>
		/// <returns>新路径</returns>
		public static string ReplaceFileExtension(string path, string extension)
		{
			return Path.ChangeExtension(path, extension);
		}

		/// <summary>
		/// 路径格式化，把\\转为/,大写转小写
		/// </summary>
		/// <param name="str">路径</param>
		/// <returns>格式化后的路径</returns>
		public static string PathNormalize(this string str)
		{
			return str.Replace("\\", "/");
		}

		/// <summary>
		/// 去掉文件的前缀和后缀，只留下一个文件名
		/// </summary>
		/// <param name="path">路径</param>
		/// <returns>文件名字</returns>
		public static string GetFileNameWithoutExtension(string path)
		{
			return Path.GetFileNameWithoutExtension(path);
		}

		/// <summary>
		/// 获取文件名
		/// </summary>
		/// <param name="path">路径</param>
		/// <returns>文件名字</returns>
		public static string GetFileName(string path)
		{
			return Path.GetFileName(path);
		}
		#endregion
	}
}
