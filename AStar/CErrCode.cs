//********************************************************************
//  文件名    :  CErrCode.cs
//  作者      :  jiabin
//  创建时间  :	 2015.04.03
//  文件描述  :  用于定义错误码。
//*********************************************************************

//约定：
//< 0	表示错误码。
//= 0	表示正确码。
//
//代码段分类如下：
//+---------------------+----------------------------------+	
//|	数值范围				|		操作代码类别			       |
//+---------------------+----------------------------------+	 
//|	0				 	|		正确码				  	   |
//|	-10000～-1			|		平台错误码		       	   |
//|	-10001～-19999		|		通用模块错误码		       |
//|	-20000～ -49999	 	|		模块错误码	               |
//+--------------------------------------------------------+
//
//
//
//代码逻辑错误按照模块划分：
//+---------------------------+---------------+-------------+
//|功能						  |开始号段		    |结束号段	|
//+---------------------------+---------------+-------------+
//|Activity(活动) 			  |-20000			|-20099		|
//|AI（AI以及寻路）			  |-20100			|-20299		|
//|Animation（动作）		  	  |-20300			|-10399		|
//|Character（角色）		      |-20400			|-10599		|
//|chat（聊天）				  |-20600			|-10699		|
//|effect（特效）			  |-20700			|-10799		|
//|Guidance（引导）			  |-20800			|-10999		|
//|International（国际化）	  |-21000			|-11099		|
//|Log（日志）				  |-21100			|-11199		|
//|Login（登录）			      |-21200			|-11299		|
//|Mail（邮件）		  		  |-21300			|-11399		|
//|Relation(玩家关系)		  |-21400			|-11499		|
//|ResourceHolder（资源持有）   |-21500			|-11599		|
//|Reward（掉落，奖励）		  |-21600			|-11699		|
//|Skill（技能）			      |-21700			|-11799		|
//|StateMachine（状态机）	      |-21800			|-11899		|
//|Story（剧情）			      |-21900			|-11999		|
//|Task（任务）				  |-22000			|-12199		|
//|Trade（交易）			      |-22200			|-12299		|
//|UI（UI）					  |-22300			|-22499		|
//|Version（版本更新）		  |-22500			|-22599		|
//|DataManager（数据管理）	  |-22600			|-22699		|
//|Net（网络通信）		      |-22700			|-22899		|
//|Resource（资源加载）		  |-22900			|-22999		|
//|Control（角色控制）		  |-23000			|-23099		|
//|Scene(场景) 				  |-23100			|-23199		|
//|Zip(场景) 				  |-23200			|-23299		|
//+---------------------------+---------------+-------------+

namespace SilkRoads.Blade.ErrCode
{
    /// <summary>
    /// 用于定义错误码
    /// </summary>
    public class CErrCode
    {
        /// <summary>
        /// 正确
        /// </summary>
        public const int ERR_CommonSuccess = 0;            //正确	

        //通用模块-10001 ~ -15000
        //+--------------------------+-------------------+--------------------+
        /// <summary>
        /// 系统内部错误
        /// </summary>
        public const int ERR_SYS_ERROR = -10001;	//系统内部错误。
        /// <summary>
        /// 内存失败或内存不足
        /// </summary>
        public const int ERR_SYS_NOT_ENOUGH_MEMORY = -10002;	//内存失败或内存不足。
        /// <summary>
        /// 系统超时。
        /// </summary>
        public const int ERR_SYS_TIMEOUT = -10003;	//系统超时。
        /// <summary>
        /// 线程错误。
        /// </summary>
        public const int ERR_SYS_THREAD_ERROR = -10004;	//线程错误。
        /// <summary>
        /// 协程错误
        /// </summary>
        public const int ERR_SYS_COROUTINE_ERROR = -10005;	//协程错误。
        /// <summary>
        /// 字符有误
        /// </summary>
        public const int ERR_SYS_TXT_ERROR = -10006;	//字符有误。
        /// <summary>
        /// 字符长度错误
        /// </summary>
        public const int ERR_SYS_TXT_LENGTH_ERROR = -10007;	//字符长度错误。
        /// <summary>
        /// 字符长度过短
        /// </summary>
        public const int ERR_SYS_TXT_LENGTH_TOO_SHORT = -10008;	//字符长度过短。
        /// <summary>
        /// 字符长度过长
        /// </summary>
        public const int ERR_SYS_TXT_LENGTH_TOO_LONG = -10009;	//字符长度过长。
        /// <summary>
        /// 包含不被允许使用的字符
        /// </summary>
        public const int ERR_SYS_TXT_LENGTH_INVALID_CHAR = -10010;	//包含不被允许使用的字符。
        /// <summary>
        /// 字符串是空的
        /// </summary>
        public const int ERR_SYS_TXT_IS_EMPTY = -10011;	//字符串是空的。
        /// <summary>
        /// 模块错误
        /// </summary>
        public const int ERR_SYS_MODULE_ERROR = -10012;	//模块错误。
        /// <summary>
        /// 模块不存在或者未加载
        /// </summary>
        public const int ERR_SYS_MODULE_NOT_FOUND = -10013;	//模块不存在或者未加载。
       
        //+--------------------------+-------------------+--------------------+

        //基础模块-15001 ~ -19999
        //+--------------------------+-------------------+--------------------+
        /// <summary>
        /// 位操作参数错误
        /// </summary>
		public const int ERR_BASE_BIT_PARAMETER_ERROR = -15001;					//位操作参数错误;
        /// <summary>
        /// 参数错误
        /// </summary>
		public const int ERR_BASE_DES_PARAMETER_ERROR = -15002;					//DES参数错误;
        /// <summary>
        /// 参数错误
        /// </summary>
		public const int ERR_BASE_RSA_PARAMETER_ERROR = -15003;					//RSA参数错误;
        /// <summary>
        /// 事件列表的类型不存在
        /// </summary>
		public const int ERR_BASE_EVENTDISPATCHER_NO_EXIST_ERROR = -15004;		//事件列表的类型不存在;
        /// <summary>
        /// DES产生秘钥错误
        /// </summary>
		public const int ERR_BASE_DES_GENERATEKEY_ERROR = -15005;				//DES产生秘钥错误;
        /// <summary>
        /// RSA产生秘钥错误
        /// </summary>
		public const int ERR_BASE_RSA_GENERATEKEY_ERROR = -15006;				//RSA产生秘钥错误;
        /// <summary>
        /// 字符转换加密参数错误
        /// </summary>
		public const int ERR_BASE_TYPECOVER_STRING_PARAMETER_ERROR = -15007;	//字符转换加密参数错误;
        /// <summary>
        /// BytesToInt32参数长度错误
        /// </summary>
		public const int ERR_BASE_TYPECOVER_LENGTH_ERROR = -15008;				//BytesToInt32参数长度错误;
        /// <summary>
        /// 类型转换错误
        /// </summary>
		public const int ERR_BASE_TYPE_CHANGE_ERROR = -15009;					//类型转换错误。
        /// <summary>
        /// 类型转换参数错误
        /// </summary>
		public const int ERR_BASE_TYPE_CHANGE_PARAMETER_ERROR = -15010;			//类型转换参数错误
        /// <summary>
        /// 类型转换异常错误
        /// </summary>
		public const int ERR_BASE_TYPE_CHANGE_EXCEPTION_ERROR = -15011;			//类型转换异常错误
        /// <summary>
        /// ReplaceFirst 原串参数错误
        /// </summary>
		public const int ERR_BASE_STRING_INPUT_ERROR = -15012;					//ReplaceFirst 原串参数错误;
        /// <summary>
        /// ReplaceFirst 替换串参数错误
        /// </summary>
		public const int ERR_BASE_STRING_OLDVALUE_ERROR = -15013;				//ReplaceFirst 替换串参数错误;
        /// <summary>
        /// ReplaceFirst 替换串长度大于原串
        /// </summary>
		public const int ERR_BASE_STRING_OLDVALUE_LENGTH_ERROR = -15014;		//ReplaceFirst 替换串长度大于原串;
        /// <summary>
        /// ReplaceFirst 替换串没有匹配到
        /// </summary>
		public const int ERR_BASE_STRING_NOTMATCH_ERROR = -15015;				//ReplaceFirst 替换串没有匹配到;
        /// <summary>
        /// 字符串处理函数的参数错误
        /// </summary>
		public const int ERR_BASE_STRING_PARAMETER_ERROR = -15016;				//字符串处理函数的参数错误
        /// <summary>
        /// 字符串长度和样式不匹配
        /// </summary>
		public const int ERR_BASE_STRING_STYLE_ERROR = -15017;					//字符串长度和样式不匹配
        /// <summary>
        /// 字符串处理函数的参数错误
        /// </summary>
		public const int ERR_BASE_STRING_PARAMETER_LENGTH_ERROR = -15018;		//字符串处理函数的参数错误
        /// <summary>
        /// 日期格式化函数的参数错误
        /// </summary>
		public const int ERR_BASE_TIMEDATE_PARAMETER_ERROR = -15019;			//日期格式化函数的参数错误
        /// <summary>
        /// 返回时间差异常
        /// </summary>
		public const int ERR_BASE_TIMEDATE_DATEDIFF_EXCEPTION = -15020;			// 返回时间差异常
        /// <summary>
        /// 时间差异常
        /// </summary>
		public const int ERR_BASE_TIMEDATE_EXCEPTION	= -15021;				// 时间差异常
        /// <summary>
        /// 计算目录MD5码参数错误
        /// </summary>
		public const int ERR_BASE_MD5_DIRECTORY_PARAMETER_ERROR	= -15022;		//计算目录MD5码参数错误
        /// <summary>
        /// 监听PB消息委托id重复注册
        /// </summary>
		public const int ERR_BASE_PB_REGISTER_REPEAT = -15023;                  //监听PB消息委托id重复注册
        /// <summary>
        /// 监听PB消息委托为NULL
        /// </summary>
		public const int ERR_BASE_PB_REGISTER_NULL = -15024;                    //监听PB消息委托为NULL
        /// <summary>
        /// 监听PB消息委托没有注册
        /// </summary>
		public const int ERR_BASE_PB_REGISTER_NOTFOUND = -15025;                //监听PB消息委托没有注册
        /// <summary>
        /// 序列化PB消息失败
        /// </summary>
		public const int ERR_BASE_PB_SERIAL_ERROR = -15026;                     //序列化PB消息失败
        /// <summary>
        /// 该链接正在连接中
        /// </summary>
        public const int ERR_BASE_NET_HTTP_URIREPEAT = -15027;                  //该链接正在连接中
        /// <summary>
        /// Url为null
        /// </summary>
        public const int ERR_BASE_NET_HTTP_URIISNULL = -15028;                  //Url为null
        /// <summary>
        /// GET异步请求异常
        /// </summary>
        public const int ERR_BASE_NET_HTTP_GETEXCEPTION = -15029;               //GET异步请求异常
        /// <summary>
        /// POST异步请求异常
        /// </summary>
        public const int ERR_BASE_NET_HTTP_POSTEXCEPTION = -15030;              //POST异步请求异常
        /// <summary>
        /// POST获取RequestStream出错
        /// </summary>
        public const int ERR_BASE_NET_HTTP_POSTSTREAMERROR = -15031;            //POST获取RequestStream出错
        /// <summary>
        /// Socket已经连接
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_ISCONNECTED = -15032;              //Socket已经连接
        /// <summary>
        /// Socket连接异常
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_CONNEXCEPTION = -15033;            //Socket连接异常
        /// <summary>
        /// Socket断开连接
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_DISCONNECT = -15034;               //Socket断开连接
        /// <summary>
        /// Socket发送消息异常
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_SENDEXCEPTION = -15035;            //Socket发送消息异常
        /// <summary>
        /// Socket接收消息异常
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_RECVEXCEPTION = -15036;            //Socket接收消息异常
        /// <summary>
        /// 消息头长度不够
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_MSGNOTENOUGHT = -15037;            //消息头长度不够
        /// <summary>
        /// 消息解析长度不够
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_MSGDECODEERR = -15038;             //消息解析长度不够
        /// <summary>
        /// 网络状态错误
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_NETSTATEERR = -15039;              //网络状态错误
        /// <summary>
        /// 没有创建TCPClient
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_NOCREATECLIENT = -15040;           //没有创建TCPClient
        /// <summary>
        /// 接收队列中无数据
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_RECVQUEUENULL = -15041;            //接收队列中无数据
        /// <summary>
        /// 临时接收队列中无数据
        /// </summary>
		public const int ERR_BASE_NET_SOCKET_TMPRECVQUEUENULL = -15042;         //临时接收队列中无数据 

        //International（国际化）	
        //+--------------------------+-------------------+--------------------+
        /// <summary>
        /// 国际化部分错误
        /// </summary>
        public const int ERR_INTERNATIONAL_ERROR = -21000;	//国际化部分错误
        //+--------------------------+-------------------+--------------------+

        //Log（日志）				
        //+--------------------------+-------------------+--------------------+
        /// <summary>
        /// 日志部分错误
        /// </summary>
        public const int ERR_LOG_ERROR = -21100;	//日志部分错误

        /// <summary>
        /// 日志部分没有匹配的类型
        /// </summary>
        public const int ERR_LOG_TYPE_ERROR = -21101;   //日志部分没有匹配的类型		
        //+--------------------------+-------------------+--------------------+


        //Version（版本更新）		
        //+--------------------------+-------------------+--------------------+
        /// <summary>
        /// 版本部分错误
        /// </summary>
        public const int ERR_VERSION_ERROR = -22500;	//版本部分错误。

        /// <summary>
        /// 版本已过期
        /// </summary>
        public const int ERR_VERSION_VERSION_EXPIRED = -22502;	//版本已过期
        //+--------------------------+-------------------+--------------------+

        //DataManager（数据管理）	
        //+--------------------------+-------------------+--------------------+
        /// <summary>
        /// 数据管理部分错误
        /// </summary>
        public const int ERR_DATA_MANAGER_ERROR = -22600;	//数据管理部分错误。
        //+--------------------------+-------------------+--------------------+

        //Net（网络通信）			
        //+--------------------------+-------------------+--------------------+
        /// <summary>
        /// 网络通信部分错误
        /// </summary>
        public const int ERR_NET_ERROR = -22700;	//网络通信部分错误。
        /// <summary>
        /// 网络连接错误
        /// </summary>
        public const int ERR_NET_CONNECTION_ERROR = -22701;	//网络连接错误。
        /// <summary>
        /// 网络超时
        /// </summary>
        public const int ERR_NET_TIMEOUT = -22702;	//网络超时。
        /// <summary>
        /// IP地址错误
        /// </summary>
        public const int ERR_NET_IP_ERROR = -22703;	//IP地址错误。
        /// <summary>
        /// 绑定IP地址时错误
        /// </summary>
        public const int ERR_NET_IP_BIND_ERROR = -22704;	//绑定IP地址时错误。
        /// <summary>
        /// 服务启动错误
        /// </summary>
        public const int ERR_NET_SERVER_START_ERROR = -22705;	//服务启动错误。
        /// <summary>
        /// 接收数据失败
        /// </summary>
        public const int ERR_NET_RECV_DATA_ERROR = -22706;	//接收数据失败。
        /// <summary>
        /// 接收发送失败
        /// </summary>
        public const int ERR_NET_SEND_DATA_ERROR = -22707;	//接收发送失败。
        /// <summary>
        /// 超过最大连接数
        /// </summary>
        public const int ERR_NET_TOO_MANY_CONNECTION = -22708;	//超过最大连接数。
        /// <summary>
        /// 缓存不足
        /// </summary>
        public const int ERR_NET_NOT_ENOUGH_BUFFER = -22709;	//缓存不足。
        /// <summary>
        /// 网络已断开
        /// </summary>
        public const int ERR_NET_CLOSED = -22711;	//网络已断开。
        /// <summary>
        /// 网络不可用
        /// </summary>
        public const int ERR_NET_INVALID = -22712;	//网络不可用
        /// <summary>
        /// 协议未知错误
        /// </summary>
        public const int ERR_NET_PDU_ERROR = -22713;	//协议未知错误。
        /// <summary>
        /// 协议包长度错误
        /// </summary>
        public const int ERR_NET_PDU_LENGTH_ERROR = -22714;	//协议包长度错误。
        /// <summary>
        /// 协议包解析时发生解析错误
        /// </summary>
        public const int ERR_NET_PDU_PARSEC_ERROR = -22715;	//协议包解析时发生解析错误。
        /// <summary>
        /// 协议包校验错误
        /// </summary>
        public const int ERR_NET_PDU_CHECKSUM_ERROR = -22716;	//协议包校验错误。
        /// <summary>
        /// 无效的协议号
        /// </summary>
        public const int ERR_NET_PDU_INVALID_PROTOCOL = -22717;	//无效的协议号。
        /// <summary>
        /// 协议包接收超时
        /// </summary>
        public const int ERR_NET_PDU_TIMEC_OUT = -22718;	//协议包接收超时。
        /// <summary>
        /// 协议字段错误
        /// </summary>
        public const int ERR_NET_PDU_INVALID_FIELD = -22709;	//协议字段错误。
        /// <summary>
        /// 未知版本或非法版本的协议
        /// </summary>
        public const int ERR_NET_PDU_UNKNOWN_VERSION = -22720;	//未知版本或非法版本的协议。
        //+--------------------------+-------------------+--------------------+

        //Resource（资源加载）		
        //+------------------------------+-------------------+--------------------+
        /// <summary>
        /// 资源错误
        /// </summary>
        public const int ERR_ASSET_ERROR = -22900;	//资源错误。
        /// <summary>
        /// 文件未找到
        /// </summary>
        public const int ERR_ASSET_FILE_NOT_FOUND = -22901;	//文件未找到。
        /// <summary>
        /// 文件读写错误
        /// </summary>
        public const int ERR_ASSET_FILE_RW_ERROR = -22902;	//文件读写错误。
        /// <summary>
        /// 磁盘满
        /// </summary>
        public const int ERR_ASSET_FILE_DISK_FULL = -22903;	//磁盘满。
        /// <summary>
        /// 文件加载失败
        /// </summary>
        public const int ERR_ASSET_FILE_LOAD_ERROR = -22904;	//文件加载失败。
        /// <summary>
        /// 文件路径未找到
        /// </summary>
        public const int ERR_ASSET_PATH_NOT_FOUND = -22905;	//文件路径未找到。
        /// <summary>
        /// 创建路径失败
        /// </summary>
        public const int ERR_ASSET_PATH_CREATE_ERROR = -22906;	//创建路径失败。
        /// <summary>
        /// 改变路径失败
        /// </summary>
        public const int ERR_ASSET_PATH_CHANEC_ERROR = -22907;	//改变路径失败。
        /// <summary>
        /// 访问路径时失败
        /// </summary>
        public const int ERR_ASSET_PATH_RW_ERROR = -22908;	//访问路径时失败。
        /// <summary>
        /// 资源加载部分函数参数为空
        /// </summary>
        public const int ERR_ASSET_PARAMETER_NULL = -22909;	//资源加载部分函数参数为空。
        /// <summary>
        /// 从配置文件中读取的资源加载方式不正确
        /// </summary>
        public const int ERR_ASSET_LOAD_STYLE_NOT_FOUND = -22910;	//从配置文件中读取的资源加载方式不正确。
        /// <summary>
        /// 从已经加载完毕的对象中查找对象，未找到
        /// </summary>
        public const int ERR_ASSET_LOADED_OBJECT_NOT_FOUND = -22911;	//从已经加载完毕的对象中查找对象，未找到。
        /// <summary>
        /// 文件操作传入参数错误
        /// </summary>
        public const int ERR_ASSET_FILE_ARGUMENT_ERROR = -22912;	//文件操作传入参数错误
        /// <summary>
        /// 文件拷贝失败
        /// </summary>
        public const int ERR_ASSET_FILE_COPY_ERROR = -22913;	//文件拷贝失败
        /// <summary>
        /// 文件删除失败
        /// </summary>
        public const int ERR_ASSET_FILE_DELETE_ERROR = -22914;	//文件删除失败
        /// <summary>
        /// 文件不存在
        /// </summary>
        public const int ERR_BASE_FILE_NO_EXIST_ERROR = -22915;  //文件不存在。
        /// <summary>
        /// 文件load Exception
        /// </summary>
        public const int ERR_BASE_FILE_LOADMAP_EXCEPTION_ERROR = -22916; //文件load Exception
        /// <summary>
        /// 文件编码错误
        /// </summary>
        public const int ERR_ASSET_FILE_ENCODING_ERROR = -22917;	//文件编码错误
        /// <summary>
        /// 目录不存在
        /// </summary>
        public const int ERR_ASSET_FOLDER_NOTEXIST = -22918;	//目录不存在
        /// <summary>
        /// 目录已经存在
        /// </summary>
        public const int ERR_ASSET_FOLDER_EXIST = -22919;	//目录已经存在
        /// <summary>
        /// 目录不为空
        /// </summary>
        public const int ERR_ASSET_FOLDER_NOTEMPTY = -22920;	//目录不为空
        //+--------------------------------------+-----------+--------------------+

        //Zip(压缩)
        //+--------------------------------------+-----------+--------------------+
        /// <summary>
        /// BZIP2压缩错误
        /// </summary>
        public const int ERR_BASE_ZIP_BZIP2COMPRESS_ERROR = -23200;  //BZIP2压缩错误。
        /// <summary>
        /// BZIP2解压缩错误
        /// </summary>
        public const int ERR_BASE_ZIP_BZIP2DECOMPRESS_ERROR = -23201;  //BZIP2解压缩错误。
        /// <summary>
        /// GZIP压缩错误
        /// </summary>
        public const int ERR_BASE_ZIP_GZIPCOMPRESS_ERROR = -23202;  //GZIP压缩错误。
        /// <summary>
        /// GZIP解压缩错误
        /// </summary>
        public const int ERR_BASE_ZIP_GZIPDECOMPRESS_ERROR = -23203;  //GZIP解压缩错误。
        /// <summary>
        /// ZIP压缩错误
        /// </summary>
        public const int ERR_BASE_ZIP_ZIPCOMPRESS_ERROR = -23204;  //ZIP压缩错误。
        /// <summary>
        /// ZIP解压缩错误
        /// </summary>
        public const int ERR_BASE_ZIP_ZIPDECOMPRESS_ERROR = -23205;  //ZIP解压缩错误。
        //+--------------------------------------+-----------+--------------------+
    }
}
