#region 模块信息
/*----------------------------------------------------------------
// Copyright (C) 2015 北京，SilkRoads
//
// 模块名：BitHelper
// 模块描述：位操作类
//----------------------------------------------------------------*/
#endregion
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SilkRoads.Blade.ErrCode;

namespace SilkRoads.Blade.Bit
{
    /// <summary>
    /// 位操作类
    /// </summary>
    public class BitHelper
    {
        /// <summary>
        /// 把指定”位”置为1
        /// </summary>
        /// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
        /// <returns>返回错误码</returns>
        public static int BitSetN(ref ulong data, int nBit)
        {
			if (nBit >= 0 && nBit < (int)sizeof(ulong) * 8) {
				data |= 1uL << nBit;
			}
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为1
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitSetN(ref long data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(long) * 8)
            {
                data |= 1L << nBit;
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为1
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitSetN(ref ushort data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(ushort) * 8)
            {
                data |= (ushort)(1 << nBit);
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为1
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitSetN(ref short data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(short) * 8)
            {
                data |= (short)(1 << nBit);
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为1
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitSetN(ref uint data, int nBit)
        {
			if (nBit >= 0 && nBit < (int)sizeof(uint) * 8)
            {
                data |= 1u << nBit;
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为1
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitSetN(ref int data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(int) * 8)
            {
                data |= 1 << nBit;
            } 
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为1
        /// </summary>
        /// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
        /// <returns>返回错误码</returns>
        public static int BitSetN(ref byte data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(byte) * 8)
            {
                data |= (byte)(1 << nBit);
            }
            else
            {
                return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
            }
            return CErrCode.ERR_CommonSuccess;
        }
        /// <summary>
        /// 把指定”位”置为0
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
        public static int BitResetN(ref ulong data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(ulong) * 8)
            {
                data &= ~(1uL << nBit);
			}
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为0
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitResetN(ref long data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(long) * 8)
            {
                data &= ~(1L << nBit);
			}
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为0
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitResetN(ref ushort data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(ushort) * 8)
            {
                data &= (ushort)(~(1 << nBit));
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为0
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitResetN(ref short data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(short) * 8)
            {
                data &= (short)(~(1 << nBit));
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定”位”置为0
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitResetN(ref uint data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(uint) * 8)
            {
                data &= ~(1u << nBit);
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定int类型的”位”置为0
        /// </summary>
		/// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
		/// <returns>返回错误码</returns>
		public static int BitResetN(ref int data, int nBit)
        {
			if (nBit >= 0 && nBit < (int)sizeof(int) * 8)
            {
                data &= ~(1 << nBit);
            }
			else 
			{
				return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
			}
			return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
        /// 把指定byte类型的”位”置为0
        /// </summary>
        /// <param name="data">要设置的值（引用传递）</param>
        /// <param name="nBit">第几位</param>
        /// <returns>返回错误码</returns>
        public static int BitResetN(ref byte data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(byte) * 8)
            {
                data &= (byte)(~(1 << nBit));
            }
            else
            {
                return CErrCode.ERR_BASE_BIT_PARAMETER_ERROR;
            }
            return CErrCode.ERR_CommonSuccess;
        }

        /// <summary>
		/// 检查某一位，如果是1，返回true,；如果是0，返回false
        /// </summary>
        /// <param name="data">值</param>
        /// <param name="nBit">第几位</param>
        /// <returns>如果Bit小于ulong的字节长度，并且指定位是1，返回true；否则返回false</returns>
        public static bool BitCheck(ulong data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(ulong) * 8)
            {
                data &= (1uL << nBit);
                if (data != 0) 
					return true;
            }
            return false;
        }

        /// <summary>
		/// 检查某一位，如果是1，返回true,；如果是0，返回false
        /// </summary>
        /// <param name="data">值</param>
        /// <param name="nBit">第几位</param>
        /// <returns>如果Bit小于long的字节长度，并且指定位是1，返回true；否则返回false</returns>
		public static bool BitCheck(long data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(long) * 8)
            {
                data &= 1L << nBit;
                if (data != 0) return true;
            }
            return false;
        }

        /// <summary>
		/// 检查某一位，如果是1，返回true,；如果是0，返回false
        /// </summary>
        /// <param name="data">值</param>
        /// <param name="nBit">第几位</param>
        /// <returns>如果Bit小于ushort的字节长度，并且指定位是1，返回true；否则返回false</returns>
		public static bool BitCheck(ushort data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(ushort) * 8)
            {
                data &= (ushort)(1 << nBit);
                if (data != 0) return true;
            }
            return false;
        }

        /// <summary>
		/// 检查某一位，如果是1，返回true,；如果是0，返回false
        /// </summary>
        /// <param name="data">值</param>
        /// <param name="nBit">第几位</param>
        /// <returns>如果Bit小于short的字节长度，并且指定位是1，返回true；否则返回false</returns>
		public static bool BitCheck(short data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(short) * 8)
            {
                data &= (short)(1 << nBit);
                if (data != 0) return true;
            }
            return false;
        }

        /// <summary>
		/// 检查某一位，如果是1，返回true,；如果是0，返回false
        /// </summary>
        /// <param name="data">值</param>
        /// <param name="nBit">第几位</param>
        /// <returns>如果Bit小于uint的字节长度，并且指定位是1，返回true；否则返回false</returns>
		public static bool BitCheck(uint data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(uint) * 8)
            {
                data &= 1u << nBit;
                if (data != 0) return true;
            }
            return false;
        }

        /// <summary>
		/// 检查某一位，如果是1，返回true,；如果是0，返回false
        /// </summary>
        /// <param name="data">值</param>
        /// <param name="nBit">第几位</param>
        /// <returns>如果Bit小于int的字节长度，并且指定位是1，返回true；否则返回false</returns>
		public static bool BitCheck(int data, int nBit)
        {
			if (nBit >= 0 && nBit < (int)sizeof(int) * 8)
            {
                data &= 1 << nBit;
                if (data != 0) return true;


            }
            return false;
        }

        /// <summary>
        /// 检查某一位，如果是1，返回true,；如果是0，返回false
        /// </summary>
        /// <param name="data">值</param>
        /// <param name="nBit">第几位</param>
        /// <returns>如果Bit小于int的字节长度，并且指定位是1，返回true；否则返回false</returns>
        public static bool BitCheck(byte data, int nBit)
        {
            if (nBit >= 0 && nBit < (int)sizeof(byte) * 8)
            {
                data &= (byte)(1 << nBit);
                if (data != 0) return true;


            }
            return false;
        }
    }
}
