#region 模块信息
/*----------------------------------------------------------------
// Copyright (C) 2015 北京，SilkRoads
//
// 模块名：DirFileHelper
// 模块描述：文件相关操作类
//----------------------------------------------------------------*/
#endregion
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SilkRoads.Blade.ErrCode;
//using SilkRoads.Blade.Config;


namespace SilkRoads.Blade.FileAPI
{
	/// <summary>
	/// 文件的基本操作:读文件,写文件
	/// </summary>
	public class FileHelper
	{
		#region 读文件
		/// <summary>
		/// 用来读指定文件
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>
		/// <param name="content">文件内容</param>
		/// <param name="encoding">编码格式,默认格式在SystemSwitchConfig.DefaultEncoding中设置</param>
		/// <returns>错误码</returns>
		public static int LoadFile(string path, out string content, Encoding encoding = null)
		{
			content = string.Empty;
			if (File.Exists(path))
			{
				try
				{
					if (encoding == null)
					{
                        encoding = Encoding.UTF8;
					}
					using (StreamReader sr = new StreamReader(path, encoding))
					{
						content = sr.ReadToEnd();
						return CErrCode.ERR_CommonSuccess;
					}
				}
				catch
				{
					return CErrCode.ERR_ASSET_FILE_RW_ERROR;
				}
			}
			else
			{
				return CErrCode.ERR_ASSET_FILE_NOT_FOUND;
			}
		}

		/// <summary>
		/// 用来读指定文件
		/// </summary>
		/// <param name="path">文件路径(全路带扩展名)</param>
		/// <param name="content">文件内容</param>
		/// <param name="encoding">编码格式,默认格式在SystemSwitchConfig.DefaultEncoding中设置</param>
		/// <returns>错误码</returns>
		public static int LoadByteFile(string path, out byte[] content, Encoding encoding = null)
		{
			content = null;
			try
			{
				if (!File.Exists(path))
				{
					return CErrCode.ERR_ASSET_FILE_NOT_FOUND;
				}
				if (encoding == null)
				{
                    encoding = encoding = Encoding.UTF8;
				}
				using (FileStream fs = File.OpenRead(path))
				{
					content = new byte[fs.Length];
					using (BinaryReader br = new BinaryReader(fs))
					{
						br.Read(content, 0, (int)fs.Length);
					}
				}
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_RW_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}
		#endregion

		#region 写文件
		/// <summary>
		/// 保存文件,如果指定目录而且目录不存在,会自动创建目录
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>
		/// <param name="content">内容</param>
		/// <param name="encoding">编码格式,默认格式在SystemSwitchConfig.DefaultEncoding中设置</param>
		/// <returns>错误码</returns>
		public static int SaveByteFile(string path, byte[] content, Encoding encoding = null)
		{
			try
			{
				int err_id = DirFileHelper.CreateDirIfNotExist(FilePathHelper.GetDirectoryName(path.PathNormalize()));
				if (err_id != CErrCode.ERR_CommonSuccess)
				{
					return err_id;
				}

				if (encoding == null)
				{
                    encoding = Encoding.UTF8;
				}
				using (FileStream fs = new FileStream(path, FileMode.Create))
				{
					using (BinaryWriter sw = new BinaryWriter(fs, encoding))
					{
						//开始写入
						sw.Write(content);
						//清空缓冲区
						sw.Flush();
					}
				}
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_RW_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}

		/// <summary>
		/// 保存文件
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>
		/// <param name="content">内容</param>
		/// <param name="encoding">编码格式,默认格式在SystemSwitchConfig.DefaultEncoding中设置</param>
		/// <returns>错误码</returns>
		public static int SaveFile(string path, string content, Encoding encoding = null)
		{
			try
			{
				int err_id = DirFileHelper.CreateDirIfNotExist(FilePathHelper.GetDirectoryName(path.PathNormalize()));
				if (err_id != CErrCode.ERR_CommonSuccess)
				{
					return err_id;
				}

				if (encoding == null)
				{
                    encoding = Encoding.UTF8;
				}
				using (FileStream fs = new FileStream(path, FileMode.Create))
				{
					using (StreamWriter sw = new StreamWriter(fs, encoding))
					{
						//开始写入
						sw.Write(content);
						//清空缓冲区
						sw.Flush();
						//关闭流
						sw.Close();
					}
					fs.Close();
				}
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_RW_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}
		#endregion

		#region 创建文件
		/// <summary>
		/// 创建文件 
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>
		/// <returns>错误码</returns>
		public static int CreateFile(string path)
		{
			try
			{
				if (string.IsNullOrEmpty(path))
				{
					return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
				}
				if (!File.Exists(path))
				{
					FileStream fs = File.Create(path);
					fs.Close();
				}
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_RW_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}
		#endregion

		#region 追加文件
		/// <summary>
		/// 追加文件
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>
		/// <param name="content">内容</param>
		/// <param name="encoding">编码格式,默认格式在SystemSwitchConfig.DefaultEncoding中设置</param>
		/// <returns>错误码</returns>
		public static int AppendFile(string path, string content, Encoding encoding = null)
		{
			if (string.IsNullOrEmpty(path))
			{
				return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
			}
			if (encoding == null)
			{
                encoding = Encoding.UTF8;
			}
			try
			{
				using (StreamWriter sw = new StreamWriter(path, true, encoding))
				{
					sw.Write(content);
					sw.Flush();
					sw.Close();
				}
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_RW_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}
		#endregion

		#region 复制文件
		/// <summary>
		/// 拷贝文件
		/// </summary>
		/// <param name="sourceFilePath">原始文件路径</param>
		/// <param name="descFilePath">新文件路径</param>
		/// <param name="overwrite">overwrite是否覆盖,默认为true</param>
		/// <returns>错误码</returns>
		public static int CopyFile(string sourceFilePath, string descFilePath, bool overwrite = true)
		{
			if (string.IsNullOrEmpty(sourceFilePath) || string.IsNullOrEmpty(descFilePath))
			{
				return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
			}
			try
			{
				if (!File.Exists(sourceFilePath))
				{
					return CErrCode.ERR_ASSET_FILE_NOT_FOUND;
				}

				int err_id = DirFileHelper.CreateDirIfNotExist(FilePathHelper.GetDirectoryName(descFilePath.PathNormalize()));
				if (err_id != CErrCode.ERR_CommonSuccess)
				{
					return err_id;
				}

				File.Copy(sourceFilePath, descFilePath, overwrite);
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_COPY_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}
		#endregion

		#region 剪切文件
		/// <summary>
		/// 剪切文件
		/// </summary>
		/// <param name="sourceFilePath">需要移动的源文件的绝对路径</param>
		/// <param name="descFilePath">移动到的文件夹的绝对路径</param>
		/// <returns>错误码</returns>
		public static int MoveFile(string sourceFilePath, string descFilePath)
		{
			if (string.IsNullOrEmpty(sourceFilePath) || string.IsNullOrEmpty(descFilePath))
			{
				return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
			}
			try
			{
				if (!File.Exists(sourceFilePath))
				{
					return CErrCode.ERR_ASSET_FILE_NOT_FOUND;
				}

				int err_id = DirFileHelper.CreateDirIfNotExist(FilePathHelper.GetDirectoryName(descFilePath.PathNormalize()));
				if (err_id != CErrCode.ERR_CommonSuccess)
				{
					return err_id;
				}

				//如果目标中存在同名文件,则删除
				if (File.Exists(descFilePath))
				{
					int resultCode = FileHelper.DeleteFile(descFilePath);
					if (resultCode != CErrCode.ERR_CommonSuccess)
					{
						return resultCode;
					}
				}
				//将文件移动到指定文件夹
				File.Move(sourceFilePath, descFilePath);
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_COPY_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}
		#endregion

		#region 删除文件
		/// <summary>
		/// 删除文件
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>
		/// <returns>错误码</returns>
		public static int DeleteFile(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
			}
			try
			{
				File.Delete(path);
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_DELETE_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
		}
		#endregion

		#region 获取文本文件的行数
		/// <summary>
		/// 获取文本文件的行数
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>    
        /// /// <param name="linecount">行数</param>   
		/// <returns>文本文件的行数</returns>
		public static int GetLineCount(string path, out int linecount)
		{
			linecount = 0;
			if (string.IsNullOrEmpty(path))
			{
				return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
			}
			try
			{
				using (StreamReader sr = new StreamReader(path))
				{
					while (sr.Peek() > -1)
					{
						sr.ReadLine();
						linecount++;
					}
				}
				return CErrCode.ERR_CommonSuccess;
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_RW_ERROR;
			}
		}
		#endregion

		#region 获取一个文件的长度
		/// <summary>
		/// 获取一个文件的长度,单位为Byte
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>   
        /// <param name="fileSize">文件大小</param>   
		/// <returns>文件的长度</returns>
		public static int GetFileSize(string path, out int fileSize)
		{
			fileSize = 0;
			try
			{
				using (FileStream fs = new FileStream(path, FileMode.Open))
				{
					fileSize = (int)fs.Length;
				}
				return CErrCode.ERR_CommonSuccess;
			}
			catch
			{
				return CErrCode.ERR_ASSET_FILE_RW_ERROR;
			}
		}
		#endregion

		#region 清空文件内容
		/// <summary>
		/// 清空文件内容
		/// </summary>
		/// <param name="path">文件路径(全路径带扩展名)</param>
		/// <returns>错误码</returns>
		public static int ClearFile(string path)
		{
			int err_id = DeleteFile(path);
			if (err_id != CErrCode.ERR_CommonSuccess)
			{
				return err_id;
			}
			//重新创建该文件
			return CreateFile(path);
		}
		#endregion
	}
}
