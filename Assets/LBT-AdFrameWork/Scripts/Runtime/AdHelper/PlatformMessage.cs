/// <summary>
/// 平台信息    需与安卓工程配置同步
/// </summary>
namespace LBT {
	public class PlatformMessage {
		//------------- 平台渠道 -------------
		public const int PLATFORM_EDITOR = 0;
		public const int PLATFORM_OPPO = 1;
		public const int PLATFORM_VIVO = 2;
		public const int PLATFORM_HUAWEI = 3;
		public const int PLATFORM_Ohayoo = 4;
		public const int PLATFORM_XiaoMi = 5;
		public const int PLATFORM_HONOR = 6;
		//------------- 服务类型 -------------
		public const string SERVER_DEV = "dev_server";
		public const string SERVER_PUBLIC = "public_server";


		//--------- 正式服务协议类型 ----------
		public const int PROTOCOL_TEXTONE = 1;
		public const int PROTOCOL_TEXTTWO = 2;


		public const string SCENE_STARE = "Start";
		public const string SCENE_GAME = "Game";



		//-----------使用安卓端数据    服务类型包、渠道id、公司名、联系qq   
		public static string mServertype;
		public static int mChannel;
		public static string mCompany;
		public static string mQQ;


		//广告开关
		public const string url = "https://klt-minigame.oss-cn-hangzhou.aliyuncs.com/UnityAD/mntktcfc.txt";
		public static bool mNetSwitch = false;

		public static int GetPlatformId() {
			switch (mChannel) {
				case PLATFORM_OPPO:
					return 1;
				case PLATFORM_VIVO:
					return 2;
				case PLATFORM_HUAWEI:
					return 3;
				case PLATFORM_Ohayoo:
					return 4;
				case PLATFORM_XiaoMi:
					return 5;
				case PLATFORM_HONOR:
					return 6;
				default:
					return 0;
			}
		}
	}
}