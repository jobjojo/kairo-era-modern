using kairo.common.cfg;

namespace cfg;

public class MyConfig : Config
{
	public new static int APPLI_TYPE;

	public new static bool DEBUG;

	public new static bool PTW;

	public new static bool COUNT_ENABLE;

	public new static bool PRINT;

	public new static bool USE_UNUSE_CHECK;

	public new static int LANGUAGE;

	public new static string BUILD_TIMESTAMP;

	public new static int APPLI_VERSION;

	public new static bool PURCHASE_CONSUMABLE;

	public new static bool LOWDEPTH_TEST;

	public new static bool FULLSCREEN;

	public new static int AD_SIZE;

	public new static bool LOCALIZE_FONT_SCALE;

	public new static bool ICLOUD;

	public new static string BASE64_PUBLIC_KEY;

	public new static string AD_UNIT_ID;

	public new static bool HTTPS;

	public new static bool USE_ADVERTISING_ID;

	public static bool MARKET_USE_TEST_CODE;

	public new static bool TRACE_URL;

	public new static bool DEBUG_UID;

	public new static string UID;

	public new static bool REGIST_ENABLE;

	public new static bool TRIAL_VERSION;

	public new static bool ADMOB_ENABLE;

	public new static bool DEBUG_CMD;

	public new static bool SHOW_DEBUG;

	public new static bool SHOW_FPS;

	public new static bool SHOW_MEM;

	public const int PHP_MODE_MARKET_VERSION = 0;

	public const int PHP_MODE_MARKET_LIST_DL = 1;

	public const int PHP_MODE_GET_TOTAL_RANK = 2;

	public const int PHP_MODE_GET_WEEKLY_RANK = 3;

	public const int PHP_MODE_COUNTER = 5;

	public new static bool UNITY_EDITOR;

	public const int PLAY_BONUS_MAX = 10;

	public const int PLAY_BONUS_WAIT = 15;

	public const int GAMESCREEN_WIDTH = 240;

	public const int GAMESCREEN_HEIGHT = 240;

	public const int SCREEN_WIDTH = 240;

	public const int SCREEN_HEIGHT = 240;

	public static string URL_FRIEND_SERVER;

	public new static string URL_REGIST;

	public new static string URL_DATA;

	public new static string URL_PACKAGE;

	public new static string URL_RANKING;

	public new static string URL_REGIST_SCORE;

	public new static string URL_GET_SCORE;

	public static string URL_ACCESS_COUNTR;

	public static string URL_MAKE_USERID;

	public static string URL_GET_MY_RANKING;

	public new static string URL_SP;

	public static string URL_MARKET_BUY;

	public new static string URL_VERSIONUP;

	public new static string URL_SITE;

	public static string URL_FRIEND_REGIST;

	public static string URL_FRIEND_GET_LIST;

	public static string URL_FRIEND_SEARCH;

	public static string URL_FRIEND_APPLY;

	public static string URL_FRIEND_APPROVE;

	public static string URL_FRIEND_REFUSE;

	public static string URL_FRIEND_RANDOM;

	public new static int drawImageCount_;

	public new static int drawStringCount_;

	public new static int drawShapeCount_;

	public new static int drawImageArea_;

	public new static int drawSourceImageArea_;

	public new static int createImageArea_;

	public new static int checkCount_;

	public static long updateTime_;

	public static long drawTime_;

	public static long drawTime2_;

	public static long drawTime3_;

	public static string URL_RIYOU_KIYAKU;

	public static string URL_FAQ_LATE_MARKET_ITEM;

	public new static int PID;

	public new static string APPLI_NAME;

	public new static string OUTPUT_CSV_NAME;

	private static bool useConnectPHP_;

	public const int ERROR_CODE_ILLEGAL_SIGNATURE = -300;

	private static string CGI_COMMON_QUERY;

	public new static bool FORM_LANGUAGESELECT;

	public static bool KOREAN_STR_SPLIT;

	public static int PAD_AD_OFF_H;

	public new static void Init(string sourceUrl)
	{
	}

	public static void ShowInfoDialog(string text)
	{
	}

	public static void ShowErrorDialog(string text)
	{
	}

	public static string GetSignature()
	{
		return null;
	}
}
