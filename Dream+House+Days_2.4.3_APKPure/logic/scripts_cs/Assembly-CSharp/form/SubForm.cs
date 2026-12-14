using data;
using game;
using java.lang;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using main;
using news;

namespace form;

public class SubForm : MyFormBase
{
	public enum GET_COIN_TYPE
	{
		IN_GAME = 0,
		COMMUNICATION = 1,
		PURCHASE = 2,
		START_UP = 3,
		EXPIRED = 4,
		TAPJOY = 5,
		KAIRO_LAND = 6,
		SUPPORT = 7,
		NOTIFY = 8,
		SCREEN_SHOT = 9,
		REVIEW = 10,
		MAX = 11
	}

	private class MarketText
	{
		public static string[][] texts;

		public static string GetText(int index)
		{
			return null;
		}
	}

	private const int MONEY_BY_ONE_TICKET = 300;

	private const int RESEARCH_POINT_BY_ONE_TICKET = 20;

	public const int EXCHANGE_COIN_UPPER_LIMIT = 1000;

	public static string[] GET_COIN_TYPE_STR;

	public new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_MAIN_MENU = 2;

	public const int TYPE_INFO_MENU = 3;

	public const int TYPE_SYSTEM_MENU = 4;

	public const int TYPE_EVENT = 5;

	public const int TYPE_CONFIG = 6;

	public const int TYPE_MANUAL = 7;

	public const int TYPE_SAVE = 8;

	public const int TYPE_NEWS = 9;

	public const int TYPE_WAIT = 10;

	public const int TYPE_CLEARPOINT = 11;

	public const int TYPE_ENDING = 12;

	public const int TYPE_NO_MYMENU = 13;

	public const int TYPE_SAVE_MENU = 14;

	public const int TYPE_PURCHASE_MENU = 15;

	public const int TYPE_RESIDENT_MENU = 16;

	public const int TYPE_MAP_MENU = 17;

	public const int TYPE_BUILD = 18;

	public const int TYPE_BUILD_INFO = 19;

	public const int TYPE_APART_INFO = 20;

	public const int TYPE_REPORT = 21;

	public const int TYPE_PURCHASE_LIST = 22;

	public const int TYPE_ITEM_LIST1 = 23;

	public const int TYPE_UPKEEP = 24;

	public const int TYPE_FACILITY_GROUP_LIST = 25;

	public const int TYPE_FACILITY_LIST = 26;

	public const int TYPE_RESIDENT_INFO = 27;

	public const int TYPE_ROOM_INFO = 28;

	public const int TYPE_RESIDENT_LIST = 29;

	public const int TYPE_RESIDENT_INVITE1 = 30;

	public const int TYPE_RESIDENT_INVITE2 = 31;

	public const int TYPE_RESIDENT_INVITE3 = 32;

	public const int TYPE_INVITE_REPORT = 33;

	public const int TYPE_INVITE_RESULT = 34;

	public const int TYPE_ROOM_ALLOW = 35;

	public const int TYPE_COMBINATION_DETAIL = 36;

	public const int TYPE_SELECT_CLOTH = 37;

	public const int TYPE_CHANGE_CLOTH = 38;

	public const int TYPE_USE_ITEM_RESIDENT = 39;

	public const int TYPE_NEW_BUILDING = 40;

	public const int TYPE_SCRATCH1 = 41;

	public const int TYPE_SCRATCH2 = 42;

	public const int TYPE_SCRATCH_RESULT = 43;

	public const int TYPE_PLAY_BONUS1 = 44;

	public const int TYPE_PLAY_BONUS2 = 45;

	public const int TYPE_NEW_CHILD = 46;

	public const int TYPE_CHARAEVENT_CHOICE = 47;

	public const int TYPE_CHARAEVENT_PROPOSE = 48;

	public const int TYPE_RESEARCH_LIST = 49;

	public const int TYPE_RESEARCH_DETAIL = 50;

	public const int TYPE_RENT_REPROT = 51;

	public const int TYPE_GROWING_UP = 52;

	public const int TYPE_COURSE_LIST = 53;

	public const int TYPE_TITLE_LIST = 54;

	public const int TYPE_HOBBY_LIST = 55;

	public const int TYPE_JOB_LIST = 56;

	public const int TYPE_TROPHY_LIST = 57;

	public const int TYPE_RANKING_LIST = 58;

	public const int TYPE_ENLARGE = 59;

	public const int TYPE_MARRIAGE = 60;

	public const int TYPE_CHARAEVENT_JOB = 61;

	public const int TYPE_CHARAEVENT_EXAMINATION = 62;

	public const int TYPE_CONSULT_LIST = 63;

	public const int TYPE_CONSULT_DETAIL = 64;

	public const int TYPE_CHANGE_JOB = 65;

	public const int TYPE_CHANGE_HOBBY = 66;

	public const int TYPE_CHIPMODEL_LEVELUP = 67;

	public const int TYPE_COMBINATION_LIST = 68;

	public const int TYPE_RANKING_RESULT = 69;

	public const int TYPE_NEW_RESIDENT = 70;

	public const int TYPE_USE_ITEM_CHIPMODEL = 71;

	public const int TYPE_CHANGE_ROOM = 72;

	public const int TYPE_LEAVE_ROOM = 73;

	public const int TYPE_CHARAEVENT_TITLE = 74;

	public const int TYPE_NEWGAME = 75;

	public const int TYPE_PUBLISH = 76;

	public const int TYPE_RENAME = 77;

	public const int TYPE_CLOTH_LEVEL_UP = 78;

	public const int TYPE_ALL_TITLE_LIST = 79;

	public const int TYPE_ALL_HOBBY_LIST = 80;

	public const int TYPE_ALL_OUTPLACE_LIST = 81;

	public const int TYPE_ROOM_LIST = 82;

	public const int TYPE_ITEM_LIST2 = 83;

	public const int TYPE_USE_ITEM_RESIDENT_LIST = 84;

	public const int TYPE_HTTP_CONNECT_ERR = 91;

	public const int TYPE_REVIEW = 92;

	public const int TYPE_WAKAMONO_NYUUKYO_KAKUNIN = 95;

	public const int TYPE_JOB_LEVEL_UP = 96;

	public const int TYPE_FIND_RESIDENT_LOVER = 97;

	public const int TYPE_INSTALL_BONUS = 100;

	public const int TYPE_INSTALL_BONUS_GET = 101;

	public const int TYPE_SCRATCH_CONTINUE = 102;

	public const int TYPE_CHALLENGE_RETRY = 103;

	public const int TYPE_INSTALL_BONUS_GET2 = 104;

	public const int TYPE_BONUS_OLDPURCHASE = 105;

	public const int TYPE_BONUS_MENU = 106;

	public const int TYPE_SCREEN_SHOT_BONUS_GET = 107;

	public const int TYPE_REVIEW_BONUS_GET = 108;

	public const int TYPE_REVIEW_BONUS = 109;

	public const int DLGID_END_GAME = 1;

	public const int DLGID_GOTO_TITLE = 100;

	public const int DLGID_REVIEW = 200;

	public const int DLGID_SCREEN_SHOT = 201;

	public const int DLGID_EXCHANGE_TICKET = 202;

	public int type_;

	private static readonly int[][] configData_;

	private const int MENU_SYSTEM = 0;

	private const int MENU_SAVE = 1;

	private const int MENU_CONFIG = 2;

	private const int MENU_TUTORIAL = 3;

	private const int MENU_RANKING = 4;

	private const int MENU_EXIT = 5;

	private const int MENU_CONTINUE = 6;

	private const int MENU_NEWGAME = 7;

	private const int MENU_DELETE = 8;

	private const int MENU_TITLE = 9;

	private const int MENU_BUILD = 10;

	private const int MENU_ACTION = 11;

	private const int MENU_RESIDENT = 12;

	private const int MENU_MAP = 13;

	private const int MENU_INFO = 14;

	private const int MENU_PURCHASE_ITEM = 15;

	private const int MENU_SCRATCH = 16;

	private const int MENU_RESEARCH = 17;

	private const int MENU_ENLARGE = 18;

	private const int MENU_RESIDENT_INVITE = 19;

	private const int MENU_ARROUND_INFO = 20;

	private const int MENU_BUILD_COMPANY = 21;

	private const int MENU_COMPANY_INFO = 22;

	private const int MENU_APART_INFO = 23;

	private const int MENU_RESIDENT_LIST = 24;

	private const int MENU_DICTIONARY = 25;

	private const int MENU_TROPHY = 26;

	private const int MENU_CONSULTATION = 27;

	private const int MENU_ZENTAI = 28;

	private const int MENU_ROOM_LIST = 29;

	private const int MENU_ITEM_USE = 30;

	private const int MENU_REVIEW = 32;

	private const int MENU_FRIEND = 33;

	private const int MENU_BONUS = 34;

	private const int MENU_TAPJOY = 36;

	private static readonly string[] MENU_STR;

	public const int HUMAN_MODE_SELECT_PAGE = 0;

	public const int HUMAN_MODE_CLOTH = 1;

	public const int HUMAN_MODE_PERSONAL = 2;

	public const int HUMAN_MODE_LEFT_ARROW = 3;

	public const int HUMAN_MODE_RIGHT_ARROW = 4;

	public int mode_;

	public const int SCRATCH_MODE_NORMAL = 0;

	public const int SCRATCH_MODE_RESULT = 1;

	public const int SCRATCH_MODE_FINISH = 2;

	public const int SCRATCH_MODE_KEZURU = 3;

	public const int HUMAN_PAGE_ABILITY = 0;

	public const int HUMAN_PAGE_FRIEND = 1;

	public const int HUMAN_PAGE_CLOTH = 2;

	public const int HUMAN_PAGE_PERSONAL = 3;

	private static string[] HUMANPAGE_NAME;

	public const int PERSONAL_PAGE_COURSE = 0;

	public const int PERSONAL_PAGE_JOB = 1;

	public const int PERSONAL_PAGE_TITLE = 2;

	public const int PERSONAL_PAGE_HOBBY = 3;

	public const string BUTTONSTR_HAI_IIE = "はい\tいいえ";

	public new const int TITLE_HEIGHT = 16;

	public int scrollMaximum_;

	public int scrollValue_;

	public bool untilActiveHide_;

	public int select_;

	private int select2_;

	private int[] selectPosition_;

	private int x_;

	private int y_;

	private new int loopCounter_;

	private int frame_;

	private int frame2_;

	private string name_;

	private TextLayout textLay_;

	private TextLayout textLay2_;

	private int[][] menus_;

	private string[] selectButtons_;

	public int value1_;

	public int value2_;

	public int value3_;

	public int count_;

	public GET_COIN_TYPE getCoinType_;

	public ShopButtons shopButtons_;

	public string text_;

	public string[] textAry_;

	private int textIdx_;

	private int pagesNum_;

	public int page_;

	public int humanCharaIndex_;

	private new SubForm dialog_;

	private string talkArg_;

	private int nextIndex_;

	public int humanIndex_;

	public Human human_;

	public MapChip mapchip_;

	public ItemData item_;

	public Character chara_;

	public ChipModel chipModel_;

	public Room room_;

	public int buildFrame_;

	public int workerFrame_;

	public int[] list1_;

	public int[] list2_;

	public int[] list3_;

	public int[][] qlist1_;

	public Vector ary1_;

	public Vector ary2_;

	public Vector ary3_;

	public bool[] selectList_;

	public Advertisement ad_;

	public int clothType_;

	public ClothData clothData_;

	public int head_;

	public int hair_;

	public int body_;

	public int hand_;

	public int foot_;

	public int shoe_;

	public int accessory1_;

	public int accessory2_;

	public int mouth_;

	public int eye_;

	public int scratchType_;

	public ScratchData scratchData_;

	private int[] values1_;

	private int[] values2_;

	private int[] values3_;

	private int[] values4_;

	private int[] values5_;

	private int[] values6_;

	public bool anim_;

	public int animFrame_;

	public int animFrame2_;

	public int animFrameEnd_;

	public int animState_;

	public bool popOK_;

	public CharacterEventData charaEventData_;

	public Consultation consul_;

	public Human human1_;

	public Human human2_;

	public IHuman iHuman1_;

	public IHuman iHuman2_;

	internal PresentData present_;

	internal PlaceData place_;

	private int researchCategory_;

	private Vector[] researchList_;

	public ResearchData research_;

	public int exchangeTicket_;

	public bool bExchangeMoney_;

	private const int SHOW_UPKEEP_H = 6;

	private const int SHOW_ITEM_H = 6;

	private const int SHOW_FACILITY_H = 6;

	private const int SHOW_RESIDENT_INVITE1 = 5;

	private const int SHOW_ROOM_LIST = 4;

	private const int SHOW_CHANGE_ROOM_H = 2;

	private const int SHOW_INVITE_RESULT = 3;

	private const int SHOW_PURCHASE_H = 6;

	private const int SHOW_RENT_REPORT_H = 3;

	private const int SHOW_COURSE_H = 5;

	private const int SHOW_TITLE_H = 6;

	private const int SHOW_HOBBY_H = 6;

	private const int SHOW_JOB_H = 6;

	private const int SHOW_OUTPLACE_H = 6;

	private const int SHOW_RANKING_V = 3;

	private const int SHOW_RESIDENT_H = 4;

	private const int SHOW_REQUEST_H = 6;

	public DelayEvent delayEvent_;

	private const int LIST_FILL_H = 14;

	private const int SHOW_TICKET_H = 6;

	private const int SHOW_KAKIN_LIST_H = 7;

	public const int EVENT_HAPPY = 0;

	public const int EVENT_UNHAPPY = 1;

	public const int EVENT_INVITE = 2;

	public const int EVENT_NEW_BUILD = 3;

	public const int EVENT_NEW_CHILD = 4;

	public const int EVENT_CHARACTER = 5;

	public const int EVENT_BG10 = 10;

	public const int EVENT_BG11 = 11;

	public const int EVENT_BG12 = 12;

	public const int EVENT_BG13 = 13;

	public const int EVENT_BG14 = 14;

	public const int EVENT_BG15 = 15;

	public const int EVENT_BG16 = 16;

	public const int EVENT_BG17 = 17;

	public const int EVENT_BG18 = 18;

	public const int EVENT_BG19 = 19;

	public const int EVENT_BG20 = 20;

	public const int EVENT_BG21 = 21;

	public const int EVENT_INSTALL_BONUS = 50;

	public const int EVENT_END = 100;

	private int[] eventIds_;

	private int[] eventAnim_;

	private string[] eventTexts_;

	private int jingle_;

	private const int RESEVENT_SEB_BG = 0;

	private const int RESEVENT_SEB_CHARA = 1;

	private const int RESEVENT_SEB_MINI = 2;

	private const int RESEVENT_SEB_TRUCK = 3;

	private const int RESEVENT_SEB_SOZAI = 4;

	private const int RESEVENT_SEB_RANKING = 7;

	private const int RESEVENT_SEB_BG10 = 10;

	private const int RESEVENT_SEB_BG11 = 11;

	private const int RESEVENT_SEB_BG12 = 12;

	private const int RESEVENT_SEB_BG13 = 13;

	private const int RESEVENT_SEB_BG14 = 14;

	private const int RESEVENT_SEB_BG15 = 15;

	private const int RESEVENT_SEB_BG16 = 16;

	private const int RESEVENT_SEB_BG17 = 17;

	private const int RESEVENT_SEB_BG18 = 18;

	private const int RESEVENT_SEB_INSTALL_BONUS_CAMPAIGN = 1;

	private const int RESEVENT_SEB_INSTALL_NEW = 2;

	private const int RESEVENT_SEB_INSTALL_KAIRO_WAIT = 3;

	private const int RESEVENT_SEB_INSTALL_SOFUKO_WAIT = 4;

	private ResourceManager[] resEvents_;

	private int saveState_;

	private const int NEWS_LINES = 6;

	private const int POINT_HAPPY = 0;

	private const int POINT_RESEARCH = 1;

	private const int POINT_TROPHY = 2;

	private const int POINT_END = 3;

	private long[] edPoints_;

	private long[] edEffectPoints_;

	private static readonly int[] POINT_ADD;

	private static readonly int[] POINT_MUL;

	private static readonly string[] POINT_STR;

	private static readonly string[] POINT_STR2;

	private static readonly int[] POINT_PAGE;

	private static readonly int[] POINT_LINES;

	private const int BCATEGORY_0 = 0;

	private const int BCATEGORY_1 = 1;

	private const int BCATEGORY_2 = 2;

	private const int BCATEGORY_3 = 3;

	private const int BCATEGORY_4 = 4;

	private const int BCATEGORY_5 = 5;

	private const int BCATEGORY_END = 6;

	public int buildCategory_;

	private int[][][] buildList_;

	public int dialogId_;

	public new int result_;

	public int arg1_;

	public int arg2_;

	public int wait_;

	private bool inputMode_;

	private int inputFig_;

	public const int BUILDUPMODE_SELECT = 0;

	public const int BUILDUPMODE_POWERUP = 1;

	public int buildupMode_;

	public int buildupValue_;

	private const int CHANGE_CLOTH_END_FRAME = 60;

	private const int USE_ITEM_END_FRAME = 60;

	private const int CLOTH_LEVEL_UP_END_FRAME = 60;

	private const int USE_BUILDING_END_FRAME = 30;

	private const int NEW_BUILDING_END_FRAME = 60;

	private const int SCRATCH_RESULT_END_FRAME = 60;

	private const int PLAY_BONUS_END_FRAME = 24;

	private const int PLAY_BONUS2_END_FRAME = 50;

	private const int GROWING_UP_SECOND_FRAME = 20;

	private const int MARRIAGE_END_FRAME1 = 20;

	private const int MARRIAGE_END_FRAME2 = 68;

	private const int MARRIAGE_END_FRAME3 = 116;

	private const int JOB_END_FRAME1 = 20;

	private const int JOB_END_FRAME2 = 40;

	private const int JOB_END_FRAME3 = 60;

	private const int JOB_END_FRAME4 = 80;

	private const int JOB_END_FRAME5 = 100;

	private const int JOB_END_FRAME6 = 132;

	private const int CHARAEVENT_PROPOSE_ANIM_FRAME0 = 40;

	private const int CHARAEVENT_PROPOSE_ANIM_FRAME1_START = 40;

	private const int CHARAEVENT_PROPOSE_ANIM_FRAME1_END = 240;

	private const int CHARAEVENT_PROPOSE_ANIM_FRAME2_START = 240;

	private const int CHARAEVENT_PROPOSE_ANIM_FRAME2_END = 300;

	private const int CHARAEVENT_PROPOSE_FRAME0 = 40;

	private const int CHARAEVENT_PROPOSE_FRAME1 = 100;

	private const int CHARAEVENT_PROPOSE_FRAME2 = 80;

	private const int CHARAEVENT_PROPOSE_FRAME3 = 60;

	private const int CHARAEVENT_PROPOSE_FRAME4 = 60;

	private const int CHARAEVENT_PROPOSE_FRAME5 = 60;

	private const int CHARAEVENT_PROPOSE_FRAME6 = 60;

	private const int ANIM_STATE_PROPOSE0 = 0;

	private const int ANIM_STATE_PROPOSE1 = 1;

	private const int ANIM_STATE_PROPOSE2 = 2;

	private const int ANIM_STATE_PROPOSE3 = 3;

	private const int ANIM_STATE_PROPOSE4 = 4;

	private const int ANIM_STATE_PROPOSE5 = 5;

	private const int ANIM_STATE_PROPOSE6 = 6;

	private const int CHARAEVENT_TITLE_FRAME0 = 40;

	private static readonly int CHARAEVENT_TITLE_FRAME1;

	private static readonly int CHARAEVENT_TITLE_FRAME2;

	private static readonly int CHARAEVENT_TITLE_FRAME3;

	private static readonly int CHARAEVENT_TITLE_FRAME4;

	private const int ANIM_STATE_TITLE0 = 0;

	private const int ANIM_STATE_TITLE1 = 1;

	private const int ANIM_STATE_TITLE2 = 2;

	private const int ANIM_STATE_TITLE3 = 3;

	private const int ANIM_STATE_TITLE4 = 4;

	private const int EXAMINATION_END_FRAME1 = 20;

	private const int EXAMINATION_FRAME_IN = 30;

	private const int EXAMINATION_FRAME_RESULT = 80;

	private const int EXAMINATION_FRAME_OUT = 30;

	private const int EXAMINATION_INTERVAL_FRAME = 140;

	private const int FACILITY_LEVELUP_END_FRAME = 60;

	private const int RANKING_END_FRAME0 = 8;

	private const int RANKING_END_FRAME1 = 28;

	private const int RANKING_END_FRAME2 = 36;

	private const int RANKING_END_FRAME3 = 92;

	private const int RANKING_END_FRAME4 = 148;

	private const int RANKING_END_FRAME5 = 204;

	private const int RANKING_END_FRAME6 = 260;

	private const int RANKING_DRAM_ROLL_START = 252;

	private const int RANKING_DRAM_ROLL_END = 312;

	private const int RANKING_RESULT_START = 312;

	private const int RANKING_RESULT_END = 336;

	private const int RANKING_EXPLODE_START = 336;

	private const int RANKING_EXPLODE_END = 344;

	private const int RANKING_TROPHY_START = 344;

	private const int RANKING_TROPHY_END = 352;

	private const int RANKING_END_FRAME7 = 332;

	private const int RANKING_END_FRAME8 = 388;

	private const int RANKING_END_FRAME9 = 444;

	private const int RANKING_END_FRAME10 = 500;

	private static readonly string[] RANKING_TEXT;

	private const int MAKET_ITEM_GET_END_FRAME = 25;

	private const int MAKET_ITEM_GET_END_FRAME2 = 50;

	private static int WINDOW_OFFSET_Y;

	private int processStep_;

	private const int CHECK_MARKET_LIST_STEP_CONNECT = 0;

	private const int CHECK_MARKET_LIST_STEP_LIST = 1;

	private const int CHECK_MARKET_LIST_STEP_REFLECTION = 2;

	private JThread th_;

	private Vector[] marketResult_;

	private const int USER_SEND_STEP_SELECT = 0;

	private const int USER_SEND_STEP_DATA_SEND = 1;

	private const int USER_SEND_STEP_MAIL = 2;

	private string sendName_;

	private string sendAsk_;

	private bool sendState_;

	private int sendStep_;

	private int sendErrCode_;

	private string passWord_;

	private string passDecode_;

	private const int RECOVERY_RECEIVE_STEP_ASK = 0;

	private const int RECOVERY_RECEIVE_STEP_CHECK = 1;

	private const int RECOVERY_RECEIVE_STEP_OVERWRITE = 2;

	private sbyte[] receiveData_;

	private const int TICKET_SHOP_GET_LIST = 0;

	private const int TICKET_SHOP_GREETING = 1;

	private const int TICKET_SHOP_BUY = 2;

	private const int TICKET_SHOP_MARKET_CHECK = 3;

	private const int TICKET_SHOP_GO_MARKET = 4;

	private const int TICKET_SHOP_MARKET_NOTES = 5;

	private string str_;

	internal static readonly int CONFIG_QUALITY;

	internal static readonly int CONFIG_SPEED;

	internal static readonly int CONFIG_BGM;

	internal static readonly int CONFIG_SE;

	internal static readonly int CONFIG_ORIENTATION;

	internal static readonly int CONFIG_KITAKU_HOUKOKU;

	internal static readonly string[] CONFIG_NAMES;

	internal static readonly string[][] CONFIG_VALUE_NAMES;

	internal static readonly int[] CONFIG_VALUES;

	internal static readonly bool[] CONFIG_VALUE_REVERSE;

	internal static readonly int[] CONFIG_VALUE_MAX;

	public long touchInvalidTime_;

	private JThread connThread_;

	private const int THSTATE_NONE = 0;

	private const int THSTATE_RUN = 1;

	private const int THSTATE_SUCCESS = 2;

	private const int THSTATE_FAILURE = 3;

	private int threadState_;

	public int totalPoint_;

	public int totalTicket_;

	private NewsBanner newsBanner_;

	private static int[] _arwPanelRect;

	private static int[] _selectPanelRect;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public void InitDialog(string text, string buttons)
	{
	}

	public static SubForm MakeDialog(string text, string buttons)
	{
		return null;
	}

	public static SubForm MakeDialog(string text)
	{
		return null;
	}

	public static SubForm MakeDialog(string text, string buttons, int defaultSelect)
	{
		return null;
	}

	public static SubForm MakeNoMymenu(string text)
	{
		return null;
	}

	public static SubForm MakeWait(int wait)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int msgId, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int characterIndex, string text, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkHuman(int msgId, int humanIndex, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkIrai(int msgId, int characterIndex, string arg)
	{
		return null;
	}

	public static SubForm MakeEvent(string var_event, string arg)
	{
		return null;
	}

	public static SubForm MakeNews(int id, string arg)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public bool Init2()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void _draw1(Graphics g)
	{
	}

	private void _draw2(Graphics g)
	{
	}

	private void _draw3(Graphics g)
	{
	}

	private void _draw4(Graphics g)
	{
	}

	private void _draw5(Graphics g)
	{
	}

	private void _draw6(Graphics g)
	{
	}

	private void _draw7(Graphics g)
	{
	}

	private void _draw8(Graphics g)
	{
	}

	private void _draw9(Graphics g)
	{
	}

	private void _draw10(Graphics g)
	{
	}

	private void _draw11(Graphics g)
	{
	}

	private void _draw12(Graphics g)
	{
	}

	private void _draw13(Graphics g)
	{
	}

	private int[] DrawArrowPanel(Graphics g, int x, int y, int frame, bool select)
	{
		return null;
	}

	private int[] DrawArrowPanel(Graphics g, int x, int y, int frame, bool select, bool resident)
	{
		return null;
	}

	private int[] DrawSelectPanel(Graphics g, string caption, int x, int y, bool select, bool enable, bool focus)
	{
		return null;
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public bool Update1()
	{
		return false;
	}

	private bool Update2()
	{
		return false;
	}

	private bool Update3()
	{
		return false;
	}

	private bool Update4()
	{
		return false;
	}

	private bool Update5()
	{
		return false;
	}

	private bool Update6()
	{
		return false;
	}

	private bool Update7()
	{
		return false;
	}

	private bool Update8()
	{
		return false;
	}

	private bool Update9()
	{
		return false;
	}

	private void ScrollControl(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax, int value)
	{
	}

	private void DrawScroll(Graphics g, int[] wnd, int num, int showMax, int expand)
	{
	}

	private void DrawScroll(Graphics g, int[] wnd, int num, int showMax, int expand, int value)
	{
	}

	private void DrawHorizontalScroll(Graphics g, int[] wnd, int y, int num, int showMax)
	{
	}

	private void AddMenu(int menuId, int state)
	{
	}

	private void DrawMenu(Graphics g, int type)
	{
	}

	private int[] FrameMenu()
	{
		return null;
	}

	private int[] FrameMenu(int backResult)
	{
		return null;
	}

	private void SetEvent(int index)
	{
	}

	public void DrawInputValue(Graphics g, int right, int top, int value, bool inputMode, bool active, int color, int fig)
	{
	}

	public bool IsMenu()
	{
		return false;
	}

	public new static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public new static int GetBoxFooterY(int boxBottom)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, TextFormat tf, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, TextFormat tf, string str, int x, int y, int w, int anchor, bool active, bool cursor)
	{
		return null;
	}

	private void DrawMeter(Graphics g, int x, int y, int value, int max)
	{
	}

	private void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum)
	{
	}

	private void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool rev)
	{
	}

	public override bool CheckMainWindow()
	{
		return false;
	}

	private void DrawParametarMetar(Graphics g, int x, int y, int v, int max)
	{
	}

	private void DrawParametarMetar(Graphics g, int x, int y, int v1, int v2, int max, int grade)
	{
	}

	private void DrawHappyGauge(Graphics g, int drawX, int drawY, int happy)
	{
	}

	public void SetSoftlabel()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	private int GetMenuStepY()
	{
		return 0;
	}

	public int Tv(int type, int value)
	{
		return 0;
	}

	public static void FillRect(Graphics g, int x, int y, int w, int h, int[] startColor, int[] endColor, int step)
	{
	}

	private void DrawFAQFrame(Graphics g, int x, int y)
	{
	}

	public int GetLoopCounter()
	{
		return 0;
	}

	public void DrawFukidashiString(Graphics g, int x, int y, int frame, string txt)
	{
	}

	public void DrawFukidashiString2(Graphics g, int x, int y, int frame, string txt)
	{
	}

	private bool IsPassOneDay()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static SubForm CreateBonusOldPurchase(int value)
	{
		return null;
	}

	private void InitBonusOldPurchase()
	{
	}

	private bool ProBonusOldPurchase()
	{
		return false;
	}

	private void DrawBonusOldPurchase(Graphics g)
	{
	}

	public new void SetSoftLabel(string left, string right, string soft3 = null, string soft4 = null)
	{
	}

	public new bool Pop()
	{
		return false;
	}

	public static SubForm CreateDialog(string text)
	{
		return null;
	}

	public static SubForm CreateDialog(string text, string buttons, int defaultSelect, string title)
	{
		return null;
	}

	public bool StartDialogNoMoney(long needMoney)
	{
		return false;
	}

	public void StartDialogNoReserchPoint(int researchPoint)
	{
	}

	public static SubForm MakeDialogExchangeMoney(long needMoney)
	{
		return null;
	}

	public MyFormBase GetDialogExchangeMoneyFromCoin(int exchangeTicket, bool bExchangeMoney)
	{
		return null;
	}
}
