using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using form;
using game;
using java.io;
using java.lang;
using java.util;
using kairo.unity.form;
using kairo.unity.graphics;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;
using system.coin.ui;

namespace main;

public class AppData
{
	public class CFukidasiData
	{
		private string strDispText_;

		private bool bFontColorIsRed_;

		private bool bUseHeart_;

		private int spaceLeft_;

		private int spaceRight_;

		private int spaceTop_;

		private int spaceBottom_;

		public CFukidasiData(string strDispText, bool bFontColorIsRed = false, int spaceLeft = 0, int spaceRight = 0, int spaceTop = 0, int spaceBottom = 0, bool bUseHeart = false)
		{
		}

		public string GetDispText()
		{
			return null;
		}

		public int GetFontColor()
		{
			return 0;
		}

		public void SetSpaceLeft(int spaceLeft)
		{
		}

		public void SetSpaceRight(int spaceRight)
		{
		}

		public int GetSpaceLeft()
		{
			return 0;
		}

		public int GetSpaceRight()
		{
			return 0;
		}

		public int GetSpaceTop()
		{
			return 0;
		}

		public int GetSpaceBottom()
		{
			return 0;
		}

		public bool IsUseHeart()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateCoinLog_003Ed__2068 : IEnumerable<CoinLogRecord>, IEnumerable, IEnumerator<CoinLogRecord>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private CoinLogRecord _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public AppData _003C_003E4__this;

		private IEnumerator _003C_003E7__wrap1;

		CoinLogRecord IEnumerator<CoinLogRecord>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateCoinLog_003Ed__2068(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<CoinLogRecord> IEnumerable<CoinLogRecord>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private static AppData instance_;

	private static Canvas canvas_;

	public const int APPLI_VERSION = 243;

	public Room selRoom_;

	public Room changeRoom_;

	public const int REGIST_WAIT = 1;

	public static readonly int COLOR_SELECT_FILL;

	public static readonly int COLOR_BLACK;

	public static readonly int COLOR_DARK_GRAY;

	public static readonly int COLOR_GRAY;

	public static readonly int COLOR_BLUE;

	public static readonly int COLOR_DARK_BLUE;

	public static readonly int COLOR_AQUA;

	public static readonly int COLOR_DARK_GREEN;

	public static readonly int COLOR_RED;

	public static readonly int COLOR_WHITE;

	public static readonly int COLOR_LIGHT_YELLOW;

	public static readonly int COLOR_BROWN;

	public const int NIGHT_ALPHA_OUTSIDE = 96;

	public const int NIGHT_ALPHA_ROOM = 160;

	public const int NIGHT_ALPHA_PASSAGE = 160;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_GAME = 2;

	public const int FORMID_RANK = 3;

	public const int FORMID_SUB = 4;

	public const int FORMID_DEBUG = 5;

	public const int FORMID_PRINT = 6;

	public const int FORMID_FRIEND = 7;

	public const int RES_XLS = 0;

	public const int RES_COM = 1;

	public const int RES_TITLE = 2;

	public const int RES_EVENT = 3;

	public const int RES_NUM = 4;

	public const int RES_SOUND = 5;

	public const int RES_CHIP = 6;

	public const int RES_GAME = 7;

	public const int RES_SEASON_CHIP = 8;

	public const int RES_MAP = 9;

	public const int RES_ACCESSORY = 10;

	public const int RES_BODY = 11;

	public const int RES_EYE = 12;

	public const int RES_FOOT = 13;

	public const int RES_HAIR = 14;

	public const int RES_HAND = 15;

	public const int RES_HEAD = 16;

	public const int RES_MOUTH = 17;

	public const int RES_SHOE = 18;

	public const int RES_BANNER = 19;

	public const int RES_FRIEND = 20;

	public const int RES_MARKET_LIST = 21;

	public const int RES_END = 22;

	public int[] addrSC_;

	public static string[] strDatFileName_;

	public static int[] dateFileHead_;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RS_MARKET = 2;

	public const int RS_FRIEND = 3;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SAVE2 = 2;

	public const int RSSYS_AUTO1 = 3;

	public const int RSSYS_AUTO2 = 4;

	public const int RSSYS_SYSSAVE_MIRROR = 5;

	public const int RSSYS_SAVE_MIRROR1 = 6;

	public const int RSSYS_SAVE_MIRROR2 = 7;

	public const int RSSYS_SAVE_MIRROR_AUTO1 = 8;

	public const int RSSYS_SAVE_MIRROR_AUTO2 = 9;

	public const int RSFRI_SAVE = 0;

	public const int RSRES_XLS = 0;

	public const int RSRES_COM = 1;

	public const int RSRES_TITLE = 2;

	public const int RSRES_EVENT = 3;

	public const int RSRES_NUM = 4;

	public const int RSRES_SOUND = 5;

	public const int RSRES_CHIP = 6;

	public const int RSRES_GAME = 7;

	public const int RSRES_SEASON_CHIP = 8;

	public const int RSRES_MAP = 9;

	public const int RSRES_ACCESSORY = 10;

	public const int RSRES_BODY = 11;

	public const int RSRES_EYE = 12;

	public const int RSRES_FOOT = 13;

	public const int RSRES_HAIR = 14;

	public const int RSRES_HAND = 15;

	public const int RSRES_HEAD = 16;

	public const int RSRES_MOUTH = 17;

	public const int RSRES_SHOE = 18;

	public const int RSRES_BANNER = 19;

	public const int RSRES_FRIEND = 20;

	public const int RSRES_MARKET_LIST = 21;

	public const int RSRES_LINEUP = 22;

	public static readonly string[][] RSFILENAMESS;

	private JDate date_;

	public ResourceManager resAccessory_;

	public ResourceManager resBody_;

	public ResourceManager resEye_;

	public ResourceManager resFoot_;

	public ResourceManager resHair_;

	public ResourceManager resHand_;

	public ResourceManager resHead_;

	public ResourceManager resMouth_;

	public ResourceManager resShoe_;

	public const int RESEYE_IMG_00 = 0;

	public const int RESEYE_IMG_01 = 1;

	public const int RESEYE_IMG_02 = 2;

	public const int RESEYE_IMG_03 = 3;

	public const int RESCOM_SEB_FINGER_L = 0;

	public const int RESCOM_SEB_FINGER_R = 1;

	public const int RESCOM_SEB_WNDCORNER = 3;

	public const int RESCOM_SEB_GRBAR = 4;

	public const int RESCOM_SEB_WBAR = 5;

	public const int RESCOM_SEB_FUKITAIL = 7;

	public const int RESCOM_SEB_PUSH = 8;

	public const int RESCOM_SEB_BARW = 9;

	public const int RESCOM_SEB_TITLEBAR = 10;

	public const int RESCOM_SEB_DESTRUCT = 11;

	public const int RESCOM_SEB_ICON02 = 12;

	public const int RESCOM_SEB_DESTRUCT_WALL = 13;

	public const int RESCOM_SEB_RANK_ARW = 14;

	public const int RESCOM_SEB_BUILD_BASE = 16;

	public const int RESCOM_SEB_GET = 17;

	public const int RESCOM_SEB_BUILD_BACK = 18;

	public const int RESCOM_SEB_BUILD_CATEGORY_BACK = 19;

	public const int RESCOM_SEB_NOTICE = 20;

	public const int RESCOM_SEB_BUILD_CATEGORY = 21;

	public const int RESCOM_SEB_MINI_ARW = 22;

	public const int RESCOM_SEB_SELECT_DESTRUCT = 23;

	public const int RESCOM_SEB_CHANGE = 24;

	public const int RESCOM_SEB_CAPTION00 = 25;

	public const int RESCOM_SEB_MENU = 26;

	public const int RESCOM_SEB_CAPTION01 = 27;

	public const int RESCOM_SEB_WEEK = 28;

	public const int RESCOM_SEB_NEWS_TV = 29;

	public const int RESCOM_SEB_SMILE = 30;

	public const int RESCOM_SEB_FOUNDATION = 31;

	public const int RESCOM_SEB_GRADE = 32;

	public const int RESCOM_SEB_CHARA_BACK00 = 33;

	public const int RESCOM_SEB_COMFORTABLE_BAR = 34;

	public const int RESCOM_SEB_CURSOR = 35;

	public const int RESCOM_SEB_FINGER_D = 36;

	public const int RESCOM_SEB_ICON_TIME = 37;

	public const int RESCOM_SEB_BATTERY = 38;

	public const int RESCOM_SEB_BTMBAR = 39;

	public const int RESCOM_SEB_GENDER = 40;

	public const int RESCOM_SEB_CAPTION02 = 41;

	public const int RESCOM_SEB_BIGARW = 42;

	public const int RESCOM_SEB_HEART00 = 43;

	public const int RESCOM_SEB_HEART01 = 44;

	public const int RESCOM_SEB_NEW = 45;

	public const int RESCOM_SEB_BACK00 = 46;

	public const int RESCOM_SEB_GAUGE01S = 47;

	public const int RESCOM_SEB_GAUGE01S_BG = 48;

	public const int RESCOM_SEB_IRAI_D = 50;

	public const int RESCOM_SEB_SATISFACTION = 51;

	public const int RESCOM_SEB_INSPECTION_FLAG = 52;

	public const int RESCOM_SEB_CAPTION03 = 53;

	public const int RESCOM_SEB_FUKIDASHI_BASE2 = 54;

	public const int RESCOM_SEB_GAUGE01 = 55;

	public const int RESCOM_SEB_GAUGE01_BG = 56;

	public const int RESCOM_SEB_IRAI_R = 57;

	public const int RESCOM_SEB_KEY = 59;

	public const int RESCOM_SEB_EFFECT00 = 60;

	public const int RESCOM_SEB_KIRAKIRA = 70;

	public const int RESCOM_SEB_SCRATCH_SYMBOL = 71;

	public const int RESCOM_SEB_INVEST = 73;

	public const int RESCOM_SEB_SCRATCH_GAUGE = 74;

	public const int RESCOM_SEB_FUKIDASHI_BASE = 77;

	public const int RESCOM_SEB_FUKIDASHI = 79;

	public const int RESCOM_SEB_FUKI_SOZAI = 80;

	public const int RESCOM_SEB_FUKIDASHI_SCRATCH = 81;

	public const int RESCOM_SEB_SCRATCH_ARROW00 = 82;

	public const int RESCOM_SEB_SCROLL_ARROW = 83;

	public const int RESCOM_SEB_SCRATCH_SOZAI00 = 84;

	public const int RESCOM_SEB_BUILD_EFFECT = 85;

	public const int RESCOM_SEB_SCRATCH_ARROW01 = 86;

	public const int RESCOM_SEB_SCRATCH_SOZAI01 = 87;

	public const int RESCOM_SEB_EXCLAMATION_MARK00 = 88;

	public const int RESCOM_SEB_WNDBACK = 89;

	public const int RESCOM_SEB_ICON_SEASON = 90;

	public const int RESCOM_SEB_ICON_AMPM = 91;

	public const int RESCOM_SEB_ICON_DAY = 92;

	public const int RESCOM_SEB_ICON_SIGNAL = 93;

	public const int RESCOM_SEB_TALK_ASSIST00U = 94;

	public const int RESCOM_SEB_TALK_ASSIST00R = 95;

	public const int RESCOM_SEB_TALK_ASSIST00D = 96;

	public const int RESCOM_SEB_TALK_ASSIST00L = 97;

	public const int RESCOM_SEB_TALK_ASSIST01U = 98;

	public const int RESCOM_SEB_TALK_ASSIST01R = 99;

	public const int RESCOM_SEB_TALK_ASSIST01D = 100;

	public const int RESCOM_SEB_TALK_ASSIST01L = 101;

	public const int RESCOM_SEB_CLAP_ASSIST00R = 102;

	public const int RESCOM_SEB_CLAP_ASSIST00D = 103;

	public const int RESCOM_SEB_CLAP_ASSIST01R = 104;

	public const int RESCOM_SEB_CLAP_ASSIST01D = 105;

	public const int RESCOM_SEB_CRY_ASSIST00 = 106;

	public const int RESCOM_SEB_CRY_ASSIST01 = 107;

	public const int RESCOM_SEB_JUMP_ASSIST00 = 108;

	public const int RESCOM_SEB_JUMP_ASSIST01 = 109;

	public const int RESCOM_SEB_BABY = 110;

	public const int RESCOM_SEB_MANNEQUIN = 111;

	public const int RESCOM_SEB_QUESTION_MARK = 112;

	public const int RESCOM_SEB_FUKIDASHI_EVENT = 113;

	public const int RESCOM_SEB_GAUGE00_BG = 114;

	public const int RESCOM_SEB_GAUGE00 = 115;

	public const int RESCOM_SEB_FUKIDASHI_PARAM = 116;

	public const int RESCOM_SEB_FUKIDASHI_PARAM_GAUGE = 117;

	public const int RESCOM_SEB_HEART02 = 118;

	public const int RESCOM_SEB_HEART02A = 119;

	public const int RESCOM_SEB_LV00 = 120;

	public const int RESCOM_SEB_MAX00 = 121;

	public const int RESCOM_SEB_MASU = 122;

	public const int RESCOM_SEB_ICON_TITLE = 123;

	public const int RESCOM_SEB_ICON_TROPHY = 124;

	public const int RESCOM_SEB_STAR00 = 125;

	public const int RESCOM_SEB_ICON_RANKING = 126;

	public const int RESCOM_SEB_CAPTION_RANKING = 127;

	public const int RESCOM_SEB_TROPHY_BACK = 128;

	public const int RESCOM_SEB_CLERGY = 130;

	public const int RESCOM_SEB_STR00 = 131;

	public const int RESCOM_SEB_MSG00 = 132;

	public const int RESCOM_SEB_ICON_PARAM = 133;

	public const int RESCOM_SEB_BABY2 = 134;

	public const int RESCOM_SEB_BEST00 = 135;

	public const int RESCOM_SEB_ICON_HOBBY = 136;

	public const int RESCOM_SEB_ICON_RESEARCH = 137;

	public const int RESCOM_SEB_ICON_MENU = 138;

	public const int RESCOM_SEB_CAPTION_YACHIN = 139;

	public const int RESCOM_SEB_ICON_ITEM = 140;

	public const int RESCOM_SEB_CAPTION04 = 141;

	public const int RESCOM_SEB_CAPTION05 = 142;

	public const int RESCOM_SEB_ICON_PRESENT = 143;

	public const int RESCOM_SEB_ICON_SCHOOL = 144;

	public const int RESCOM_SEB_MAP00 = 145;

	public const int RESCOM_SEB_REST = 146;

	public const int RESCOM_SEB_BUILD_DIRECTION = 147;

	public const int RESCOM_SEB_ZZZ = 148;

	public const int RESCOM_SEB_CAPTION06 = 149;

	public const int RESCOM_SEB_SAVELOAD = 150;

	public const int RESCOM_SEB_SEASON = 151;

	public const int RESCOM_SEB_STUDENT_00 = 152;

	public const int RESCOM_SEB_MUGEN = 153;

	public const int RESCOM_SEB_FUKIDASHI2 = 154;

	public const int RESCOM_SEB_FUKIDASHI_BASE03 = 155;

	public const int RESCOM_SEB_BUILD_INFO = 156;

	public const int RESCOM_SEB_CAPTION_OUT = 157;

	public const int RESCOM_SEB_FUKIDASHI_YUKA = 158;

	public const int RESCOM_SEB_FUKIDASHI3 = 159;

	public const int RESCOM_SEB_BONUS = 160;

	public const int RESCOM_SEB_INFOBAR = 161;

	public const int RESCOM_SEB_ROTATE_BUTTON = 162;

	public const int RESCOM_SEB_SELECT_BUTTON = 163;

	public const int RESCOM_SEB_BACK_BUTTON = 164;

	public const int RESCOM_SEB_BAR_FAQ = 165;

	public const int RESCOM_SEB_PROGRESS = 166;

	public const int RESCOM_SEB_BUTTON_SUBFORM = 167;

	public const int RESCOM_SEB_BUTTON_RETRY = 168;

	public const int RESCOM_SEB_BUTTON_KOUSYOU = 169;

	public const int RESCOM_SEB_FUKIDASHI_HEART = 170;

	public const int RESCHIP_SEB_WALL_PASSAGE00A = 70;

	public const int RESCHIP_SEB_DOOR_OUT00 = 88;

	public const int RESCHIP_SEB_DOOR_OUT00_1 = 89;

	public ResourceManager resCom_;

	public const int CURSOR_NORMAL = 0;

	public const int CURSOR_NO = 1;

	public const int ICON_BUILD = 0;

	public const int ICON_ACTION = 1;

	public const int ICON_RESIDENT = 2;

	public const int ICON_MAP = 3;

	public const int ICON_INFO = 4;

	public const int ICON_SYSTEM = 5;

	public const int ICON02_RESEARCH = 0;

	public const int ICON02_TICKET = 1;

	public const int ICON02_MONEY = 2;

	public const int BARBG_SATISFACTION_SAD = 0;

	public const int BARBG_SATISFACTION_NORMAL = 1;

	public const int BARBG_SATISFACTION_HAPPY = 2;

	public const int BARBG_SATISFACTION_LHAPPY = 3;

	public const int BARBG_ESTIMATION = 4;

	public const int BAR_SATISFACTION = 0;

	public const int BAR_ESTIMATION = 1;

	public const int CAPTION02_BRAIN = 0;

	public const int CAPTION02_MOTION = 1;

	public const int CAPTION02_TASTE = 2;

	public const int CAPTION02_POPULAR = 3;

	public const int ICONPARAM_BRAIN = 0;

	public const int ICONPARAM_MOTION = 1;

	public const int ICONPARAM_TASTE = 2;

	public const int ICONPARAM_POPULAR = 3;

	public const int CAPTION03_SATISFACTION = 0;

	public const int CAPTION03_NG = 1;

	public const int FUKIDASHI3_BRAIN = 0;

	public const int FUKIDASHI3_MOTION = 1;

	public const int FUKIDASHI3_TASTE = 2;

	public const int FUKIDASHI3_POPULAR = 3;

	public const int RESBODY_WALK_U = 0;

	public const int RESBODY_WALK_R = 1;

	public const int RESBODY_WALK_D = 2;

	public const int RESBODY_WALK_L = 3;

	public const int RESBODY_ROTATION = 4;

	public const int RESBODY_HEAD = 5;

	public const int RESBODY_MARRIAGE_WALK_R = 6;

	public const int RESBODY_CLOTHING = 7;

	public const int RESBODY_SIT_DRINK = 8;

	public const int RESBODY_EAT = 9;

	public const int RESBODY_SIT_U = 12;

	public const int RESBODY_SIT_R = 13;

	public const int RESBODY_SIT_D = 14;

	public const int RESBODY_SIT_L = 15;

	public const int RESBODY_HAND_U = 16;

	public const int RESBODY_HAND_R = 17;

	public const int RESBODY_HAND_D = 18;

	public const int RESBODY_HAND_L = 19;

	public const int RESBODY_STAND_U = 20;

	public const int RESBODY_STAND_R = 21;

	public const int RESBODY_STAND_D = 22;

	public const int RESBODY_STAND_L = 23;

	public const int RESBODY_HEAD2 = 24;

	public const int RESBODY_BUSTUP = 28;

	public const int RESBODY_SHADOW = 29;

	public const int RESBODY_RELAX1 = 31;

	public const int RESBODY_NUDE_SIT_U = 32;

	public const int RESBODY_NUDE_SIT_R = 33;

	public const int RESBODY_NUDE_SIT_D = 34;

	public const int RESBODY_NUDE_SIT_L = 35;

	public const int RESBODY_NUDE_STAND_U = 36;

	public const int RESBODY_NUDE_STAND_R = 37;

	public const int RESBODY_NUDE_STAND_D = 38;

	public const int RESBODY_NUDE_STAND_L = 39;

	public const int RESBODY_POPUP = 40;

	public const int RESBODY_HAND_U01 = 41;

	public const int RESBODY_HAND_R01 = 42;

	public const int RESBODY_HAND_D01 = 43;

	public const int RESBODY_HAND_L01 = 44;

	public const int RESBODY_HAND_U02 = 45;

	public const int RESBODY_HAND_R02 = 46;

	public const int RESBODY_HAND_D02 = 47;

	public const int RESBODY_HAND_L02 = 48;

	public const int RESBODY_HAND_U03 = 49;

	public const int RESBODY_HAND_R03 = 50;

	public const int RESBODY_HAND_D03 = 51;

	public const int RESBODY_HAND_L03 = 52;

	public const int RESBODY_HAND_U04 = 53;

	public const int RESBODY_HAND_R04 = 54;

	public const int RESBODY_HAND_D04 = 55;

	public const int RESBODY_HAND_L04 = 56;

	public const int RESBODY_HAND_U05 = 57;

	public const int RESBODY_HAND_R05 = 58;

	public const int RESBODY_HAND_D05 = 59;

	public const int RESBODY_HAND_L05 = 60;

	public const int RESBODY_HEAD_R = 62;

	public const int RESBODY_STAND_HAND_U00 = 64;

	public const int RESBODY_STAND_HAND_R00 = 65;

	public const int RESBODY_STAND_HAND_D00 = 66;

	public const int RESBODY_STAND_HAND_L00 = 67;

	public const int RESBODY_SIT_HAND_U00 = 68;

	public const int RESBODY_SIT_HAND_R00 = 69;

	public const int RESBODY_SIT_HAND_D00 = 70;

	public const int RESBODY_SIT_HAND_L00 = 71;

	public const int RESBODY_STAND_HAND_U01 = 72;

	public const int RESBODY_STAND_HAND_R01 = 73;

	public const int RESBODY_STAND_HAND_D01 = 74;

	public const int RESBODY_STAND_HAND_L01 = 75;

	public const int RESBODY_STAND_HAND_U02 = 76;

	public const int RESBODY_STAND_HAND_R02 = 77;

	public const int RESBODY_STAND_HAND_D02 = 78;

	public const int RESBODY_STAND_HAND_L02 = 79;

	public const int RESBODY_SIT_HAND_U01 = 80;

	public const int RESBODY_SIT_HAND_R01 = 81;

	public const int RESBODY_SIT_HAND_D01 = 82;

	public const int RESBODY_SIT_HAND_L01 = 83;

	public const int RESBODY_SIT_HAND_U02 = 84;

	public const int RESBODY_SIT_HAND_R02 = 85;

	public const int RESBODY_SIT_HAND_D02 = 86;

	public const int RESBODY_SIT_HAND_L02 = 87;

	public const int RESBODY_KYOROKYORO_U = 88;

	public const int RESBODY_KYOROKYORO_R = 89;

	public const int RESBODY_KYOROKYORO_D = 90;

	public const int RESBODY_KYOROKYORO_L = 91;

	public const int RESBODY_RUNNING = 97;

	public const int RESBODY_EX = 98;

	public const int RESBODY_ICONF2_00 = 99;

	public const int RESBODY_SIT_EAT_U00 = 100;

	public const int RESBODY_SIT_EAT_R00 = 101;

	public const int RESBODY_SIT_EAT_D00 = 102;

	public const int RESBODY_SIT_EAT_L00 = 103;

	public const int RESBODY_SIT_BOOK_U00 = 104;

	public const int RESBODY_SIT_BOOK_R00 = 105;

	public const int RESBODY_SIT_BOOK_D00 = 106;

	public const int RESBODY_SIT_BOOK_L00 = 107;

	public const int RESBODY_SIT_PENCIL_U00 = 108;

	public const int RESBODY_SIT_PENCIL_R00 = 109;

	public const int RESBODY_SIT_PENCIL_D00 = 110;

	public const int RESBODY_SIT_PENCIL_L00 = 111;

	public const int RESBODY_SIT_TEL_U00 = 112;

	public const int RESBODY_SIT_TEL_R00 = 113;

	public const int RESBODY_SIT_TEL_D00 = 114;

	public const int RESBODY_SIT_TEL_L00 = 115;

	public const int RESBODY_STAND_BRUSH_U00 = 116;

	public const int RESBODY_STAND_BRUSH_R00 = 117;

	public const int RESBODY_STAND_BRUSH_D00 = 118;

	public const int RESBODY_STAND_BRUSH_L00 = 119;

	public const int RESBODY_STAND_FLYPAN_U00 = 120;

	public const int RESBODY_STAND_FLYPAN_R00 = 121;

	public const int RESBODY_STAND_FLYPAN_D00 = 122;

	public const int RESBODY_STAND_FLYPAN_L00 = 123;

	public const int RESBODY_STAND_TAWEL_U00 = 124;

	public const int RESBODY_STAND_TAWEL_R00 = 125;

	public const int RESBODY_STAND_TAWEL_D00 = 126;

	public const int RESBODY_STAND_TAWEL_L00 = 127;

	public const int RESBODY_STAND_TEL_U00 = 128;

	public const int RESBODY_STAND_TEL_R00 = 129;

	public const int RESBODY_STAND_TEL_D00 = 130;

	public const int RESBODY_STAND_TEL_L00 = 131;

	public const int RESBODY_BIKE_U = 142;

	public const int RESBODY_BIKE_D = 144;

	public const int RESBODY_SOUZIKI_U = 146;

	public const int RESBODY_SOUZIKI_D = 148;

	public const int RESBODY_MUSIC_U = 152;

	public const int RESBODY_MUSIC_D = 154;

	public const int RESBODY_STAND_U2 = 160;

	public const int RESBODY_STAND_R2 = 161;

	public const int RESBODY_STAND_D2 = 162;

	public const int RESBODY_STAND_L2 = 163;

	public const int RESBODY_WALK_U2 = 164;

	public const int RESBODY_WALK_R2 = 165;

	public const int RESBODY_WALK_D2 = 166;

	public const int RESBODY_WALK_L2 = 167;

	public const int RESBODY_SIT_TALK_U0 = 168;

	public const int RESBODY_SIT_TALK_R0 = 169;

	public const int RESBODY_SIT_TALK_D0 = 170;

	public const int RESBODY_SIT_TALK_L0 = 171;

	public const int RESBODY_SIT_TALK_U1 = 172;

	public const int RESBODY_SIT_TALK_R1 = 173;

	public const int RESBODY_SIT_TALK_D1 = 174;

	public const int RESBODY_SIT_TALK_L1 = 175;

	public const int RESBODY_IMG_NUDE_MALE = 11;

	public const int RESBODY_IMG_NUDE_FEMALE = 12;

	public const int RESBODY_IMG_MARRIAGE_MALE = 13;

	public const int RESBODY_IMG_MARRIAGE_FEMALE = 14;

	public const int RESBODY_IMG_PAJAMAS_MALE = 64;

	public const int RESBODY_IMG_PAJAMAS_FEMALE = 63;

	public const int HEAD_UP = 0;

	public const int HEAD_RIGHT = 1;

	public const int HEAD_DOWN = 2;

	public const int HEAD_LEFT = 3;

	public const int HEAD_RELAX = 4;

	public const int HEAD_EAT = 5;

	public const int HEAD_SLEEP = 6;

	public const int HEAD_SLEEP2 = 7;

	public int[] bodyHeadHeight_;

	public const int RESBODY_IMG_EYE_BIKKURI = 0;

	public const int RESBODY_IMG_EYE_YOROKOBI = 2;

	public const int RESGAME_SEB_SELECT = 0;

	public const int RESGAME_SEB_MENUBAR = 2;

	public const int RESGAME_SEB_ROAD = 3;

	public const int RESGAME_SEB_DESTRUCT_RUN = 5;

	public const int RESGAME_SEB_DOOR_ENABLE = 11;

	public const int RESGAME_SEB_REMAINDER = 12;

	public const int RESGAME_SEB_ICON_CHANGE = 13;

	public const int RESGAME_SEB_HUTONN = 14;

	public const int RESGAME_SEB_ROOM_NUMBER = 15;

	public const int RESGAME_SEB_ICON_VACANT = 16;

	public const int RESGAME_SEB_EFFECT_COMBINATION = 17;

	public const int RESGAME_SEB_EFFECT_KUSUDAMA = 18;

	public const int RESGAME_SEB_INSPECTION00 = 19;

	public const int RESGAME_SEB_INSPECTION01 = 20;

	public const int RESGAME_SEB_COMFORTABLE_BACK = 21;

	public const int RESGAME_SEB_BACK00 = 22;

	public const int RESGAME_SEB_ICON_CHALLENGE = 23;

	public const int RESGAME_SEB_INSPECTION02 = 24;

	public const int RESGAME_SEB_INSPECTION02_BACK = 25;

	public const int RESGAME_SEB_FOR_RENT = 26;

	public const int RESGAME_SEB_EFFECT_BUILD00 = 27;

	public const int RESGAME_SEB_PARA_BACK = 28;

	public const int RESGAME_SEB_YUKEMURI = 29;

	public const int RESGAME_SEB_CHECK_IN = 40;

	public const int RESGAME_SEB_SELECT2 = 46;

	public const int RESGAME_SEB_ICON4_00 = 50;

	public const int RESGAME_SEB_ICON4_01 = 51;

	public const int RESGAME_SEB_ICONO2_00 = 59;

	public const int RESGAME_SEB_ICONO2_01 = 60;

	public const int RESGAME_SEB_ICONC2_00 = 62;

	public const int RESGAME_SEB_ICONOBJ_00 = 63;

	public const int RESGAME_SEB_ICONOBJ_01 = 64;

	public const int RESGAME_SEB_ICONOBJ_02 = 65;

	public const int RESGAME_SEB_ICONOBJ_03 = 66;

	public const int RESGAME_SEB_ICONOBJ_04 = 67;

	public const int RESGAME_SEB_ICONOBJ_05 = 68;

	public const int RESGAME_SEB_ICONOBJ_06 = 69;

	public const int RESGAME_SEB_ICONOBJ_07 = 70;

	public const int RESGAME_SEB_ICONOBJ_08 = 71;

	public const int RESGAME_SEB_ICONOBJ_09 = 72;

	public const int RESGAME_SEB_ICONOBJ_10 = 73;

	public const int RESGAME_SEB_ICONOBJ_11 = 74;

	public const int RESGAME_SEB_ICONOBJ_12 = 75;

	public const int RESGAME_SEB_ICONOBJ_13 = 76;

	public const int RESGAME_SEB_ICONOBJ_14 = 77;

	public const int RESGAME_SEB_ICONOBJ_15 = 78;

	public const int RESGAME_SEB_ICONOBJ_16 = 79;

	public const int RESGAME_SEB_ICONOBJ_17 = 80;

	public const int RESGAME_SEB_ICONOBJ_18 = 81;

	public const int RESGAME_SEB_ICONOBJ_19 = 82;

	public const int RESGAME_SEB_ICONOBJ_20 = 83;

	public const int RESGAME_SEB_ICONOBJ_21 = 84;

	public const int RESGAME_SEB_ICONOBJ_22 = 85;

	public const int RESGAME_SEB_ICONOBJ_23 = 86;

	public const int RESGAME_SEB_ICONOBJ_24 = 87;

	public const int RESGAME_SEB_ICONOBJ_25 = 88;

	public const int RESGAME_SEB_ICONOBJ_26 = 89;

	public const int RESGAME_SEB_ICONOBJ_27 = 90;

	public const int RESGAME_SEB_ICONOBJ_28 = 91;

	public const int RESGAME_SEB_ICONOBJ_29 = 92;

	public const int RESGAME_SEB_ICONOBJ_30 = 93;

	public const int RESGAME_SEB_ICONOBJ_31 = 94;

	public const int RESGAME_SEB_ICONOBJ_32 = 95;

	public const int RESGAME_SEB_ICONOBJ_33 = 96;

	public const int RESGAME_SEB_ICONOBJ_34 = 97;

	public const int RESGAME_SEB_ICONOBJ_35 = 98;

	public const int RESGAME_SEB_ICONOBJ_36 = 99;

	public const int RESGAME_SEB_ICONOBJ_37 = 100;

	public const int RESGAME_SEB_ICONOBJ_38 = 101;

	public const int RESGAME_SEB_ICONOBJ_39 = 102;

	public const int RESGAME_SEB_ICONOBJ_40 = 103;

	public const int RESGAME_SEB_ICONOBJ_41 = 104;

	public const int RESGAME_SEB_ICONOBJ_42 = 105;

	public const int RESGAME_SEB_ICONOBJ_43 = 106;

	public const int RESGAME_SEB_ICONOBJ_44 = 107;

	public const int RESGAME_SEB_ICONOBJ_45 = 108;

	public const int RESGAME_SEB_ICONOBJ_46 = 109;

	public const int RESGAME_SEB_ICONOBJ_47 = 110;

	public const int RESGAME_SEB_ICONOBJ_48 = 111;

	public const int RESGAME_SEB_ICONOBJ_49 = 112;

	public const int RESGAME_SEB_ICONOBJ_50 = 113;

	public const int RESGAME_SEB_ICONOBJ_51 = 114;

	public const int RESGAME_SEB_ICONOBJ_52 = 115;

	public const int RESGAME_SEB_ICONOBJ_53 = 116;

	public const int RESGAME_SEB_ICONOBJ_54 = 117;

	public const int RESGAME_SEB_TOUCH_SCR_BAR = 120;

	public const int RESGAME_SEB_TOUCH_SCR_ARW = 121;

	public const int RESGAME_SEB_TOUCH_ARROW = 122;

	public ResourceManager resGame_;

	public const int ICON_ANIM_1FRAME = 0;

	public const int ICON_ANIM_2FRAME = 1;

	public const int ICON_ANIM_3FRAME = 2;

	public const int ICON_ANIM_OBJ = 3;

	public const int ICON_ANIM_USE = 4;

	public const int COIN_HISTORY_MAX_NUM = 65536;

	public static readonly int[][] ICON_ANIM_INFO;

	public static readonly string[] ICON_ANIM_TYPEINFO;

	public const int LOBBY_PARTS_TREE = 0;

	public const int LOBBY_PARTS_SLIPPERS = 1;

	public const int LOBBY_PARTS_DESK = 2;

	public const int LOBBY_PARTS_DESK2 = 3;

	public const int LOBBY_PARTS_DESK3 = 4;

	public const int RESNUM_SEB_NUM00 = 0;

	public const int RESNUM_SEB_NUM01 = 1;

	public const int RESNUM_SEB_NUM99 = 2;

	public const int RESNUM_SEB_NUM04 = 4;

	public const int RESNUM_SEB_NUM05 = 5;

	public const int RESNUM_SEB_NUM06A = 6;

	public const int RESNUM_SEB_NUM06B = 7;

	public const int RESNUM_SEB_NUM07A = 8;

	public const int RESNUM_SEB_NUM04B = 9;

	public const int RESNUM_SEB_NUM07B = 10;

	public const int RESNUM_SEB_BLUE = 20;

	public const int RESNUM_SEB_YELLOW = 21;

	public const int RESNUM_SEB_RED = 22;

	public const int RESNUM_SEB_GREEN_MINI = 23;

	public ResourceManager resNum_;

	public const int RESSOUND_SND_NYUUKIN = 0;

	public const int RESSOUND_SND_SHUKKIN = 1;

	public const int RESSOUND_SND_SMILE = 2;

	public const int RESSOUND_SND_SETUP = 3;

	public const int RESSOUND_SND_REMOVE = 4;

	public const int RESSOUND_SND_SE01 = 5;

	public const int RESSOUND_SND_SE02 = 6;

	public const int RESSOUND_SND_DENKYU = 7;

	public const int RESSOUND_SND_TITLE_MAE01 = 8;

	public const int RESSOUND_SND_TITLE_USHIRO01 = 9;

	public const int RESSOUND_SND_MAIN_INTRO = 10;

	public const int RESSOUND_SND_MAINA01 = 11;

	public const int RESSOUND_SND_MAINB01 = 12;

	public const int RESSOUND_SND_MAINC01 = 13;

	public const int RESSOUND_SND_EVENTLOOP01 = 14;

	public const int RESSOUND_SND_SE_FANFALE = 15;

	public const int RESSOUND_SND_SAD = 16;

	public const int RESSOUND_SND_SE_01A = 17;

	public const int RESSOUND_SND_SE_06_DECIDE = 18;

	public const int RESSOUND_SND_DRUMROLL = 19;

	public const int RESSOUND_SND_SE_D = 20;

	public const int RESSOUND_SND_SE_HEAL = 21;

	public const int RESSOUND_SND_SE_PINGPONG = 22;

	public const int RESSOUND_SND_SE_TELEPHONE_SHORT = 23;

	public const int RESSOUND_SND_HAPPY = 24;

	public const int RESSOUND_SND_RUNAWAY = 25;

	public const int RESSOUND_SND_END = 25;

	public ResourceManager resSound_;

	public static readonly int[] BGM;

	public static readonly int[] SE;

	public int[] playSeTable_;

	public long[] playSeTime_;

	public int playSeCount_;

	public const int SOFT_NONE = 0;

	public const int SOFT_KETTEI = 1;

	public const int SOFT_SYURYOU = 2;

	public const int SOFT_MODORU = 3;

	public const int SOFT_HAI = 4;

	public const int SOFT_IIE = 5;

	public const int SOFT_KAKUNIN = 6;

	public const int SOFT_SAVE = 7;

	public const int SOFT_MENU = 8;

	public const int SOFT_MY = 9;

	public const int SOFT_HIGH_RANK = 10;

	public const int SOFT_SITE = 11;

	public const int SOFT_SYOUSAI = 12;

	public const int SOFT_KAITEN = 13;

	public const int SOFT_HINT = 14;

	public const int SOFT_SORT = 15;

	public const int SOFT_ROTATE = 16;

	public const int SOFT_KAIMEI = 17;

	public const int SOFT_ALL = 18;

	public const int SOFT_RESET = 19;

	public const int SOFT_NEXT = 20;

	public const int SOFT_HAZUSU = 21;

	public const int SOFT_RENAME = 22;

	public const int SOFT_KIRIKAE = 23;

	public const int SOFT_TOIAWASE = 24;

	public const int SOFT_CANCEL = 25;

	public const int SOFT_RIYOU_KIYAKU = 26;

	public const int SOFT_PASSWORD = 27;

	public const int SOFT_RIREKI = 28;

	public const int SOFT_SUPPORT = 29;

	public const int SOFT_RESTORE = 30;

	public const int SOFT_BOUNAS = 31;

	public const int SOFT_END = 32;

	public static readonly string[] softLabels_;

	public const int SYSSAVEP_END = 0;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_SAVE1_DATE = 6;

	public const int SYSSAVEI_SAVE2_DATE = 7;

	public const int SYSSAVEI_AUTO1_DATE = 8;

	public const int SYSSAVEI_AUTO2_DATE = 9;

	public const int SYSSAVEI_CURRENT_SAVE = 10;

	public const int SYSSAVEI_OPEN_HIGHSPEED = 11;

	public const int SYSSAVEI_PLAY_BONUS_TICKET = 12;

	public const int SYSSAVEI_PLAY_BONUS_TIME = 13;

	public const int SYSSAVEI_PLAYER_BRAIN = 14;

	public const int SYSSAVEI_PLAYER_TASTE = 15;

	public const int SYSSAVEI_PLAYER_MOTION = 16;

	public const int SYSSAVEI_PLAYER_POPULAR = 17;

	public const int SYSSAVEI_SHOW_MENU_MARKET_HISTORY = 18;

	public const int SYSSAVEI_GO_MARKET_FLAG = 19;

	public const int SYSSAVEI_FIRST_BOOT = 20;

	public const int SYSSAVEI_BOOT_NUM = 21;

	public const int SYSSAVEI_RESEARCH_SPEED_UP = 23;

	public const int SYSSAVEI_CM_DELETE = 24;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 25;

	public const int SYSSAVEI_CURRENCY = 26;

	public const int SYSSAVEI_PADMODE = 27;

	public const int SYSSAVEI_ILLEGAL_SIGNATURE = 28;

	public const int SYSSAVEI_ROOT_FLAG = 29;

	public const int SYSSAVEI_V2_V3_VERSION_UP = 30;

	public const int SYSSAVEI_UNITY_VERSION = 31;

	public const int SYSSAVEI_CPE_COMPLETE = 32;

	public const int SYSSAVEI_RESTORATION_DATA = 33;

	public const int SYSSAVEI_END = 34;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_MONEY_NET_HIGHSCORE = 3;

	public const int SYSSAVEL_MAP1_HIGHSCORE = 4;

	public const int SYSSAVEL_MAP2_HIGHSCORE = 5;

	public const int SYSSAVEL_MAP3_HIGHSCORE = 6;

	public const int SYSSAVEL_END = 7;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVE_FLAG_CHEAT_MONEY = 16;

	public const int SYSSAVE_FLAG_CHEAT_RESEARCH_POINT = 32;

	public const int SYSSAVE_FLAG_CHEAT_TICKET = 64;

	public const int SYSSAVE_FLAG_CHEAT_HIGH_SCORE = 128;

	public const int SYSSAVE_FLAG_CHEAT_MONEY_HIGH_SCORE = 256;

	public const int SYSSAVE_FLAG_CHEAT_USER_ID = 512;

	public const int SYSSAVE_FLAG_CHEAT_FRIEND_ID = 1024;

	public const int SYSSAVE_FLAG_CHEAT_FRIEND_PLAY_TIME = 2048;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_SAVE1_NAME = 2;

	public const int SYSSAVES_SAVE2_NAME = 3;

	public const int SYSSAVES_SAVE1_MONEY = 4;

	public const int SYSSAVES_SAVE2_MONEY = 5;

	public const int SYSSAVES_AUTO1_NAME = 6;

	public const int SYSSAVES_AUTO2_NAME = 7;

	public const int SYSSAVES_AUTO1_MONEY = 8;

	public const int SYSSAVES_AUTO2_MONEY = 9;

	public const int SYSSAVES_ERROR = 10;

	public const int SYSSAVES_UIM = 11;

	public const int SYSSAVES_USER_ID = 12;

	public const int SYSSAVES_TIME_ZONE = 13;

	public const int SYSSAVES_OLDBUY = 14;

	public const int SYSSAVES_END = 15;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_CLOTH = 0;

	public const int SYSSAVEB_TROPHY = 1;

	public const int SYSSAVEB_CHIPMODEL = 2;

	public const int SYSSAVEB_JOB = 3;

	public const int SYSSAVEB_COMBINATION = 4;

	public const int SYSSAVEB_STOCK = 5;

	public const int SYSSAVEB_PLAYER_HOBBY = 6;

	public const int SYSSAVEB_MARKET = 7;

	public const int SYSSAVEB_KAIRO_SERVICE = 8;

	public const int SYSSAVEB_V3_COSUME_INFO = 9;

	public const int SYSSAVEB_KAIRO_LAND = 10;

	public const int SYSSAVEB_IMG_ATLAS = 11;

	public const int SYSSAVEB_END = 12;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int DATA_CHARA = 1;

	public const int DATA_CHIP = 2;

	public const int DATA_EVENT = 3;

	public const int DATA_ITEM = 4;

	public const int DATA_NOROI = 5;

	public const int DATA_JOB = 6;

	public const int DATA_CLOTH = 7;

	public const int DATA_SCRATCH = 8;

	public const int DATA_ACTIONTASK = 9;

	public const int DATA_ACTIONITEM = 10;

	public const int DATA_ADVERTISEMENT = 11;

	public const int DATA_CHIPTYPE = 12;

	public const int DATA_CHARAEVENT = 13;

	public const int DATA_COURSE = 15;

	public const int DATA_HOBBY = 16;

	public const int DATA_TITLE = 17;

	public const int DATA_RESEARCH = 18;

	public const int DATA_NAME = 19;

	public const int DATA_PERSONALITY = 20;

	public const int DATA_RANKING = 21;

	public const int DATA_TROPHY = 22;

	public const int DATA_ROOMDATA = 23;

	public const int DATA_MAPGROUPDATA = 24;

	public const int DATA_MAPINITDATA = 25;

	public const int DATA_PRESENT = 26;

	public const int DATA_PLACE = 27;

	public const int DATA_OUTPLACE = 28;

	public const int DATA_LINEUP = 29;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_END = 1;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_YEAR = 0;

	public const int SAVEI_SEASON = 1;

	public const int SAVEI_DAY = 2;

	public const int SAVEI_TIME = 3;

	public const int SAVEI_CURSOR_X = 4;

	public const int SAVEI_CURSOR_Y = 5;

	public const int SAVEI_FLAG = 6;

	public const int SAVEI_UPDATEITEM_WAIT = 7;

	public const int SAVEI_RIDE_TALK_CHARA = 8;

	public const int SAVEI_MAIN_BGM_GRADE = 9;

	public const int SAVEI_QUALITY = 10;

	public const int SAVEI_GAME_SPEED = 11;

	public const int SAVEI_BUILD_HINT = 12;

	public const int SAVEI_ENDING = 13;

	public const int SAVEI_HUMAN_COUNT = 14;

	public const int SAVEI_LAMP_FRAME = 15;

	public const int SAVEI_RACK_MONEY_COUNT = 16;

	public const int SAVEI_RESEARCH_POINT = 17;

	public const int SAVEI_TICKET = 18;

	public const int SAVEI_INSPECTION = 19;

	public const int SAVEI_INSPECTION_WAIT = 20;

	public const int SAVEI_NIGHT_ALPHA_OUTSIDE = 21;

	public const int SAVEI_NIGHT_ALPHA_ROOM = 22;

	public const int SAVEI_NIGHT_ALPHA_PASSAGE = 23;

	public const int SAVEI_LASTNAME_SEED = 24;

	public const int SAVEI_FIRSTNAME_SEED = 25;

	public const int SAVEI_RECORD_INCOME = 26;

	public const int SAVEI_SCRATCH_GOLD_TRY_NUM = 27;

	public const int SAVEI_SCRATCH_NORMAL_TRY_NUM = 28;

	public const int SAVEI_SCRATCH_HAZURE_NUM = 29;

	public const int SAVEI_LAST_ARROW_SEASON = 30;

	public const int SAVEI_CONSUL_COUNT = 31;

	public const int SAVEI_INSPECTION_ROOM = 32;

	public const int SAVEI_INSPECTION_AD = 33;

	public const int SAVEI_ITEM_LEVEL = 34;

	public const int SAVEI_USE_ITEM_BUILDING_NUM = 35;

	public const int SAVEI_MINUTE_COUNTER = 36;

	public const int SAVEI_MAP = 37;

	public const int SAVEI_TOTAL_HAPPY = 38;

	public const int SAVEI_SAVEDATA_VERSION = 39;

	public const int SAVEI_KITAKU_HOUKOKU = 40;

	public const int SAVEI_TICKET_SHOP_ON = 41;

	public const int SAVEI_HIKITSUGI_ITEM_ON = 42;

	public const int SAVEI_CHANGE_JOB_RESUME_HUMAN = 43;

	public const int SAVEI_CHANGE_JOB_RESUME_JOB = 44;

	public const int SAVEI_CHANGE_JOB_RESUME_SUCCESS = 45;

	public const int SAVEI_CHALLENGE_LAST_RATIO = 46;

	public const int SAVEI_CHALLENGE_RETRY_OK = 47;

	public const int SAVEI_UNITY_VIERSION = 48;

	public const int SAVEI_NEW_RESIDENT_COUNT = 49;

	public const int SAVEI_RESTORE_OLD_LOAD = 50;

	public const int SAVEI_RESTORE_OLD_BUY = 51;

	public const int SAVEI_RESTORE_IOS_MEDAL = 52;

	public const int SAVEI_ADDED_INIT_COIN_LOG = 53;

	public const int SAVEI_END = 54;

	public static readonly int[] defSaveI_;

	public const int FLAG_MERCHANT = 1;

	public const int FLAG_RESEARCH = 2;

	public const int FLAG_ENLARGE = 4;

	public const int FLAG_CONSULTATION = 8;

	public const int FLAG_SHOW_MENU_MARKET_HISTORY = 32;

	public const int FLAG_EXPL_BUILD = 256;

	public const int FLAG_EXPL_BUILD_ROAD = 512;

	public const int FLAG_EXPL_CUSTOMER_FOLLOW = 1024;

	public const int FLAG_EXPL_VSCROLL = 2048;

	public const int PLANSTATE_READY = 0;

	public const int PLANSTATE_EXEC = 1;

	public const int SAVEL_MONEY = 0;

	public const int SAVEL_END = 1;

	public static readonly long[] defSaveL_;

	public const int SAVES_NAME = 0;

	public const int SAVES_LODGING = 1;

	public const int SAVES_BODYS = 2;

	public const int SAVES_END = 3;

	public static readonly string[] defSaveS_;

	public const int SAVEB_HUMANS = 0;

	public const int SAVEB_DELAY_EVENTS = 1;

	public const int SAVEB_HAVE_CHIPS = 2;

	public const int SAVEB_MAP = 3;

	public const int SAVEB_CHARAS = 4;

	public const int SAVEB_STOCK = 5;

	public const int SAVEB_ITEMS = 6;

	public const int SAVEB_RECORD = 7;

	public const int SAVEB_CHIP_MODELS = 8;

	public const int SAVEB_STRTBLE = 9;

	public const int SAVEB_ADVERTIZEMENT = 10;

	public const int SAVEB_CHARACTER_EVENT = 11;

	public const int SAVEB_CLOTH_DATA = 12;

	public const int SAVEB_COMBINATION = 13;

	public const int SAVEB_COURSE = 14;

	public const int SAVEB_HOBBY = 15;

	public const int SAVEB_JOB = 16;

	public const int SAVEB_NAME_DATA = 17;

	public const int SAVEB_OUT_PLACE = 18;

	public const int SAVEB_PERSONALITY = 19;

	public const int SAVEB_PLACE = 20;

	public const int SAVEB_PRESENT = 21;

	public const int SAVEB_RANKING = 22;

	public const int SAVEB_RESEARCH_DATA = 23;

	public const int SAVEB_ROOM_DATA = 24;

	public const int SAVEB_MAP_GROUP = 25;

	public const int SAVEB_SCRATCH = 26;

	public const int SAVEB_TITLE = 27;

	public const int SAVEB_TROPHY = 28;

	public const int SAVEB_CHALLENGE = 29;

	public const int SAVEB_RESEARCH = 30;

	public const int SAVEB_LOVERS = 31;

	public const int SAVEB_INSPECTION = 32;

	public const int SAVEB_PARENT = 33;

	public const int SAVEB_ROOM = 34;

	public const int SAVEB_EFFECT_ROOM = 35;

	public const int SAVEB_MAP_GROUP_REF = 36;

	public const int SAVEB_ALREADY_JOB = 37;

	public const int SAVEB_ALREADY_TITLE = 38;

	public const int SAVEB_MARKET_HISTORY = 39;

	public const int SAVEB_KAIRO_SERVICE = 40;

	public const int SAVEB_INSTALL_BONUS = 41;

	public const int SAVEB_CONSUME_INFOS = 42;

	public const int SAVEB_HISTORY = 43;

	public const int SAVEB_SCREEN_SHOT_TIME = 44;

	public const int SAVEB_SCREEN_SHOT_NUM = 45;

	public const int SAVEB_SCREEN_SHOT_REQUEST_TICKET_NUM = 46;

	public const int SAVEB_DONE_REVIEW_FLAG = 47;

	public const int SAVEB_REVIEW_COUNTER = 48;

	public const int SAVEB_ACTION_TASK = 49;

	public const int SAVEB_END = 50;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public const int DAY_SECOND = 36;

	public const int FRAME_TIME = 120;

	public const int EARY_MORNING_FRAME_TIME = 75;

	public const int MORING_FRAME_TIME = 75;

	public const int AFTERNOON_FRAME_TIME = 30;

	public const int EVENING_FRAME_TIME = 50;

	public const int NIGHT_FRAME_TIME = 75;

	public const int MIDNIGHT_FRAME_TIME = 75;

	public const int EARY_MORNING_HOUR = 6;

	public const int MORNING_HOUR = 8;

	public const int AFTERNOON_HOUR = 12;

	public const int EVENING_HOUR = 17;

	public const int MIDNIGHT_HOUR = 22;

	public const int CHECK_IN_HOUR = 11;

	public const int CHECK_OUT_HOUR = 10;

	public const int WAKEUP_HOUR = 11;

	public const int NIGHT_HOUR = 20;

	public const int TV_EVENT_HOUR = 8;

	public const int SAMEDAY_HOUR_START = 10;

	public const int SAMEDAY_HOUR_LAST = 17;

	public static readonly string[] DAY_TEXT;

	public const int DAY_NORMAL = 0;

	public const int DAY_HOLYDAY = 1;

	public const int POPUP_ASSIST = 0;

	public const int POPUP_RESEARCH = 1;

	public const int POPUP_MERCHANT = 2;

	public const int POPUP_HUMAN = 4;

	public const int POPSPEED = 8;

	public const int POPLENGTH = 44;

	public const int PMSG_LAYOUT = 0;

	public const int PMSG_INTARY = 1;

	public const int PMSG_ARG = 2;

	public const int PMSG_END = 3;

	public const int PMSGINT_START = 0;

	public const int PMSGINT_ID = 1;

	public const int PMSGINT_LENGTH = 2;

	public const int PMSGINT_KEY = 3;

	public const int PMSGINT_WAIT = 4;

	public const int PMSGINT_IS_ANIMATION = 5;

	public const int PMSGINT_CHARACTER = 6;

	public const int PMSGINT_END = 7;

	public Vector popupMessages_;

	public static string[] talks_;

	public int[] newsTypes_;

	public string[] newsTitles_;

	public string[] newsTexts_;

	public Lineup[] lineupList_;

	public string[] notesList_;

	public Vector researches_;

	public int[] alreadyJobs_;

	public int[] alreadyTitles_;

	public int cacheHighBrain_;

	public int cacheHighTaste_;

	public int cacheHighMotion_;

	public int cacheHighPopular_;

	public int cacheHighHobbyNum_;

	public int cacheHighTitleNum_;

	public int cacheHighTitleNum2_;

	public int cacheResidentNum_;

	public int cachePetNum_;

	public int cacheTrophyFindNum_;

	public int cacheJobFindNum_;

	public int cacheClothFindNum_;

	public int cacheChipFindNum_;

	public int cacheItemFindNum_;

	public int cacheBuildNum_;

	public InstallBonus[] installList_;

	public JobData[] jobData_;

	public Advertisement[] advertisements_;

	public ActionItem[] actionItems_;

	public ActionTask[] actionTasks_;

	public Combination[] combinations_;

	public ClothData[] clothData_;

	public ScratchData[] scratchData_;

	public CharacterEventData[] charaEventData_;

	public NameData[] nameData_;

	public NoroiData[] noroiData_;

	public CourseData[] courseData_;

	public HobbyData[] hobbyData_;

	public TitleData[] titleData_;

	public Challenge challenge_;

	public PersonalityData[] personalityData_;

	public OutPlaceData[] outPlaceData_;

	public ResearchData[] researchData_;

	public RankingData[] rankingData_;

	public TrophyData[] trophyData_;

	public Vector trophyEffectBuffer_;

	public const int TROPHY_EFFECT_FRAME = 200;

	public Vector incomeEffectBuffer_;

	public const int INCOME_EFFECT_FRAME = 80;

	public PresentData[] presentData_;

	public PlaceData[] placeData_;

	public Vector rooms_;

	public int[][] mapGroupRefs_;

	public ChipModel[] chipModels_;

	public ChipType[] chipTypes_;

	public Map map_;

	public int[] haveChipModels_;

	public MapInitData[] mapData_;

	public RoomData[] roomData_;

	public MapGroupData[] mapGroupData_;

	public ResourceManager resChip_;

	public ResourceManager resSeasonChip_;

	public const int EFF_SURPLUS = 0;

	public Vector effect_;

	public Vector effectRoom_;

	public Vector effectEntrance_;

	public Vector destructSmokes_;

	public string[] manualTexts_;

	public ItemData[] itemData_;

	public int[] stock_;

	public Offscreen imgOffScreen_;

	public FastVector<long[]> coinHistory_;

	public SecureLong screenShotTime_;

	public SubForm.GET_COIN_TYPE getCoinType_;

	public int screenShotNum_;

	public bool bDoneReview_;

	public int reviewRequestCount_;

	public int frameCounterForWaitGetTicket_;

	public int frameCounterForReview_;

	private int[] tmpInt4_;

	public EventData[] eventData_;

	public int[] eventNum_;

	public Vector delayEvents_;

	public const int EVENT_GROWING_UP = 0;

	public const int EVENT_MARRIAGE = 1;

	public const int EVENT_NEW_CHILD = 2;

	public const int EVENT_TITLE_FAILE = 3;

	public const int EVENT_CHIPMODEL_LEVELUP = 4;

	public const int EVENT_JOB_LEVELUP = 5;

	public const int EVENT_JOB_LEVELMAX = 6;

	public const int EVENT_RANKING_NOT_NOMINATE = 7;

	public const int EVENT_RANKING_NOMINATE = 8;

	public const int EVENT_TALK_BEFORE_RANKING = 9;

	public const int EVENT_TALK_AFTER_RANKING = 10;

	public const int EVENT_GET_CLOTH = 11;

	public const int EVENT_TALK_RESIDENT = 12;

	public const int EVENT_FINISH_CHALLENGE = 13;

	public const int EVENT_GET_CLOTH_MALE = 14;

	public const int EVENT_GET_CLOTH_FEMALE = 15;

	public const int EVENT_PROPOSE_FAILE = 17;

	public const int EVENT_RESEARCH_OK_MULTI = 18;

	public const int EVENT_RESEARCH_OK_CHILD = 19;

	public const int EVENT_RESEARCH_START = 20;

	public const int EVENT_JOB_BONUS = 21;

	public const int EVENT_FIND_RESIDENT_LOVER = 22;

	public const int EVENT_INSTALL_BONUS = 23;

	public const int EVENT_NEWGAME1 = 99;

	public const int EVENT_NEWGAME2 = 100;

	public const int EVENT_EXPL_BUILD = 101;

	public const int EVENT_ED_START = 102;

	public const int EVENT_ED_HIGHSCORE = 103;

	public const int EVENT_ED_LOWSCORE = 104;

	public const int EVENT_PUMPUKIN_IN = 106;

	public const int EVENT_PUMPUKIN_OUT = 107;

	public const int EVENT_JUUMIN_BOSYUU_DEKINAI = 108;

	public const int EVENT_JUUMIN_BOSYUU_KANOU = 109;

	public const int EVENT_HAZIMETE_YUKA = 110;

	public const int EVENT_HAZIMETE_DOOR = 111;

	public const int EVENT_HAZIMETE_HAKAI1 = 112;

	public const int EVENT_HAZIMETE_HAKAI2 = 113;

	public const int EVENT_HAZIMETE_ROUKA_KAGU = 114;

	public const int EVENT_HAZIMETE_BERANDA_KAGU = 115;

	public const int EVENT_HAZIMETE_KABE_HAKAI = 116;

	public const int EVENT_HAZIMETE_DOOR_HAKAI = 117;

	public const int EVENT_HAZIMETE_HAITIGAE = 118;

	public const int EVENT_HAZIMETE_SETTI = 119;

	public const int EVENT_HAZIMETE_GENKAN = 120;

	public const int EVENT_HAZIMETE_SENMONBEYA = 121;

	public const int EVENT_HAZIMETE_PLAYBONUS = 122;

	public const int EVENT_HAZIMETE_KENKYUU = 123;

	public const int EVENT_HAZIMETE_MUGEN_KENKYUU = 124;

	public const int EVENT_HAZIMETE_CHARA_SENTAKU = 125;

	public const int EVENT_HAZIMETE_SOUDAN = 126;

	public const int EVENT_HAZIMETE_SCRATCH = 127;

	public const int EVENT_HAZIMETE_GOLD_SCRATCH = 128;

	public const int EVENT_HAZIMETE_PURCHASE = 129;

	public const int EVENT_HAZIMETE_ITEM = 130;

	public const int EVENT_HAZIMETE_JUUMIN_BOSYUU = 131;

	public const int EVENT_HAZIMETE_HUKUSOU_HENKOU = 132;

	public const int EVENT_HAZIMETE_GAISYUTU_GAKKOU = 133;

	public const int EVENT_HAZIMETE_GAISYUTU_SIGOTO = 134;

	public const int EVENT_HAZIMETE_GAISYUTU_KOIBITO = 135;

	public const int EVENT_HAZIMETE_GAISYUTU_DEETO = 136;

	public const int EVENT_HAZIMETE_GAISYUTU_ASOBI = 137;

	public const int EVENT_HAZIMETE_HIKKOSHI = 138;

	public const int EVENT_HAZIMETE_RANKING_TYOUSEN = 141;

	public const int EVENT_HAZIMETE_RANKING_KEKKA = 142;

	public const int EVENT_HAZIMETE_RANKING_SYUURYOU = 143;

	public const int EVENT_JUUMIN_BOSYUU_SENTAKU = 144;

	public const int EVENT_HAZIMETE_JUUMIN_BOSYUU_SENTAKUGO = 145;

	public const int EVENT_JUUMIN_BOSYUU_KENGAKU_KAISHI = 146;

	public const int EVENT_JUUMIN_BOSYUU_KEKKA_MAE = 147;

	public const int EVENT_JUUMIN_BOSYUU_KEKKA_ZENIN_DAME = 148;

	public const int EVENT_JUUMIN_BOSYUU_KIBOUSYA = 149;

	public const int EVENT_JUUMIN_BOSYUU_SAIYOU = 150;

	public const int EVENT_JUUMIN_BOSYUU_MIOKURI = 151;

	public const int EVENT_JUUMIN_BOSYUU_REIKIN = 152;

	public const int EVENT_JUUMIN_HIKKOSI_MAE = 153;

	public const int EVENT_TAIKYO_NENPAI = 154;

	public const int EVENT_TAIKYO_KODOMO = 155;

	public const int EVENT_HAZIMETE_PUROPOZE_MAE = 156;

	public const int EVENT_HAZIMETE_PUROPOZE_SHIPPAI = 157;

	public const int EVENT_HAZIMETE_PUROPOZE_SEIKOU = 158;

	public const int EVENT_ZOUCHIKU_SENTAKU = 159;

	public const int EVENT_ZOUCHIKU_KANRYOU = 160;

	public const int EVENT_YACHIN_MAE = 161;

	public const int EVENT_YACHIN_ATO = 162;

	public const int EVENT_KEKKON_NYUUKYO = 163;

	public const int EVENT_SYUSSAN_SUNZEN = 164;

	public const int EVENT_SYUSSAEN_ATO = 165;

	public const int EVENT_HAZIMETE_KODOMO_KARA_GAKUSEI = 166;

	public const int EVENT_HUTARIME_SYUSSAN = 167;

	public const int EVENT_PETTO_KYOKA_SHINSEI = 169;

	public const int EVENT_PETTO_KOUNYUU = 170;

	public const int EVENT_HAZIMETE_PETTO_INU = 171;

	public const int EVENT_HAZIMETE_PETTO_NEKO = 172;

	public const int EVENT_HAZIMETE_PETTO_BUTA = 173;

	public const int EVENT_HAZIMETE_PETTO_KAIROKUN = 174;

	public const int EVENT_HAZIMETE_PETTO_CHINPAN = 175;

	public const int EVENT_HAZIMETE_PETTO_KUMAKKUSU = 176;

	public const int EVENT_HAZIMETE_PETTO_WAIROKUN = 177;

	public const int EVENT_HAZIMETE_PETTO_OBAKE = 178;

	public const int EVENT_HAZIMETE_PETTO_RUNKO = 179;

	public const int EVENT_HAZIMETE_PETTO_SOHUKOHIME = 180;

	public const int EVENT_HAZIMETE_PETTO_PANDA = 181;

	public const int EVENT_HAZIMETE_PETTO_ARUPAKA = 182;

	public const int EVENT_JUKEN_ASA = 183;

	public const int EVENT_JUKEN_TYOKUZEN = 184;

	public const int EVENT_JUKEN_ATO = 185;

	public const int EVENT_SYUUSYOKU_ASA = 186;

	public const int EVENT_SYUUSYOKU_MAE = 187;

	public const int EVENT_TENSYOKU_GOUKAKU = 188;

	public const int EVENT_TENSYOKU_HUGOUKAKU = 189;

	public const int EVENT_MUGEN_KENKYUU_KANRYOU = 190;

	public const int EVENT_SEIZIN_IGAI_TUKAENAI_ITEM = 191;

	public const int EVENT_KAGU_TUKAENAI_ITEM = 192;

	public const int EVENT_BEBI_BEDDO_NAI = 193;

	public const int EVENT_HAZIMETE_BEDDO_NAI = 194;

	public const int EVENT_HAZIMETE_TAIKYO_NENPAI1 = 195;

	public const int EVENT_HAZIMETE_TAIKYO_NENPAI2 = 196;

	public const int EVENT_HAZIMETE_TAIKYO_KODOMO1 = 197;

	public const int EVENT_HAZIMETE_TAIKYO_KODOMO2 = 198;

	public const int EVENT_HAZIMETE_TAIKYO_KODOMO3 = 199;

	public const int EVENT_HAZIMETE_PETTO_KYOKA_SHINSEI1 = 200;

	public const int EVENT_HAZIMETE_PETTO_KYOKA_SHINSEI2 = 201;

	public const int EVENT_PANPUKIN_SHINAGIRE = 202;

	public const int EVENT_HAZIMETE_SHAAPU = 203;

	public const int EVENT_HAZIMETE_ONAZIKAZU = 204;

	public const int EVENT_HAZIMETE_HEYANOSETTI_SAIDASI = 205;

	public const int EVENT_HAZIMETE_SYOKUGYOU_LEVELUP = 206;

	public const int EVENT_HAZIMETE_NENPAI = 207;

	public const int EVENT_HAZIMETE_JUKEN_SHIPPAI = 208;

	public const int EVENT_HAZIMETE_SYUSSAN_ATO = 209;

	public const int EVENT_HAZIMETE_SHISAN_MINUS = 210;

	public const int EVENT_HAZIMETE_TENSYOKU_FREEPUS_NYUUSYU = 211;

	public const int EVENT_NAMAEKAEMASUKA = 212;

	public const int EVENT_TSUIKAE_JUUMIN_BOSYUU = 213;

	public const int EVENT_KENKYUUNAIYOU_ARIMASEN = 214;

	public const int EVENT_KENNGAKUKAI_ZISSITYUU = 215;

	public const int EVENT_AITERUHEYAGA_NAI = 216;

	public const int EVENT_ZIKKOUTYUU_NO_SOUDAN = 217;

	public const int EVENT_SOUDAN_ARIMASEN = 218;

	public const int EVENT_KENKYUU_POINT_TARIMASEN = 219;

	public const int EVENT_ITEM_MOTTEMASEN = 220;

	public const int EVENT_TICKET_TARIMASEN = 221;

	public const int EVENT_HAZIMETE_SOUDAN_MODORENAI = 222;

	public const int EVENT_SYUMI_HENKOU = 223;

	public const int EVENT_HIKKOSHIGO_HUTARIGURASHI_KYOKA = 224;

	public const int EVENT_WAIRO_YEN = 225;

	public const int EVENT_HAZIMETE_TICKET = 226;

	public const int EVENT_HAZIMETE_HIKITSUGI_SENTAKU = 227;

	public const int EVENT_SYOKUGYOU_HAKKEN = 228;

	public const int EVENT_WAKAMNO_SAINYUUKYO1 = 229;

	public const int EVENT_WAKAMNO_SAINYUUKYO2 = 230;

	public const int EVENT_WAKAMNO_SAINYUUKYO3 = 231;

	public const int EVENT_RENAI_MAKIMONO = 232;

	public const int EVENT_WAKAGAERI_RIYOU = 233;

	public const int EVENT_WAKAGAERI = 234;

	public const int EVENT_WAKAGAERI_ERROR = 235;

	public const int EVENT_HAZIMETE_KENTIKU_CHISIKI = 236;

	public const int EVENT_HAZIMETE_TICKET_KOUNYU = 237;

	public const int EVENT_HAZIMETE_KENKYU_POINT_ITEM = 238;

	public const int EVENT_HAZIMETE_RENAI_MAKIMONO = 239;

	public const int EVENT_HAZIMETE_LEVEL_UP_MAKIMONO = 240;

	public const int EVENT_HAZIMETE_WAKAGAERI = 241;

	public const int EVENT_HAZIMETE_KENKYUU_TANSYUKU = 242;

	public const int EVENT_HAZIMETE_KIDOU_KOUKOKU_OFF = 243;

	public const int EVENT_HAZIMETE_KOUSOKU_KOUYUU = 244;

	public const int EVENT_SUDATI_KIKAN1 = 245;

	public const int EVENT_SUDATI_KIKAN2 = 246;

	public const int EVENT_SUDATI_KIKAN3 = 247;

	public const int EVENT_TICKET_SHOP_TSUUJYOU = 248;

	public const int EVENT_HAZIMETE_TICKET_SHOP = 249;

	public const int EVENT_HAZIMETE_TICKET_SHOP_KAERI = 250;

	public const int EVENT_TICKET_SHOP_TSUUJYOU_KAERI = 251;

	public const int EVENT_HAZIMETE_SYOKUGYOU_SENTAKU = 252;

	public const int EVENT_HAZIMETE_BENCH = 253;

	public const int EVENT_HAZIMETE_ITEM_USE = 254;

	public const int EVENT_KOIBITOKOUHO = 255;

	public const int EVENT_HAZIMETE_TOKUI = 256;

	public const int EVENT_HAZIMETE_SYOUGOU = 257;

	public const int EVENT_HAZIMETE_LEVEL_UP = 258;

	public const int EVENT_OFF_ADVERT = 259;

	public const int EVENT_TICKET_GET_OVER = 260;

	public const int EVENT_TICKET_WELCOME_BACK = 261;

	public const int EVENT_MARKET_ITEM_SOLD_OUT = 262;

	public const int EVENT_SHOP_HTTP_ERR = 263;

	public const int EVENT_ORDER_NOW = 264;

	public const int EVENT_NO_RECIVE_ORDER_ITEM = 265;

	public const int EVENT_POINT_OVER = 266;

	public const int EVENT_EXPLAIN_HIGH_RANK_PASS = 267;

	public const int EVENT_FRIEND_APPROVE = 268;

	public const int EVENT_WOMAN_PET_KA = 270;

	public const int EVENT_WOMAN_HAZIMETE_GAISYUTU_KOIBITO = 271;

	public const int EVENT_WOMAN_HAZIMETE_TAIKYO_NENPAI1 = 272;

	public const int EVENT_WOMAN_HAZIMETE_JUKEN_SHIPPAI = 273;

	public string[] eventMsgs_;

	public Character[] characters_;

	public Vector humans_;

	public Vector inspectionBuffer_;

	public Vector lovers_;

	public Vector parents_;

	public const int INSPECTION_BUFFER_MAX = 10;

	public static int currentSaveSlot_;

	public static int currentSaveType_;

	public string[] characterSource_;

	public const int CHARA_MINAKO = 0;

	public const int CHARA_WAITRESS = 2;

	public const int CHARA_EDITOR = 4;

	public const int CHARA_CIMPAN = 79;

	public const int CHARA_KAIRO = 80;

	public const int NODE_COST = 0;

	public const int NODE_HCOST = 1;

	public const int NODE_X = 2;

	public const int NODE_Y = 3;

	public const int NODE_FROM_X = 4;

	public const int NODE_FROM_Y = 5;

	public const int NODE_FIX = 6;

	public const int NODE_QUEUE = 7;

	public const int NODE_END = 8;

	public const int WINDOW1_WIDTH = 223;

	public const int WINDOW1_HEIGHT = 174;

	public const int WINDOW3_WIDTH = 223;

	public const int WINDOW3_HEIGHT = 174;

	public const int WINDOW4_WIDTH = 223;

	public const int WINDOW4_HEIGHT = 174;

	public const int WINDOW5_WIDTH = 218;

	public const int WINDOW5_HEIGHT = 186;

	public const int WINDOW10_WIDTH = 218;

	public const int WINDOW10_HEIGHT = 154;

	public const int WINDOW11_WIDTH = 223;

	public const int WINDOW11_HEIGHT = 174;

	public const int WINDOW17_WIDTH = 222;

	public const int WINDOW17_HEIGHT = 172;

	public const int WINDOW31_WIDTH = 223;

	public const int WINDOW31_HEIGHT = 174;

	public const int WINDOW33_WIDTH = 223;

	public const int WINDOW33_HEIGHT = 174;

	public const int WINDOW37_WIDTH = 218;

	public const int WINDOW37_HEIGHT = 186;

	public const int WINDOW38_WIDTH = 218;

	public const int WINDOW38_HEIGHT = 186;

	public const int WINDOW39_WIDTH = 222;

	public const int WINDOW39_HEIGHT = 172;

	public const int WINDOW40_WIDTH = 222;

	public const int WINDOW40_HEIGHT = 172;

	public const int WINDOW41_WIDTH = 222;

	public const int WINDOW41_HEIGHT = 172;

	public const int WINDOW42_WIDTH = 222;

	public const int WINDOW42_HEIGHT = 172;

	public const int WINDOW43_WIDTH = 214;

	public const int WINDOW43_HEIGHT = 118;

	public const int WINDOW44_WIDTH = 222;

	public const int WINDOW44_HEIGHT = 172;

	public const int WINDOW45_WIDTH = 222;

	public const int WINDOW45_HEIGHT = 172;

	public const int WINDOW46_WIDTH = 222;

	public const int WINDOW46_HEIGHT = 172;

	public const int WINDOW47_WIDTH = 222;

	public const int WINDOW47_HEIGHT = 172;

	public const int WINDOW48_WIDTH = 234;

	public const int WINDOW48_HEIGHT = 136;

	public const int WINDOW49_WIDTH = 223;

	public const int WINDOW49_HEIGHT = 172;

	public const int WINDOW50_WIDTH = 222;

	public const int WINDOW50_HEIGHT = 172;

	public const int WINDOW51_WIDTH = 214;

	public const int WINDOW51_HEIGHT = 176;

	public const int WINDOW52_WIDTH = 222;

	public const int WINDOW52_HEIGHT = 172;

	public const int WINDOW53_WIDTH = 222;

	public const int WINDOW53_HEIGHT = 172;

	public const int WINDOW54_WIDTH = 222;

	public const int WINDOW54_HEIGHT = 172;

	public const int WINDOW55_WIDTH = 214;

	public const int WINDOW55_HEIGHT = 118;

	public const int WINDOW56_WIDTH = 214;

	public const int WINDOW56_HEIGHT = 176;

	public const int WINDOW57_WIDTH = 214;

	public const int WINDOW57_HEIGHT = 176;

	public const int WINDOW58_WIDTH = 214;

	public const int WINDOW58_HEIGHT = 176;

	public const int WINDOW59_WIDTH = 222;

	public const int WINDOW59_HEIGHT = 172;

	public const int WINDOW60_WIDTH = 222;

	public const int WINDOW60_HEIGHT = 172;

	public const int WINDOW61_WIDTH = 214;

	public const int WINDOW61_HEIGHT = 176;

	public const int WINDOW62_WIDTH = 222;

	public const int WINDOW62_HEIGHT = 174;

	public const int WINDOW63_WIDTH = 222;

	public const int WINDOW63_HEIGHT = 174;

	public const int WINDOW64_WIDTH = 222;

	public const int WINDOW64_HEIGHT = 174;

	public const int WINDOW65_WIDTH = 222;

	public const int WINDOW65_HEIGHT = 174;

	public const int WINDOW66_WIDTH = 222;

	public const int WINDOW66_HEIGHT = 172;

	public const int WINDOW67_WIDTH = 222;

	public const int WINDOW67_HEIGHT = 172;

	public const int WINDOW68_WIDTH = 222;

	public const int WINDOW68_HEIGHT = 172;

	public const int WINDOW69_WIDTH = 214;

	public const int WINDOW69_HEIGHT = 176;

	public const int WINDOW70_WIDTH = 214;

	public const int WINDOW70_HEIGHT = 176;

	public const int WINDOW71_WIDTH = 214;

	public const int WINDOW71_HEIGHT = 176;

	public const int WINDOW72_WIDTH = 214;

	public const int WINDOW72_HEIGHT = 176;

	public const int WINDOW73_WIDTH = 214;

	public const int WINDOW73_HEIGHT = 176;

	public const int WINDOW74_WIDTH = 214;

	public const int WINDOW74_HEIGHT = 176;

	public const int WINDOW75_WIDTH = 222;

	public const int WINDOW75_HEIGHT = 172;

	public const int WINDOW76_WIDTH = 222;

	public const int WINDOW76_HEIGHT = 172;

	public const int WINDOW77_WIDTH = 214;

	public const int WINDOW77_HEIGHT = 176;

	public const int WINDOW78_WIDTH = 222;

	public const int WINDOW78_HEIGHT = 172;

	public const int WINDOW79_WIDTH = 214;

	public const int WINDOW79_HEIGHT = 176;

	public const int WINDOW80_WIDTH = 214;

	public const int WINDOW80_HEIGHT = 176;

	public const int WINDOW81_WIDTH = 223;

	public const int WINDOW81_HEIGHT = 172;

	public const int WINDOW82_WIDTH = 222;

	public const int WINDOW82_HEIGHT = 172;

	public const int WINDOW83_WIDTH = 222;

	public const int WINDOW83_HEIGHT = 174;

	public const int WINDOW84_WIDTH = 222;

	public const int WINDOW84_HEIGHT = 174;

	public const int WINDOW84_2_HEIGHT = 191;

	public const int WINDOW85_WIDTH = 214;

	public const int WINDOW85_HEIGHT = 176;

	public static readonly string[] SEASON_TEXT;

	public const int SEASON_SPRING = 0;

	public const int SEASON_SUMMER = 1;

	public const int SEASON_AUTUMN = 2;

	public const int SEASON_WINTER = 3;

	public const int SEASON_END = 4;

	public const int COUNT_STOP_CHIP_PARAM = 999;

	public const int COUNT_STOP_CHARA_PARAM = 999;

	public const int COUNT_STOP_CHARA_HEART = 100;

	public const int COUNT_STOP_CHARA_MONEY = 999;

	public const int COUNT_STOP_RENT = int.MaxValue;

	public const int COUNT_STOP_COMFORTABLE = 9999;

	public const int COUNT_STOP_PARAMETER = 999;

	public const int MAX_STAMINA = 50;

	public const int MAX_HOBBY_EXP = 1000;

	public const int MAX_CHIP_LEVEL = 10;

	public const int MAX_JOB_LEVEL = 10;

	public const int MAX_CLOTH_LEVEL = 10;

	public const int GOLD_SCRATCH_NUM = 20;

	public const int SCRATCH_NUM = 8;

	public const int CHANGE_ROOM_COST = 100;

	public string platform_;

	public bool alphaRectPossible_;

	public int scriptArgCharacter_;

	public MapChip scriptArgMapChip_;

	public int scriptArgEstimation_;

	public int scriptArgVisitMoney_;

	public int scriptArgVisitSatisfaction_;

	public const int ENDING_YEAR = 20;

	public static readonly int[][] DIRECT1;

	public static readonly int[] DIRECT1_DIR;

	public static readonly int[][] DIRECT2;

	public static readonly int[][] DIRECT3;

	public static readonly int[] DIRECT3_DIR;

	public static readonly int[][][] QUEUE_OFFSET;

	public const int QUEUE_DISTANCE = 2;

	public static readonly string[] GENDER;

	public const int TIMING_ALWAYS = 0;

	public const int TIMING_WEEK = 1;

	public const int TIMING_MONTH = 2;

	public const int ERASE_NEW_WAIT = 40;

	public const int REPORTTERM_SEASON = 0;

	public const int REPORTTERM_YEAR = 1;

	public const int REPORTTERM_END = 2;

	public const int REPORTTYPE_IN = 0;

	public const int REPORTTYPE_OUT = 1;

	public const int REPORTTYPE_END = 2;

	public const int REPORT_RENT = 0;

	public const int REPORT_BUILD = 1;

	public const int REPORT_PURCHASE = 2;

	public const int REPORT_EVENT = 3;

	public const int REPORT_RESEARCH = 4;

	public const int REPORT_RESEARCH_POINT = 5;

	public const int REPORT_TICKET = 6;

	public const int REPORT_END = 7;

	public long[][][] recordReports_;

	public const int MAX_WAIT_FRAME_FOR_WAIT_TICKET = 30;

	public static readonly string[] REPORTTEXT;

	public const int REPORTFLAG_IN = 1;

	public const int REPORTFLAG_OUT = 2;

	public static readonly int[] REPORTFLAGS;

	public const int REPORTTYPE_MONEY = 0;

	public const int REPORTTYPE_RESEARCH = 1;

	public const int REPORTTYPE_TICKET = 2;

	public static readonly int[] REPORTTYPES;

	public const int GOBJTYPE_FUKIDASHI = 0;

	public const int GOBJTYPE_HUMAN = 1;

	public const int GOBJTYPE_MAPCHIP = 2;

	public const int GOBJTYPE_GAME = 3;

	public const int GOBJTYPE_COM = 4;

	public const int GOBJTYPE_LANTERN = 5;

	public const int GOBJTYPE_WALL = 6;

	public const int GOBJTYPE_WALL_BEAM = 7;

	public const int GOBJTYPE_WALL_NON_CLIP = 8;

	public const int GOBJTYPE_MAPCHIP_MAT = 9;

	public const int GOBJTYPE_MAPCHIP_GROUND = 10;

	public const int GOBJTYPE_CHIP_ANIM = 12;

	public const int GOBJTYPE_PARAMETER_UP = 13;

	public const int GOBJTYPE_RESEARCH = 14;

	public const int GOBJTYPE_HEART = 15;

	public const int GOBJTYPE_STAMINA = 16;

	public const int GOBJTYPE_SATISFACTION = 17;

	public const int GOBJTYPE_CONSTRUCT_MODEL = 18;

	public const int GOBJTYPE_CHIP_PARAM_UP = 19;

	public const int GOBJTYPE_FUKIDASHI_GENKAN = 20;

	public const int GOBJTYPE_SALARY = 21;

	public const int GOBJTYPE_FIND_LOVER = 22;

	public const int GOBJTYPE_SKINSHIP = 23;

	public const int GOBJTYPE_USE_MONEY = 24;

	public const int GOBJTYPE_FIND_HOBBY = 25;

	public const int GOBJTYPEBITS_ALL = 16777215;

	public const int GOBJP_TYPE = 0;

	public const int GOBJP_ID = 1;

	public const int GOBJP_DEPTH = 2;

	public const int GOBJP_SEB = 3;

	public const int GOBJP_FRAME = 4;

	public const int GOBJP_X = 5;

	public const int GOBJP_Y = 6;

	public const int GOBJP_FLAG = 7;

	public const int GOBJP_LAYER = 8;

	public const int GOBJP_ALPHA = 9;

	public const int GOBJP_END = 10;

	private int[] gameObjectSize_;

	private int[][][] gameObjects_;

	public const int ZSCALE = 50;

	public const int ZLIST_NORMAL = 0;

	public const int ZLIST_OFFSCREEN = 1;

	public const int ZLIST_END = 2;

	public const int GOBJFLAG_CLIP_RIGHT = 1;

	public const int GOBJFLAG_CLIP_LEFT = 2;

	public const int GOBJFLAG_CLIP_RIGHT2 = 4;

	public const int GOBJFLAG_CLIP_LEFT2 = 8;

	public const int GOBJFLAG_DARK = 16;

	public const int GOBJFLAG_CLIP_RIGHT3 = 32;

	public Vector strTable_;

	public Vector marketHistory_;

	public Vector registProductId_;

	public bool hideNewChipDialog_;

	public bool showedMarketFAQ_;

	private JThread lockThread_;

	private int lockThreadCount_;

	public bool new_game_billing_notice_;

	private object SaveGame_lock;

	public int saveLine_;

	public int loadLine_;

	private static JRandom random;

	public int settleX_;

	public int settleY_;

	public int oldBgmId_;

	private int[] playSeFinal_table;

	private int[] getIsometricView_tmp;

	private int[] getCellCenter_tmp;

	private int[] getCellLocation_tmp;

	private int[] transormTopView_tmp;

	private int[] transormIsometricView_tmp;

	private int[] crossPointTmp_;

	private int[][] crossPoint2Tmp_;

	public const int COUNT_STOP_RESEARCH_POINT = 2000;

	public const int COUNT_STOP_TICKET = 2000;

	private int tempTicketDiff_;

	private int[] getOrderPosition_tmp;

	private int[] _command_rect;

	public const int ENLARGE_LEVELA = 0;

	public const int ENLARGE_LEVELB = 2;

	public const int ENLARGE_LEVELC = 5;

	public const int FUKI_DOORGANAI = 0;

	public const int FUKI_MATAKITENE = 1;

	public const int FUKI_SHIPPAI = 2;

	public const int FUKI_UUNN = 3;

	public const int FUKI_KOUKANAI = 4;

	public const int FUKI_GOMENNE = 5;

	public const int FUKI_YACHIN = 6;

	public const int FUKI_SAIYOU = 7;

	public const int FUKI_GENKANSETSUZOKU = 8;

	public const int FUKI_KONKISHIHARAI = 9;

	public const int FUKI_KOIBITOKOUHO = 10;

	public const int FUKI_KYUURYOU = 11;

	public const int FUKI_GATYA = 12;

	public const int FUKI_TUKATTA = 13;

	public const int FUKI_MATTA = 14;

	public const int FUKI_TENTENTEN = 15;

	public const int FUKI_TOTUZENDESUGA = 16;

	public const int FUKI_KEKKON = 17;

	public const int FUKI_SHITEKUDASAI = 18;

	public const int FUKI_KOCHIRAKOSO = 19;

	public const int FUKI_HAI = 20;

	public const int FUKI_DOKIDOKI = 21;

	public const int FUKI_OMEDETOU = 22;

	public const int FUKI_GAKKURI = 23;

	public const int FUKI_YATTA = 24;

	public const int FUKI_OK = 25;

	public const int FUKI_WAKUWAKU = 26;

	public const int FUKI_IIHEYADA = 27;

	public const int FUKI_SAYOUNARA = 28;

	public const int FUKI_SETTIKANRYOU = 29;

	public const int FUKI_SHIGOTO = 30;

	public const int FUKI_DEETO = 31;

	public const int FUKI_KOIBITOSAGASHI = 32;

	public const int FUKI_ODEKAKE = 33;

	public const int FUKI_GAKKOU = 34;

	public const int FUKI_TADAIMA = 35;

	public const int FUKI_TSUITA = 36;

	public const int FUKI_TSUKATTA = 37;

	public const int FUKI_YAA = 38;

	public const int FUKI_KONNITIWA = 39;

	public const int FUKI_OSSU = 40;

	public const int FUKI_DOUMO = 41;

	public const int FUKI_TOKORODE = 42;

	public const int FUKI_ZITUWA = 43;

	public const int FUKI_SATE = 44;

	public const int FUKI_GENKI = 45;

	public const int FUKI_TENTENTEN2 = 46;

	public const int FUKI_UHUHU = 47;

	public const int FUKI_EHEHE = 48;

	public const int FUKI_NICE_JOKE = 49;

	public const int FUKI_TANOSHIINA = 50;

	public const int FUKI_MATANE = 51;

	public const int FUKI_FIND_HOBBY = 52;

	private const int FUKIDASI_SPACE_BOTTOM = 12;

	private const int FUKIDASI_SPACE_RIGHT = 32;

	private const int FUKIDASI_SPACE_LEFT = 32;

	public static readonly CFukidasiData[] FUKIDASI_DATA;

	public static readonly string[] FUKIDASI_DATA2;

	public static readonly int[][] FUKI_KAIWA_DEAIGASIRA;

	public static readonly int[][] FUKI_KAIWA;

	public static readonly int[][] FUKI_KAIWA_SAIGO;

	private int[] getEvenlyDivisionArea_tmp_;

	private static int[][] _check;

	public const int GAUGE01_ORANGE = 0;

	public const int GAUGE01_GREEN = 1;

	public const int GAUGE01_BLUE = 2;

	public const int GAUGE00_GREEN = 0;

	public const int GAUGE00_BLUE = 1;

	public const int GAUGE00_RED = 2;

	private long playBonusTmpTime_;

	private long playBonusTmpSec_;

	public static readonly int[] GRADE;

	private static Vector _place;

	private static Vector _actions;

	private static int[] _tmpJob;

	public const int MARKET_TYPE_TICKET = 0;

	public const int MARKET_TYPE_ITEM = 1;

	public const int MARKET_INFO_TYPE = 0;

	public const int MARKET_INFO_NUM = 1;

	public SecureLong checkUserId_;

	public SecureLong checkFriendId_;

	private bool bEndThread_;

	public const int CHANGE_ROOM_TICKET = 5;

	public static int TICKET_UKETORI_BONUS_DAY;

	public const float TICKET_UKETORI_BONUS_PERCENT = 0.2f;

	private Image imgTemporary_;

	private Graphics graTemporary_;

	private Graphics bakTemporary_;

	public const int FILL_MARGIN_W = 4;

	public const int FILL_MARGIN_H = 1;

	public const sbyte ERR_NUM = -1;

	public const sbyte NO = 1;

	public const sbyte YES = 0;

	public const int CALL_MODE_ADMOB = 0;

	public const int CALL_MODE_MENU = 1;

	public const int CALL_MODE_MASTER = 2;

	public const int CALL_MODE_FRIEND = 3;

	private int checkFrame_;

	private SecureLong oldMoney_;

	private SecureLong difMoney_;

	private SecureInt oldResearchPoint_;

	private SecureInt difResearchPoint_;

	private SecureInt oldTicket_;

	private SecureInt difTicket_;

	private SecureLong oldHighScore_;

	private SecureLong difHighScore_;

	private SecureLong oldMoneyHighScore_;

	private SecureLong difMoneyHighScore_;

	private SecureInt oldFriendPlayTime_;

	public const string PHPSECURE_KEY_CODE = "kairosofuko";

	public const int PHPSECURE_KEY = 0;

	public const int PHPSECURE_KEYWORD = 1;

	public bool firstBoot_;

	public static bool showAd_;

	public const int TROPHY_KAIROKUN = 0;

	public const int TROPHY_GAMECLEAR = 1;

	public const int TROPHY_RANKING = 2;

	public const int TROPHY_JOBS = 3;

	public const int TROPHY_ENLARGE = 4;

	public const int TROPHY_RESIDENT = 5;

	public const int TROPHY_END = 6;

	public const int BUTTON_ACCOUNTDELETE_VALUE = 20220808;

	public static bool IsAccountDeleteEnable => false;

	public bool IsRetryRestorationData()
	{
		return false;
	}

	public void RestorationData()
	{
	}

	public void RestorationData(bool forcingRestore)
	{
	}

	public static AppData GetInstance()
	{
		return null;
	}

	private void Init()
	{
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static int Max(int v1, int v2)
	{
		return 0;
	}

	public static int Min(int v1, int v2)
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem(byte[] data = null)
	{
		return false;
	}

	public void SaveSystem()
	{
	}

	public void NewGame(int slot, string name, Human human, int mapId, bool hikitsugi)
	{
	}

	public void NewData()
	{
	}

	public void SaveGame(bool auto = false)
	{
	}

	private void OnSaveGameBegin(bool auto)
	{
	}

	private void Lock()
	{
	}

	private void Unlock()
	{
	}

	private void OnSaveGame(bool auto)
	{
	}

	public void LoadGame(int slot)
	{
	}

	public void LoadGame(int slot, bool auto, byte[] data = null)
	{
	}

	public static long[] ReadLongArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteLongArray(OutputStream var_out, long[] ary)
	{
	}

	public void DrawWindow(Graphics g, int width, int height, int top, string title)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S, int center)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int head)
	{
	}

	public void DrawArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void FillArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void DrawFillArcRect(Graphics g, int x, int y, int w, int h, int r, int r0, int g0, int b0, int r1, int g1, int b1)
	{
	}

	public void Draw3DBox(Graphics g, int offset_x, int offset_y, int width, int height, int[][] colors)
	{
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public int DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000)
	{
		return 0;
	}

	public int DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000, int maxWidth, int maxHeight)
	{
		return 0;
	}

	public void DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int ucnt)
	{
	}

	public void DrawSebV(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int vcnt)
	{
	}

	public void DrawSeb(Graphics g, int x, int y, Seb seb, Image img, int frame)
	{
	}

	public void DrawSebReverse(Graphics g, int x, int y, Seb seb, int frame, Image[] imgs)
	{
	}

	public void DrawResident(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public static string CommaSeparate(long value)
	{
		return null;
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public void DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawVerticalScroll2(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawHorizontallScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public static int Random(int n)
	{
		return 0;
	}

	public static int Random2(int n)
	{
		return 0;
	}

	public void ClearPopupMessages()
	{
	}

	public void AddPopupMessage(int id, string msg)
	{
	}

	public void AddPopupMessage(int id, string msg, int wait)
	{
	}

	public void AddPopupMessage(int id, string msg, int start, int length)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait, bool isAnimation)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait, bool isAnimation, int character)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait, bool isAnimation, int character, int[] arg)
	{
	}

	public void RemovePopupMessages(int key)
	{
	}

	public int DrawPopupMessage(Graphics g, int bottom)
	{
		return 0;
	}

	public int DrawPopupMessage(Graphics g, int bottom, bool fukidashi)
	{
		return 0;
	}

	public void DrawPopupMessage(Graphics g, string msg, int color)
	{
	}

	public void UpdatePopupMessage()
	{
	}

	public object[] GetPopupMessage(int key)
	{
		return null;
	}

	public int DrawNumImage(Graphics g, int seb, long value, int x, int y)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public int DrawNumImage2(Graphics g, int seb, long value, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public int DrawNumImage2(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public int DrawNumImagePlusMinus(Graphics g, int seb, long value, string footer, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public void DrawNumConnmaImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding, int anchor)
	{
	}

	public void DrawNumAnimation(Graphics g, int seb, string header, long from_value, long to_value, string footer, int x, int y, int padding, int anchor, int frame, int count)
	{
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y, int padding)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public void DrawMoneyImage(Graphics g, int seb, string header, long value, int footerType, int x, int y, int padding, int anchor)
	{
	}

	public void DrawMoneyBigImage(Graphics g, int seb, long value, int x, int y, int padding, int anchor, int symbolFrame = -1)
	{
	}

	public void DrawMoneyCommaImage(Graphics g, int seb, string header, long value, int footerType, int x, int y, int padding, int anchor)
	{
	}

	public void DrawMoneyAnimation(Graphics g, int seb, string header, long from_value, long to_value, int footerType, int x, int y, int padding, int anchor, int frame, int count)
	{
	}

	public SubForm ExecEvent(int id, string args, int[] argi)
	{
		return null;
	}

	public SubForm ExecEvent(int id, string args, int[] argi, bool popup)
	{
		return null;
	}

	public SubForm ExecEvent(int id, string args, int[] argi, bool popup, int line)
	{
		return null;
	}

	public bool CheckAlreadyEvent(int id)
	{
		return false;
	}

	public SubForm ExecuteScript(int[][] script, bool popup, string args, int[] argi, int line)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi, int[][] script)
	{
		return null;
	}

	public bool CheckTermScript(int[][] terms, int[] argi)
	{
		return false;
	}

	public bool CheckTermScript(int[] terms, int[] argi)
	{
		return false;
	}

	public int GetDelayId(int[][] script)
	{
		return 0;
	}

	public int[][] GetDelayScript(int delayId)
	{
		return null;
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public void SerializeHumans(OutputStream os, Vector humans)
	{
	}

	public void SerializeIHumans(OutputStream os, Vector humans)
	{
	}

	public Vector DeserializeHumans(InputStream stream)
	{
		return null;
	}

	public Vector DeserializeIHumans(InputStream stream)
	{
		return null;
	}

	public void SerializeEffectRoom(OutputStream os, Vector vec)
	{
	}

	public Vector DeseralizeEffectRoom(InputStream stream)
	{
		return null;
	}

	public void SerializeMapGroupRefs(OutputStream os, int[][] refs)
	{
	}

	public int[][] DeserailizeMapGroupoRefs(InputStream stream)
	{
		return null;
	}

	public void SerializeScripts(OutputStream os, FastVector scripts)
	{
	}

	public FastVector DeserializeScripts(InputStream stream)
	{
		return null;
	}

	public void SerializeStock(OutputStream os, int[] stock)
	{
	}

	public int[] DeserializeStock(InputStream stream)
	{
		return null;
	}

	public int GetSeason()
	{
		return 0;
	}

	public int[] IntegerVectorToIntAry(Vector ary)
	{
		return null;
	}

	public void PlayBgm(int bgm)
	{
	}

	public void ResumeBgm()
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public void PlaySeFinal()
	{
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public bool ShowNews(int id, string arg)
	{
		return false;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetIsometric(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellPos(int xi, int yi, int type)
	{
		return null;
	}

	public int GetNearPos(int x, int y)
	{
		return 0;
	}

	public int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public int TransormTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public int[] TransormTopView(int isoX, int isoY)
	{
		return null;
	}

	public int TransormIsometricViewX(int topX, int topY)
	{
		return 0;
	}

	public int TransormIsometricViewY(int topX, int topY)
	{
		return 0;
	}

	public int[] TransormIsometricView(int topX, int topY)
	{
		return null;
	}

	public long IntsToLong(int hi, int lo)
	{
		return 0L;
	}

	public long GetHighScore()
	{
		return 0L;
	}

	public void SetHighScore(long score)
	{
	}

	public long GetNetHighScore()
	{
		return 0L;
	}

	public void SetNetHighScore(long score)
	{
	}

	public long GetMoneyHighScore()
	{
		return 0L;
	}

	public void SetMoneyHighScore(long score)
	{
	}

	public long GettMoneyNetHighScore()
	{
		return 0L;
	}

	public void SettMoneyNetHighScore(long score)
	{
	}

	public static void Post(string url, string file, string index, string date, byte[] data)
	{
	}

	public int[] GetCrossPoint(int x1, int y1, int x2, int y2, bool side)
	{
		return null;
	}

	public int[][] GetCrossPoint(int x1, int y1, int x2, int y2)
	{
		return null;
	}

	public long AddMoney(int add)
	{
		return 0L;
	}

	public long SubMoney(int sub)
	{
		return 0L;
	}

	public int AddHappy(int add)
	{
		return 0;
	}

	public int AddResearchPoint(int add)
	{
		return 0;
	}

	public int SubResearchPoint(int sub)
	{
		return 0;
	}

	public int AddTicket(int add, SubForm.GET_COIN_TYPE eGetCoinType)
	{
		return 0;
	}

	public int SubTicket(int sub, SubForm.GET_COIN_TYPE eGetCoinType)
	{
		return 0;
	}

	public void SetTempTicketDiff(int set)
	{
	}

	public int GetTempTicketDiff()
	{
		return 0;
	}

	public void CommitTempTiketDiff(SubForm.GET_COIN_TYPE eGetCoinType)
	{
	}

	public void RollbackTempTiketDiff()
	{
	}

	public void UpdatePassiveScript()
	{
	}

	public bool RemoveAllMenuForms()
	{
		return false;
	}

	public int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y)
	{
		return null;
	}

	public int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y, int[] priority)
	{
		return null;
	}

	public int[] GetNearNeighborNode(int sx, int sy, int x, int y)
	{
		return null;
	}

	public int[][] GetNeighborNodeList(int[][][] nodeMap, int x, int y)
	{
		return null;
	}

	public static int[] GetIntArray(string src)
	{
		return null;
	}

	public static int[][] GetInt2Array(string src)
	{
		return null;
	}

	public int GetQueueNum(int xi, int yi, int type)
	{
		return 0;
	}

	public int GetQueueNum(int xi, int yi, int type, Human exclude)
	{
		return 0;
	}

	public int GetLastQueueIndex(int xi, int yi, int type, int modelId, int targetDir)
	{
		return 0;
	}

	public int GetLastQueueIndex(int xi, int yi, int type, Human exclude, int modelId, int targetDir)
	{
		return 0;
	}

	public MapChip GetTargetDoor(int xi, int yi, int dir)
	{
		return null;
	}

	public int GetTargetDoorDirection(int xi, int yi, int dir)
	{
		return 0;
	}

	public Building GetDoorBuilding(MapChip door, int doorDir)
	{
		return null;
	}

	public Human GetQueueHuman(int xi, int yi, int type, int index)
	{
		return null;
	}

	public int[] GetOrderPosition(int xi, int yi, int dir, int index, Human human, int modelId)
	{
		return null;
	}

	public byte[] BooleanToByteArray(bool[] bools)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src, int size)
	{
		return null;
	}

	public byte[] IntToByteArray(int[] ints)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src, int size)
	{
		return null;
	}

	public bool UpdateFindItems(int timing)
	{
		return false;
	}

	public bool UpdateFindItems(int timing, bool popup)
	{
		return false;
	}

	public bool UpdateFindItems(int timing, bool popup, bool onece)
	{
		return false;
	}

	public void SetFindItem(int item, bool popup)
	{
	}

	public MapChip[] MapChipVectorToArray(Vector vector)
	{
		return null;
	}

	public Building[] BuildingVectorToArray(Vector vector)
	{
		return null;
	}

	public MapChip[] AdjustMapChip(MapChip[] mapchips, int[] costs)
	{
		return null;
	}

	public MapChip[] AdjustLinkedMapChip(MapChip[] mapchips, int[][][] nodeMap, bool includeConstruction)
	{
		return null;
	}

	public MapChip[] AdjustLinkedBuildings(Building[] buildings, int[][][] nodeMap, bool includeConstruction)
	{
		return null;
	}

	public MapChip[] AdjustLinkedBuildings(Building[] buildings, int x, int y, bool includeConstruction)
	{
		return null;
	}

	public int GetPreferenceDirection(int x, int y)
	{
		return 0;
	}

	public int GetTotalUpkeep()
	{
		return 0;
	}

	public BaseData[] AdjustDataList(BaseData[] list, int id)
	{
		return null;
	}

	public static bool CheckTimeZone(int time, int start, int end)
	{
		return false;
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor)
	{
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor, int height)
	{
	}

	public static int SearchInteger(int[] array, int key)
	{
		return 0;
	}

	public Human SearchHuman(int chara)
	{
		return null;
	}

	public Human SearchHuman(int chara, Vector humans)
	{
		return null;
	}

	public int SearchHumanIndex(int chara)
	{
		return 0;
	}

	public int SearchHumanIndex(int chara, Vector humans)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, TextFormat tf, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int activeColor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, TextFormat tf, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int activeColor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, TextFormat tf, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int GetMainBGM()
	{
		return 0;
	}

	public void AddReport(int type, int index, int add)
	{
	}

	public static void Gc()
	{
	}

	public int GetTime()
	{
		return 0;
	}

	public int GetTime(int time)
	{
		return 0;
	}

	public bool CheckNightTime()
	{
		return false;
	}

	public bool CheckNightTime(int time)
	{
		return false;
	}

	public bool CheckMorningTime()
	{
		return false;
	}

	public bool CheckMorningTime(int time)
	{
		return false;
	}

	public void DrawFukidashi3(Graphics g, int x, int y, int fukidashiId)
	{
	}

	public void DrawParamUpFukidashi(Graphics g, int x, int y, int id)
	{
	}

	public int GetFukidashiKaiwa(int[][] fuki)
	{
		return 0;
	}

	public bool CheckFukidashiPriority(int src, int dest)
	{
		return false;
	}

	public int GetFukidashiPriority(int fukidashi)
	{
		return 0;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public Human SearchHumanId(int id)
	{
		return null;
	}

	public void RemoveHuman(int index)
	{
	}

	public void SaveFirstResidentInfo(Human human)
	{
	}

	public void RemoveHuman(Human human)
	{
	}

	public void RemoveInspections(IHuman human)
	{
	}

	public void RemoveLovers(IHuman human)
	{
	}

	public void RemoveParent(IHuman human)
	{
	}

	public void ClearZSortObjects()
	{
	}

	public void ClearZSortObjects(int listId)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer, int alpha)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist, int typeBits)
	{
	}

	public void DrawFukidashiWithNumber(Graphics g, int x, int y, int objId, int numberPlusX, CFukidasiData fukidasiData, bool bDispGet)
	{
	}

	public void Zsort(int zlist)
	{
	}

	public void Zsort(int zlist, bool quick)
	{
	}

	private void QuickSort(int[][] a, int i, int j)
	{
	}

	private int Pivot(int[][] a, int i, int j)
	{
		return 0;
	}

	private int Partition(int[][] a, int i, int j, int x)
	{
		return 0;
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable, int frame)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable, int frame, int height)
	{
	}

	public void DrawLantern(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public ChipModel ConvertRotateModel(ChipModel model)
	{
		return null;
	}

	public static void ArrayInit(int[] list, int value)
	{
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(object[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(Vector list, int index1, int index2)
	{
	}

	public static void ArrayInit(int[][] list, int value)
	{
	}

	public static void ArrayInit(bool[][] list, bool value)
	{
	}

	public static int[] ArrayCopy(int[] list)
	{
		return null;
	}

	public static int[][] ArrayCopy(int[][] list)
	{
		return null;
	}

	public static int[][][] ArrayCopy(int[][][] list)
	{
		return null;
	}

	public void SetupRooms(int left, int top, int width, int height)
	{
	}

	public void SetupRooms(int left, int top, int width, int height, bool loadgame)
	{
	}

	public static void DrawGradation(Graphics g, int dx, int dy, int sx, int sy, int w, int h, int sr, int sg, int sb, int dr, int dg, int db)
	{
	}

	public static void DrawGradation(Graphics g, int x, int y, int w, int h, int topColor, int bottomColor)
	{
	}

	public bool IsBuildPossible(int id, int xi, int yi)
	{
		return false;
	}

	public bool IsBuildMatPossible(int id, int xi, int yi)
	{
		return false;
	}

	public Vector GetBuildDoorChipList(int buildNo)
	{
		return null;
	}

	public Vector GetBuildWallDecoChipList(int buildNo)
	{
		return null;
	}

	public bool IsBuildPossibleWallDeco(int buildNo, int xi, int yi)
	{
		return false;
	}

	public Vector GetBlockConnectionChips(int xi, int yi, int left, int top, int right, int bottom)
	{
		return null;
	}

	public bool IsConnectEntrance(int xi, int yi, int left, int top, int right, int bottom)
	{
		return false;
	}

	public Vector GetArroundWallChipList(int xi, int yi, int left, int top, int right, int bottom)
	{
		return null;
	}

	private static void _clearCheckData(Map map)
	{
	}

	private static void _clearCheckData(Map map, int left, int top, int right, int bottom)
	{
	}

	public void DrawCharacter(Graphics g, int x, int y, int seb, int frame, int height, int foot, int shoe, int body, int head, int eye, int mouth, int hair, int accessory1, int accessory2, int accessory3, int hand)
	{
	}

	public void DrawCharacter(Graphics g, int x, int y, int seb, int frame, int height, int foot, int shoe, int body, int head, int eye, int mouth, int hair, int accessory1, int accessory2, int accessory3, int hand, int icon, int icon_frame, int icon_layer)
	{
	}

	public void DrawCharacter(Graphics g, int x, int y, int seb, int frame, int height, int foot, int shoe, int body, int head, int eye, int mouth, int hair, int accessory1, int accessory2, int accessory3, int hand, int icon, int icon_frame, int icon_layer, int gender)
	{
	}

	public void DrawCharacter(Graphics g, int x, int y, int seb, int frame, int height, int foot, int shoe, int body, int head, int eye, int mouth, int hair, int accessory1, int accessory2, int accessory3, int hand, int icon, int icon_frame, int icon_layer, int gender, int foodSeb, int foodFrame, int foodLine)
	{
	}

	public void DrawMannequin(Graphics g, int x, int y, int foot, int shoe, int body, int head, int eye, int mouth, int hair, int accessory1, int accessory2, int hand)
	{
	}

	public static void DrawLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawDotLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void DrawRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void FillRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void FillRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect4(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3, int color4)
	{
	}

	public static void FillRectShadow(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void DrawObi(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawBonusObi(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public int GetRoomNumber(Room room)
	{
		return 0;
	}

	public int GetRoomIndex(Room room)
	{
		return 0;
	}

	public void DrawStamina(Graphics g, int x, int y, int v, int max)
	{
	}

	public void DrawStamina2(Graphics g, int x, int y, int v, int max)
	{
	}

	public Human GetHuman(Character chara)
	{
		return null;
	}

	public Human GetHuman(int id)
	{
		return null;
	}

	public IHuman GetIHuman(int id)
	{
		return null;
	}

	public IHuman GetLover(int id)
	{
		return null;
	}

	public IHuman GetParent(int id)
	{
		return null;
	}

	public Consultation GetConsultation(int id)
	{
		return null;
	}

	public void DrawGauge01(Graphics g, int x, int y, int val, int max, int frame)
	{
	}

	public void DrawGauge01s(Graphics g, int x, int y, int val, int max, int frame)
	{
	}

	public void DrawGauge00(Graphics g, int x, int y, int val, int max, int frame)
	{
	}

	public static void DrawGauge(Graphics g, int cx, int y, int w, int h, int val, int max, int color_inside, int color_outside, int color_rest)
	{
	}

	public static void DrawGaugeGradation(Graphics g, int x, int y, int w, int h, int val, int max, int sr, int sg, int sb, int dr, int dg, int db, int color_rest)
	{
	}

	public void DrawSelectChipSeb(Graphics g, int x, int y, ResourceManager res, int seb, int frame, int sizeWidth, int sizeHeight)
	{
	}

	public int GetHairID(int clothHair, int physique)
	{
		return 0;
	}

	public int GetBodyID(int clothBody, int physique)
	{
		return 0;
	}

	public int GetHandID(int clothBody, int physique)
	{
		return 0;
	}

	public int GetFootID(int clothFoot, int physique)
	{
		return 0;
	}

	public int GetShoeID(int clothShoe, int physique)
	{
		return 0;
	}

	public int GetAccessory1ID(int clothAccessory, int physique)
	{
		return 0;
	}

	public int GetAccessory2ID(int clothAccessory, int physique)
	{
		return 0;
	}

	public int GetCloth(int type, int id, int physique)
	{
		return 0;
	}

	public Vector GetClothDataList(int type, int gender, bool finded)
	{
		return null;
	}

	public Vector GetInitClothDataList(int type, int gender, int generation, bool rareOK)
	{
		return null;
	}

	public void DrawFukidashi(Graphics g, string txt, int x, int y, int w, int h)
	{
	}

	public void DrawFukidashi(Graphics g, string txt, int x, int y, int w, int h, int color)
	{
	}

	public void DrawFukidashiEvent(Graphics g, int x, int y, int w)
	{
	}

	public void DrawIcon02(Graphics g, int x, int y, int frame)
	{
	}

	public bool IsHolyDay()
	{
		return false;
	}

	public void DrawHearts00(Graphics g, int x, int y, int count)
	{
	}

	public void DrawHeart01Gauge(Graphics g, int x, int y, int count, int max)
	{
	}

	public void DawHeart02Gauge2(Graphics g, int x, int y, int val, int max)
	{
	}

	public void DawHeart02Gauge3(Graphics g, int x, int y, int val, int max)
	{
	}

	public void DrawHearts01(Graphics g, int x, int y, int count)
	{
	}

	public void DrawHeart02Anim(Graphics g, int x, int y, int value, int add, int frame)
	{
	}

	public void DrawHeart02Gauge(Graphics g, int x, int y, int value)
	{
	}

	public int DrawSebHeartGauge(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000, int maxWidth, int maxHeight)
	{
		return 0;
	}

	public Research CheckExecResearch(ResearchData data, Room room)
	{
		return null;
	}

	public void StartResearch(ResearchData data, Room room)
	{
	}

	public CourseData DecideCource(int brain, int motion, int taste, int popular)
	{
		return null;
	}

	public int GetCoursePassRatio(CourseData course, int brain, int motion, int taste, int popular)
	{
		return 0;
	}

	public CourseData DecideWishCource(int brain, int motion, int taste, int popular)
	{
		return null;
	}

	public bool PlayBonusCount()
	{
		return false;
	}

	public Vector GetCharactersList(int type)
	{
		return null;
	}

	public Vector GetCharactersListByGeneration(int generation)
	{
		return null;
	}

	public Vector GetCharactersListByGeneration(int generation, int gender)
	{
		return null;
	}

	public void DrawStar(Graphics g, int x, int y, int num)
	{
	}

	public void DrawStar(Graphics g, int x, int y, int num, int max)
	{
	}

	public static int GetFig(long value)
	{
		return 0;
	}

	public Vector GetCharacterList(int type)
	{
		return null;
	}

	public void AddInspectionBuffer(Human h)
	{
	}

	public static Vector CloneVector(Vector v)
	{
		return null;
	}

	public int GetJobPassRatio(JobData job, Human h, bool high_rank)
	{
		return 0;
	}

	public int DecidePersonality()
	{
		return 0;
	}

	public int GetGradeFrame(int value)
	{
		return 0;
	}

	public OutPlaceData DecideRandomOutPlace(int type, int hobby)
	{
		return null;
	}

	public int GetHighRent()
	{
		return 0;
	}

	public Room GetHighRentRoom()
	{
		return null;
	}

	public int GetHighUpkeep()
	{
		return 0;
	}

	public Room GetHighUpkeepRoom()
	{
		return null;
	}

	public int GetHighComfortable()
	{
		return 0;
	}

	public Room GetHighComfortableRoom()
	{
		return null;
	}

	public int GetHighResidentBrain()
	{
		return 0;
	}

	public Human GetHighBrainHuman()
	{
		return null;
	}

	public int GetHighResidentTaste()
	{
		return 0;
	}

	public Human GetHighTasteHuman()
	{
		return null;
	}

	public int GetHighResidentMotion()
	{
		return 0;
	}

	public Human GetHighMotionHuman()
	{
		return null;
	}

	public int GetHighResidentPopular()
	{
		return 0;
	}

	public Human GetHighPopularHuman()
	{
		return null;
	}

	public int GetResidentNum(bool pet)
	{
		return 0;
	}

	public int GetPetNum()
	{
		return 0;
	}

	public Vector GetNextActionTasks(ActionItem item)
	{
		return null;
	}

	public Vector GetChipList(ChipType chip_type)
	{
		return null;
	}

	public int UpdateRanking(RankingData data, bool halfway)
	{
		return 0;
	}

	public void DrawGradeBox(Graphics g, int x, int y, int frame)
	{
	}

	public JobData DecideWishJob(Human human)
	{
		return null;
	}

	public Room SearchRoom(int left, int top)
	{
		return null;
	}

	public ResourceManager GetChipResource(ChipModel model)
	{
		return null;
	}

	public void AddEffectEntrance(int xi, int yi)
	{
	}

	public void UpdateEffectEntrance()
	{
	}

	public int GetHaveTrophyNum()
	{
		return 0;
	}

	public int GetBuildNum()
	{
		return 0;
	}

	public long GetRent()
	{
		return 0L;
	}

	public int GetComfortable()
	{
		return 0;
	}

	public int GetHaveTitleNum()
	{
		return 0;
	}

	public int GetFindHobbyNum()
	{
		return 0;
	}

	public int GetFindJobNum()
	{
		return 0;
	}

	public int GetFindOutPlaceNum()
	{
		return 0;
	}

	public int GetHappy()
	{
		return 0;
	}

	public int GetSpecialHumanId()
	{
		return 0;
	}

	public int GetSpecialHumanRoomNumber(int id)
	{
		return 0;
	}

	public bool ExistStudent()
	{
		return false;
	}

	public bool ExistChallengeJobHuman()
	{
		return false;
	}

	public void AddEffectSurplus(int x, int y, int value)
	{
	}

	public void DrawEffect(Graphics g, int camX, int camY)
	{
	}

	public void UpdateEffect()
	{
	}

	public int GetJobHumanCount(JobData job)
	{
		return 0;
	}

	public int GetSpecialModelId(int modelId)
	{
		return 0;
	}

	public int[] GetSpecialModelIdList(int modelId)
	{
		return null;
	}

	public static bool CheckLength(object[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(short[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(byte[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(Vector v, int index)
	{
		return false;
	}

	public static string PasswordEncode(byte[] src)
	{
		return null;
	}

	public static byte[] PassworDecode(string src)
	{
		return null;
	}

	public bool CheckMarketHistory(string marketID)
	{
		return false;
	}

	public void MakeHikitsugiData()
	{
	}

	public bool ExistHikitsugiData()
	{
		return false;
	}

	public void ClearIlleagalSignature()
	{
	}

	public bool IsIllegalSignature()
	{
		return false;
	}

	public void RaiseIllegalSignature()
	{
	}

	public bool AlreadyGetNetUserId()
	{
		return false;
	}

	public void InitCheckNetParameter()
	{
	}

	public void SetCheckNetUserId(string id)
	{
	}

	public long MakeCheckUserId(string id)
	{
		return 0L;
	}

	public void SetCheckFriendId(string id)
	{
	}

	public long MakeCheckFriendId(string id)
	{
		return 0L;
	}

	public bool IsIllegalUserId()
	{
		return false;
	}

	public bool IsIllegalFriendId()
	{
		return false;
	}

	public void RaiseIllegalUserId()
	{
	}

	public void RaiseIllegalFriendId()
	{
	}

	public void SetNetUserId(string id)
	{
	}

	public string CgiGetNetUserId()
	{
		return null;
	}

	public byte[] CgiAccessCounter(string type)
	{
		return null;
	}

	public string GetNetUserId()
	{
		return null;
	}

	public byte[] CgiRegistScore(string m, string s, string r)
	{
		return null;
	}

	public string CgiRegistScoreURL(string m, string s, string r)
	{
		return null;
	}

	public byte[] CgiGetScore(string m)
	{
		return null;
	}

	public string CgiGetScoreURL(string m)
	{
		return null;
	}

	public byte[] CgiRanking(string m, string r, string p)
	{
		return null;
	}

	public string CgiRankingURL(string m, string r, string p)
	{
		return null;
	}

	public byte[] CgiGetMyRanking(string m, string r, string s)
	{
		return null;
	}

	public string CgiGetMyRankingURL(string m, string r, string s)
	{
		return null;
	}

	public bool CgiRegistMarketPurchase(Vector data)
	{
		return false;
	}

	public bool IsEndThread()
	{
		return false;
	}

	public Vector GetItemBuyLogData()
	{
		return null;
	}

	public bool ExistRestRoom()
	{
		return false;
	}

	public int CalcSatisfaction1(Human human, Room room)
	{
		return 0;
	}

	public int CalcSatisfaction2(Human human, Room room)
	{
		return 0;
	}

	public int CalcSatisfaction3(Human human, Room room)
	{
		return 0;
	}

	public ItemData GetLevelUpItem()
	{
		return null;
	}

	public string GetRenameExample()
	{
		return null;
	}

	public int GetTicketUketoriBonus(int ticket)
	{
		return 0;
	}

	public Graphics BeginTempRender(Graphics g)
	{
		return null;
	}

	public Graphics EndTempRender(Graphics g, int height)
	{
		return null;
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, int width, int height, Seb seb, int frame, int sx, int sy, int swidth, int sheight)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, int width, int height, Seb seb, int frame, int line, int sx, int sy, int swidth, int sheight)
	{
	}

	public static bool CheckInstance()
	{
		return false;
	}

	public static int GetRandInt(int range)
	{
		return 0;
	}

	public static bool CallIntroduction(int mode)
	{
		return false;
	}

	public static bool CallTwitter(string title, string text, int mode)
	{
		return false;
	}

	public void DrawBTMBAR(Graphics g, int x, int y, int right)
	{
	}

	public void InitCheckParameters()
	{
	}

	public void CheckParameters()
	{
	}

	public bool IsIllegalOperationParameter()
	{
		return false;
	}

	public void InitializeData()
	{
	}

	public static string[] MakePHPSecureKeyData(string keyCode)
	{
		return null;
	}

	public static string Dollar(long value)
	{
		return null;
	}

	public JTimeZone GetTimeZone()
	{
		return null;
	}

	public long GetNextDay4HourSec(long milltime)
	{
		return 0L;
	}

	public JCalendar GetNextDay4Hour(long milltime)
	{
		return null;
	}

	public int GetTicket()
	{
		return 0;
	}

	public bool IsV2BillingItemPurchased()
	{
		return false;
	}

	public void DrawFukidashi(Graphics g, int x, int y, string txt, int color, int spaceLeft = 0, int spaceRight = 0, int spaceTop = 0, int spaceBottom = 0, Seb seb = null, int frame = 0)
	{
	}

	public int GetRealDate()
	{
		return 0;
	}

	public long GetTimeSec()
	{
		return 0L;
	}

	public JTimeZone GetCalendarTimeZone()
	{
		return null;
	}

	public JCalendar GetCalendar(long ms)
	{
		return null;
	}

	public void AddCoinHistory(long time, SubForm.GET_COIN_TYPE eGetCoinType, int addValue, bool prepend = true)
	{
	}

	public void AddCoinHistory(long time, SubForm.GET_COIN_TYPE eGetCoinType, int oldNum, int newNum, bool prepend = true)
	{
	}

	public void RemoveNullCoinHistory()
	{
	}

	[IteratorStateMachine(typeof(_003CEnumerateCoinLog_003Ed__2068))]
	public IEnumerable<CoinLogRecord> EnumerateCoinLog()
	{
		return null;
	}

	public void RestoreiOSMedal()
	{
	}

	public SubForm GetReviewRequestDialog()
	{
		return null;
	}

	public static bool IsLanguageThird()
	{
		return false;
	}

	public static bool IsJapaneseStyle()
	{
		return false;
	}

	public static bool IsChineseStyle()
	{
		return false;
	}

	public static bool IsFullnameStyle()
	{
		return false;
	}

	public static bool IsJA()
	{
		return false;
	}

	public static bool IsSC()
	{
		return false;
	}

	public static void AccountDeleteButton(Graphics g, int x, int y, int anchor = 1)
	{
	}

	public static bool AccountDeleteEvent(TouchEvent e)
	{
		return false;
	}
}
