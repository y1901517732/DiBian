#region 模块信息
/*----------------------------------------------------------------
// Copyright (C) 2015 北京，SilkRoads
//
// 模块名：DirFileHelper
// 模块描述：文件目录相关操作类
//----------------------------------------------------------------*/
#endregion
//using UnityEngine;
using System.Collections;
using System.IO;
using System;
using SilkRoads.Blade.ErrCode;

namespace SilkRoads.Blade.FileAPI
{
    /// <summary>
    /// 文件夹的基本操作
    /// </summary>
    public class DirFileHelper
    {
        #region 创建文件夹
        /// <summary>
        /// 创建文件夹
        /// </summary>
        /// <param name="directoryPath">要创建的文件夹路径包括文件夹名</param>
        /// <returns>错误码</returns>
        public static int CreateDirIfNotExist(string directoryPath)
        {
            if (string.IsNullOrEmpty(directoryPath))
            {
                return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
            }
            if (!Directory.Exists(directoryPath))
            {
                try
                {
                    Directory.CreateDirectory(directoryPath);
                }
                catch
                {
                    return CErrCode.ERR_ASSET_FILE_RW_ERROR;
                }
            }
            return CErrCode.ERR_CommonSuccess;
        }
        #endregion

        #region 检测指定文件夹是否为空
        /// <summary>
        /// 检测指定文件夹是否为空
        /// </summary>
        /// <param name="directoryPath">指定文件夹的绝对路径</param>       
        /// <returns>错误码</returns>
        public static int IsEmptyDirectory(string directoryPath)
        {
            string[] fileNames = null;
			int err_id = GetFileNames(directoryPath, out fileNames);
			if (err_id != CErrCode.ERR_CommonSuccess)
            {
				return err_id;
            }
            else
            {
                if (fileNames != null && fileNames.Length > 0)
                {
                    return CErrCode.ERR_ASSET_FOLDER_NOTEMPTY;
                }
            }

            string[] directoryNames = null;
			err_id = GetDirectories(directoryPath, out directoryNames);
			if (err_id != CErrCode.ERR_CommonSuccess)
            {
				return err_id;
            }
            else
            {
                if (directoryNames != null && directoryNames.Length > 0)
                {
                    return CErrCode.ERR_ASSET_FOLDER_NOTEMPTY;
                }
            }
            return CErrCode.ERR_CommonSuccess;
        }
        #endregion

        #region 检测指定文件夹中搜索指定模式的文件
        /// <summary>
        /// 检测指定文件夹中搜索指定模式的文件
        /// </summary>
        /// <param name="directoryPath">指定文件夹的绝对路径</param>
        /// <param name="searchPattern">模式字符串，"*"代表0或N个字符，"?"代表1个字符。
        /// 范例："Log*.xml"表示搜索所有以Log开头的Xml文件。</param> 
        /// <param name="isSearchChild">是否搜索子文件夹,默认为false</param>
        /// <returns>如果包含返回true</returns>
        public static int Contains(string directoryPath, string searchPattern, bool isSearchChild=false)
        {
            string[] fileNames = null;
			int err_id = GetFileNames(directoryPath, searchPattern, isSearchChild, out fileNames);
			if (err_id != CErrCode.ERR_CommonSuccess)
            {
				return err_id;
            }
            else
            {
                //判断指定文件是否存在
                if (fileNames == null || fileNames.Length == 0)
                {
                    return CErrCode.ERR_BASE_FILE_NO_EXIST_ERROR;
                }
                else
                {
                    return CErrCode.ERR_CommonSuccess;
                }
            }
        }
        #endregion

        #region 删除文件夹
        /// <summary>
        /// 删除文件夹
        /// </summary>
        /// <param name="directoryPath">要删除的文件夹路径</param>
        /// <param name="recursive">默认为true;如果为true,删除文件夹及目录下的子文件夹;如果为false,只删除本级目录</param>
        /// <returns>错误码</returns>
        public static int DeleteDir(string directoryPath, bool recursive = true)
        {
            if (string.IsNullOrEmpty(directoryPath))
            {
                return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
            }

            if (Directory.Exists(directoryPath))
            {
                try
                {
                    Directory.Delete(directoryPath, recursive);
                }
                catch
                {
                    return CErrCode.ERR_ASSET_FILE_RW_ERROR;
                }
                return CErrCode.ERR_CommonSuccess;
            }
            else
            {
                return CErrCode.ERR_ASSET_FOLDER_NOTEXIST;
            }
        }
        #endregion

        #region 复制文件夹
        /// <summary>
        /// 复制文件夹(递归)
        /// </summary>
        /// <param name="scrDirectoryPath">源文件夹路径</param>
        /// <param name="desDirectoryPath">目标文件夹路径</param>
        /// <returns>错误码</returns>
        public static int CopyFolder(string scrDirectoryPath, string desDirectoryPath)
        {
            int creatDirCode = CreateDirIfNotExist(desDirectoryPath);
            if (creatDirCode != CErrCode.ERR_CommonSuccess)
            {
                return creatDirCode;
            }
            if (!Directory.Exists(scrDirectoryPath))
            {
                return CErrCode.ERR_ASSET_FOLDER_NOTEXIST;
            }
            string[] directories = Directory.GetDirectories(scrDirectoryPath);
            if (directories != null && directories.Length > 0)
            {
                for (int i = 0; i < directories.Length; i++)
                {
                    CopyFolder(directories[i], desDirectoryPath + directories[i].Substring(directories[i].LastIndexOf("\\")));
                }
            }
            string[] files = Directory.GetFiles(scrDirectoryPath);
            try
            {
                if (files != null && files.Length > 0)
                {
                    for (int i = 0; i < files.Length; i++)
                    {
                        File.Copy(files[i], desDirectoryPath + files[i].Substring(files[i].LastIndexOf("\\")), true);
                    }
                }
            }
            catch
            {
                return CErrCode.ERR_ASSET_FILE_COPY_ERROR;
            }
            return CErrCode.ERR_CommonSuccess;
        }
        #endregion

        #region 获取指定文件夹中的文件列表
        /// <summary>
        /// 获取指定文件夹中所有文件列表
        /// </summary>
        /// <param name="directoryPath">指定文件夹的绝对路径</param>      
        /// <param name="fileList">文件列表</param>
        /// <returns>错误码</returns>
        public static int GetFileNames(string directoryPath, out string[] fileList)
        {
            fileList = null;
            if (string.IsNullOrEmpty(directoryPath))
            {
                return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
            }
            //如果文件夹不存在，则抛出异常
            if (!Directory.Exists(directoryPath))
            {
                return CErrCode.ERR_ASSET_FOLDER_NOTEXIST;
            }
            try
            {
                //获取文件列表
                fileList = Directory.GetFiles(directoryPath);
            }
            catch
            {
                return CErrCode.ERR_ASSET_FILE_RW_ERROR;
            }
            return CErrCode.ERR_CommonSuccess;
        }
        #endregion

		#region  在指定文件夹中搜索与指定类型匹配的文件
		/// <summary>
		/// 获取指定文件夹及子文件夹中所有文件列表
		/// </summary>
		/// <param name="directoryPath">指定文件夹的绝对路径</param>
		/// <param name="searchPattern">模式字符串，"*"代表0或N个字符，"?"代表1个字符。
		/// 范例："Log*.xml"表示搜索所有以Log开头的Xml文件。</param>
		/// <param name="isSearchChild">是否搜索子文件夹</param>
        /// <param name="fileList">文件列表</param>
		/// <returns>错误码</returns>
		public static int GetFileNames(string directoryPath, string searchPattern, bool isSearchChild, out string[] fileList)
		{
			fileList = null;
			if (string.IsNullOrEmpty(directoryPath))
			{
				return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
			}
			//如果文件夹不存在，则抛出异常
			if (!Directory.Exists(directoryPath))
			{
				return CErrCode.ERR_ASSET_FOLDER_NOTEXIST;
			}
            try
            {
                if (isSearchChild)
                {
                    fileList = Directory.GetFiles(directoryPath, searchPattern, SearchOption.AllDirectories);
                    return CErrCode.ERR_CommonSuccess;
                }
                else
                {
                    fileList = Directory.GetFiles(directoryPath, searchPattern, SearchOption.TopDirectoryOnly);
                    return CErrCode.ERR_CommonSuccess;
                }
            }
            catch
            {
                return CErrCode.ERR_ASSET_PATH_RW_ERROR;
            }
		}
		#endregion

        #region 获取指定文件夹中所有文件夹列表,若要搜索嵌套的文件夹列表,请使用重载方法.
        /// <summary>
        /// 获取指定文件夹中所有子文件夹列表,若要搜索嵌套的子文件夹列表,请使用重载方法.
        /// </summary>
        /// <param name="directoryPath">指定文件夹的绝对路径</param>  
        /// <param name="dirList">子文件夹列表</param>
        /// <returns>错误码</returns>
        public static int GetDirectories(string directoryPath, out string[] dirList)
        {
            dirList = null;
            if (string.IsNullOrEmpty(directoryPath))
            {
                return CErrCode.ERR_ASSET_FILE_ARGUMENT_ERROR;
            }
            if (!Directory.Exists(directoryPath))
            {
                return CErrCode.ERR_ASSET_FOLDER_NOTEXIST;
            }
            try
            {
                dirList = Directory.GetDirectories(directoryPath);
            }
            catch
            {
                return CErrCode.ERR_ASSET_FILE_RW_ERROR;
            }
            return CErrCode.ERR_CommonSuccess;
        }
        #endregion

        #region 在指定文件夹中搜索与指定类型匹配的文件夹
        /// <summary>
        /// 获取指定文件夹及子文件夹中所有子文件夹列表
        /// </summary>
        /// <param name="directoryPath">指定文件夹的绝对路径</param>
        /// <param name="searchPattern">模式字符串，"*"代表0或N个字符，"?"代表1个字符。
        /// 范例："Log*.xml"表示搜索所有以Log开头的Xml文件。</param>
        /// <param name="isSearchChild">是否搜索子文件夹</param>
        /// <param name="fileList">子文件夹列表</param>
        /// <returns>错误码</returns>
        public static int GetDirectories(string directoryPath, string searchPattern, bool isSearchChild, out string[] fileList)
        {
            fileList = null;
            try
            {
                if (isSearchChild)
                {
                    fileList = Directory.GetDirectories(directoryPath, searchPattern, SearchOption.AllDirectories);
                }
                else
                {
                    fileList = Directory.GetDirectories(directoryPath, searchPattern, SearchOption.TopDirectoryOnly);
                }
            }
            catch
            {
                return CErrCode.ERR_ASSET_PATH_RW_ERROR;
            }
            
            return CErrCode.ERR_CommonSuccess;
        }
        #endregion

        
    }
}
