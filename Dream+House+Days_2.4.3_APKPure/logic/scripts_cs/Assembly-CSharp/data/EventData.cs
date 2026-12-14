namespace data;

public class EventData : BaseData
{
	public const int TERM_NG = 0;

	public const int TERM_MONEY = 1;

	public const int TERM_EVENT = 2;

	public const int TERM_YEAR = 3;

	public const int TERM_SEASON = 4;

	public const int TERM_DAY = 5;

	public const int TERM_HOUR = 6;

	public const int TERM_BUILD_NUM = 9;

	public const int TERM_PURCHASE = 10;

	public const int TERM_CHIP_NUM = 12;

	public const int TERM_RENT = 13;

	public const int TERM_COMFORTABLE = 14;

	public const int TERM_INCOME = 15;

	public const int TERM_RESEARCH_POINT = 16;

	public const int TERM_TICKET = 17;

	public const int TERM_RESIDENT_NUM = 18;

	public const int TERM_PET_NUM = 19;

	public const int TERM_TROPHY_NUM = 20;

	public const int TERM_JOB_NUM = 21;

	public const int TERM_CLOTH_NUM = 22;

	public const int TERM_CHIP_FIND_NUM = 23;

	public const int TERM_ITEM_FIND_NUM = 24;

	public const int TERM_ENLARGE_NUM = 25;

	public const int TERM_MONEY_UNDER = 26;

	public const int TERM_RESEARCH_POINT_UNDER = 27;

	public const int TERM_TICKET_UNDER = 28;

	public const int TERM_FIND_CHIP = 30;

	public const int TERM_FIND_ITEM = 31;

	public const int TERM_FIND_CLOTH = 32;

	public const int TERM_FIND_JOB = 33;

	public const int TERM_FIND_ADVERTISEMENT = 34;

	public const int TERM_FIND_COURSE = 35;

	public const int TERM_FIND_HOBBY = 36;

	public const int TERM_FIND_TITLE = 37;

	public const int TERM_FIND_SCRATCH = 38;

	public const int TERM_FIND_RESEARCH = 39;

	public const int TERM_FIND_CUSTOMERZONE = 40;

	public const int TERM_FIND_CHARACTER = 41;

	public const int TERM_CHARA_BRAIN = 45;

	public const int TERM_CHARA_TASTE = 46;

	public const int TERM_CHARA_MOTION = 47;

	public const int TERM_CHARA_POPULAR = 48;

	public const int TERM_CHARA_GENERATION = 49;

	public const int TERM_EQUIP_JOB = 50;

	public const int TERM_EQUIP_COURSE = 51;

	public const int TERM_EQUIP_HOBBY = 52;

	public const int TERM_EQUIP_TITLE = 53;

	public const int TERM_MASTERY_HOBBY = 55;

	public const int TERM_SCHOOL_LEVEL = 56;

	public const int TERM_JOB_LEVEL = 57;

	public const int TERM_RESIDENT_BRAIN = 60;

	public const int TERM_RESIDENT_TASTE = 61;

	public const int TERM_RESIDENT_MOTION = 62;

	public const int TERM_RESIDENT_POPULAR = 63;

	public const int TERM_HOBBY_NUM = 64;

	public const int TERM_TITLE_NUM = 65;

	public const int TERM_TITLE_NUM2 = 66;

	public const int TERM_RANKING_TOP = 67;

	public const int TERM_ACTION_COUNT = 70;

	public const int TERM_HAPPY = 71;

	public const int TERM_UPKEEP = 72;

	public const int TERM_MAP3 = 73;

	public const int TERM_MAP3_NOT = 74;

	public const int SCR_MONEY = 0;

	public const int SCR_EVENT = 1;

	public const int SCR_TALK = 2;

	public const int SCR_NEWS = 3;

	public const int SCR_EVTMSG = 4;

	public const int SCR_DELAY = 5;

	public const int SCR_WAIT = 6;

	public const int SCR_RESEARCH_POINT = 7;

	public const int SCR_TICKET = 8;

	public const int SCR_ITEM = 9;

	public const int SCR_EXEC_RESEARCH = 10;

	public const int SCR_EXEC_PURCHASE_LOT = 11;

	public const int SCR_EXEC_ENABLE_PET = 12;

	public const int SCR_EXEC_ENABLE_MULTI = 13;

	public const int SCR_EXEC_ENABLE_CHILD = 14;

	public const int SCR_EXEC_GROWING_UP = 15;

	public const int SCR_EXEC_CHARENGE_JOB = 16;

	public const int SCR_EXEC_MARRIAGE = 17;

	public const int SCR_EXEC_BORN = 18;

	public const int SCR_EXEC_CHIPMODEL_LEVELUP = 19;

	public const int SCR_FIND_CHIP = 20;

	public const int SCR_FIND_ITEM = 21;

	public const int SCR_FIND_CLOTH = 22;

	public const int SCR_FIND_JOB = 23;

	public const int SCR_FIND_ADVERTISEMENT = 24;

	public const int SCR_FIND_COURSE = 25;

	public const int SCR_FIND_HOBBY = 26;

	public const int SCR_FIND_TITLE = 27;

	public const int SCR_FIND_SCRATCH = 28;

	public const int SCR_FIND_RESEARCH = 29;

	public const int SCR_FIND_CUSTOMERZONE = 30;

	public const int SCR_FIND_CHARACTER = 31;

	public const int SCR_FIND_CLOTH_SCRATCH = 32;

	public const int SCR_FIND_COMBINATION = 33;

	public const int SCR_BUY_COMBINATION = 34;

	public const int SCR_EXEC_CHANGE_JOB = 35;

	public const int SCR_EXEC_CHANGE_HOBBY = 36;

	public const int SCR_EXEC_SCRATCH = 38;

	public const int SCR_EXEC_GOLD_SCRATCH = 39;

	public const int SCR_EXEC_TALK_RESIDENT = 40;

	public const int SCR_EXEC_FINISH_CHALLENGE = 41;

	public const int SCR_EXEC_ENLARGE = 42;

	public const int SCR_FIND_OUTPLACE = 44;

	public const int SCR_EXEC_ITEM_LEVELUP = 45;

	public const int SCR_ENLARGE_MENU_ON = 47;

	public const int SCR_RESEARCH_MENU_ON = 48;

	public const int SCR_ITEM_MENU_ON = 49;

	public const int SCR_FIND_MAP_GROUP = 51;

	public const int SCR_FIND_PERSONALITY = 52;

	public const int SCR_EXEC_HIKITSUGI_DATA = 54;

	public const int SCR_EXEC_HIGH_SPEED_ON = 55;

	public const int SCR_EXEC_RESEARCH_SPEED_UP = 56;

	public const int SCR_EXEC_LEVEL_UP = 57;

	public const int SCR_EXEC_RENAI = 58;

	public const int SCR_EXEC_WAKAGAERI = 59;

	public const int SCR_EXEC_CM_DELETE = 60;

	public const int SCR_EXEC_TICKET_SHOP_ON = 61;

	public const int SCR_EXEC_HIKITSUGI_ON = 62;

	public const int SCR_EXEC_FIND_RESIDENT_LOVER = 63;

	public const int SCR_EXEC_CHANGE_JOB_HIGH_RANK = 65;

	public string name_;

	public int type_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public static string[] stringTable_;

	public EventData()
	{
	}

	public EventData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static int[][] ReadScript(string source)
	{
		return null;
	}

	public static bool CheckScript(int[][] script, int scrId)
	{
		return false;
	}

	public static int Search(EventData[] events, int id)
	{
		return 0;
	}

	public static void LoadStringTable(string src)
	{
	}

	public void NewGame()
	{
	}
}
