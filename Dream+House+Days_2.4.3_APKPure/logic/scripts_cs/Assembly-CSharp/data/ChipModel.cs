using java.io;
using main;

namespace data;

public class ChipModel : BaseData
{
	public static AppData apdat_;

	public int sort_;

	public string name_;

	public int type_;

	public int category_;

	public int seb_;

	public int[][] structureTest_;

	public int frame_;

	public int queueType_;

	public int[][] structure_;

	public int[][] structureFrame_;

	public int[][] placements_;

	public int dir_;

	public int sizeWidth_;

	public int sizeHeight_;

	public int depth_;

	public int height_;

	public int rent_;

	public int comfortable_;

	public int brain_;

	public int taste_;

	public int motion_;

	public int popular_;

	public int haveNum_;

	public string explain_;

	public int cost_;

	public int price_;

	public int upkeep_;

	public int removal_;

	public int buildWait_;

	public int earnings_;

	public int stamina_;

	public int staminaRange_;

	public int research_;

	public int researchRange_;

	public int happy_;

	public int happyRange_;

	public int outGauge_;

	public int outGaugeRange_;

	public int satisfaction_;

	public int earningsMax_;

	public int hobby_;

	public int hobbyPoint_;

	public int hobbyRange_;

	public int[] levelUp_;

	public int levelUpBonus_;

	public int noroiCount_;

	public int noroi_;

	public int buildGround_;

	public int jointMapChip_;

	public int parentMapChip_;

	public int[][] removalTermScript_;

	public int obstacleDir_;

	public int rotateFlag_;

	public int wallId_;

	public int door_;

	public int sebWallBeam_;

	public int sebSpeed_;

	public int wallLeftType_;

	public int wallUpType_;

	public int[] sebUse_;

	public int chipType_;

	public int bonusEarnings_;

	public int buildCount_;

	public int useNum_;

	public bool new_;

	public int level_;

	private int itemBrain_;

	private int itemTaste_;

	private int itemMotion_;

	private int itemPopular_;

	private int itemRent_;

	private int itemComfortable_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int CATEGORY_00 = 0;

	public const int CATEGORY_01 = 1;

	public const int CATEGORY_02 = 2;

	public const int CATEGORY_03 = 3;

	public const int CATEGORY_04 = 4;

	public const int CATEGORY_05 = 5;

	public const int FLAG_INIT = 1;

	public const int FLAG_LOWEST = 2;

	public const int FLAG_WALK = 4;

	public const int FLAG_EXPOSURE = 8;

	public const int FLAG_DESTRUCT = 16;

	public const int FLAG_SELECT = 32;

	public const int FLAG_UNIQUE = 64;

	public const int FLAG_MERGE = 128;

	public const int FLAG_CONTINUE = 256;

	public const int FLAG_LIGHT = 512;

	public const int FLAG_BUILDING = 1024;

	public const int FLAG_GROUND = 2048;

	public const int FLAG_DESTRUCT_DUST = 4096;

	public const int FLAG_LAMP = 8192;

	public const int FLAG_INDOOR = 16384;

	public const int FLAG_VISIT = 32768;

	public const int FLAG_ROAD_CHECK = 65536;

	public const int FLAG_BUILD_ENABLE = 131072;

	public const int FLAG_ROAD = 262144;

	public const int FLAG_COUNT = 524288;

	public const int FLAG_GARDEN = 1048576;

	public const int FLAG_FLOOR = 2097152;

	public const int FLAG_WALL = 4194304;

	public const int FLAG_WALL_OUTSIDE = 8388608;

	public const int FLAG_ROOM_DOOR = 16777216;

	public const int FLAG_MAT = 33554432;

	public const int FLAG_ENTRANCE = 67108864;

	public const int FLAG_USE_CHILD_CHIP = 134217728;

	public const int FLAG_PET_OK = 268435456;

	public const int FLAG_BUILD_FLOOR = 536870912;

	public const int FLAG_ROOM_DEFINE = 1073741824;

	public const uint FLAG_WALL_DECO = 2147483648u;

	public const int OBSTACLE_UP = 1;

	public const int OBSTACLE_RIGHT = 2;

	public const int OBSTACLE_DOWN = 4;

	public const int OBSTACLE_LEFT = 8;

	public const int OBSTACLE_ALL = 15;

	public const int TYPE_GATE = 0;

	public const int TYPE_WALL = 1;

	public const int TYPE_ENTRANCE = 2;

	public const int TYPE_ENTRANCE_INSIDE = 3;

	public const int TYPE_ENTRANCE_OUTSIDE = 4;

	public const int TYPE_FLOOR = 5;

	public const int TYPE_FLOOR_ENTRANCE = 6;

	public const int TYPE_VERANDA_GROUND = 7;

	public const int TYPE_PASSAGE0 = 8;

	public const int TYPE_PASSAGE1 = 9;

	public const int TYPE_BED = 10;

	public const int TYPE_EXIT = 11;

	public const int TYPE_EXIT_INSIDE = 12;

	public const int TYPE_EXIT_OUTSIDE = 13;

	public const int TYPE_WINDOW = 14;

	public const int TYPE_SUISOU = 15;

	public const int TYPE_SHOWER = 16;

	public const int TYPE_CHAIR = 17;

	public const int TYPE_SOFA = 18;

	public const int TYPE_BABY_BED = 19;

	public const int TYPE_DOOR = 20;

	public const int TYPE_PET_BED = 21;

	public const int TYPE_SEASON = 22;

	public const int TYPE_ZABUTON = 23;

	public const int DATA_BATH_GENDER = 0;

	public const int DATA_BATH_CAPACITY = 1;

	public const int DATA_BATHHOUSE_GENDER = 0;

	public const int AFFINITY_UNIT = 5;

	public const int AFFINITY_MAX = 50;

	public const int ROTATE_FLAG_UP = 1;

	public const int ROTATE_FLAG_RIGHT = 2;

	public const int ROTATE_FLAG_DOWN = 4;

	public const int ROTATE_FLAG_LEFT = 8;

	public const int ROTATE_COUNT = 4;

	public const int ANIM_TYPE_STAND = 0;

	public const int ANIM_TYPE_DRINK = 1;

	public const int ANIM_TYPE_WALK = 2;

	public const int ANIM_TYPE_HAND_SHAKE = 3;

	public const int ANIM_TYPE_UNIQUE = 99;

	public const int CHIP_KOUZI = 0;

	public const int CHIP_GROUND = 11;

	public const int CHIP_TATAMI_JOINT = 27;

	public const int CHIP_VERANDA_GROUND = 12;

	public const int CHIP_VERANDA = 38;

	public const int CHIP_FLOOR09_JOINT = 28;

	public const int CHIP_FLOOR_BOARD = 14;

	public const int CHIP_ENTRANCE0 = 35;

	public const int CHIP_ENTRANCE1 = 36;

	public const int CHIP_ENTRANCE2 = 37;

	public const int CHIP_PASSAGE0 = 15;

	public const int CHIP_PASSAGE1 = 16;

	public const int CHIP_BUILD_DOOR = 17;

	public const int CHIP_WALL_PASSAGE00A = 48;

	public const int CHIP_WALL_PASSAGE00B = 5;

	public const int CHIP_VERANDA_WALL2 = 50;

	public const int CHIP_VERANDA_WALL3 = 51;

	public const int CHIP_VERANDA_WALL20 = 232;

	public const int CHIP_VERANDA_WALL30 = 233;

	public const int CHIP_WALL_OUTDOOR = 52;

	public const int CHIP_SENMENDAI = 80;

	public const int CHIP_ZABUTON = 87;

	public const int CHIP_KUSSYON = 86;

	public const int CHIP_TYABUDAI = 96;

	public const int CHIPO_SENMENDAI = 117;

	public const int CHIP_HINOKI = 145;

	public const int CHIP_JAGUZI = 250;

	public const int CHIP_IKE = 146;

	public const int CHIP_SOFA_L = 143;

	public const int CHIP_ENTRANCE_LEFT = 60;

	public const int CHIP_ENTRANCE_LEFT_OUTSIDE = 61;

	public const int CHIP_ENTRANCE_LEFT_INSIDE = 62;

	public const int CHIP_ENTRANCE_RIGHT = 63;

	public const int CHIP_ENTRANCE_RIGHT_OUTSIDE = 64;

	public const int CHIP_ENTRANCE_RIGHT_INSIDE = 65;

	public const int CHIP_ENTRANCE_DOWN = 66;

	public const int CHIP_ENTRANCE_DOWN_OUTSIDE = 67;

	public const int CHIP_ENTRANCE_DOWN_INSIDE = 68;

	public const int CHIP_EXIT_UP = 7;

	public const int CHIP_EXIT_UP_INSIDE = 8;

	public const int CHIP_EXIT_UP_OUTSIDE = 9;

	public const int CHIP_EXIT_DOWN_BUILDMODEL = 209;

	public const int CHIP_EXIT_DOWN = 210;

	public const int CHIP_EXIT_DOWN_INSIDE = 211;

	public const int CHIP_EXIT_DOWN_OUTSIDE = 212;

	public const int CHIP_EXIT_LEFT = 213;

	public const int CHIP_EXIT_LEFT_INSIDE = 214;

	public const int CHIP_EXIT_LEFT_OUTSIDE = 215;

	public const int CHIP_EXIT_RIGHT_BUILDMODEL = 216;

	public const int CHIP_EXIT_RIGHT = 217;

	public const int CHIP_EXIT_RIGHT_INSIDE = 218;

	public const int CHIP_EXIT_RIGHT_OUTSIDE = 219;

	public const int CHIP_WALL_EXIT_LEFT = 230;

	public const int CHIP_WALL_EXIT_UP = 231;

	public const int CHIP_KOTATSU = 141;

	public const int CHIP_KITCHEN0_H = 120;

	public const int CHIP_KITCHEN0_V = 321;

	public const int CHIP_KITCHEN1_H = 136;

	public const int CHIP_KITCHEN1_V = 322;

	public const int CHIP_SHAWA_H = 122;

	public const int CHIP_SHAWA_V = 323;

	public const int CHIP_BATH_H = 121;

	public const int CHIP_BATH_V = 324;

	public const int CHIP_TABLE1_H = 124;

	public const int CHIP_TABLE1_V = 325;

	public const int CHIP_TABLE2_H = 125;

	public const int CHIP_TABLE2_V = 326;

	public const int CHIP_TABLE3_H = 132;

	public const int CHIP_TABLE3_V = 327;

	public const int CHIP_OSHIIRE1_H = 127;

	public const int CHIP_OSHIIRE1_V = 328;

	public const int CHIP_OSHIIRE2_H = 128;

	public const int CHIP_OSHIIRE2_V = 329;

	public const int CHIP_GENKAN_H = 129;

	public const int CHIP_GENKAN_V = 330;

	public const int CHIP_SOFA1_H = 123;

	public const int CHIP_SOFA1_V = 331;

	public const int CHIP_SOFA2_H = 135;

	public const int CHIP_SOFA2_V = 332;

	public const int CHIP_SOFA3_H = 130;

	public const int CHIP_SOFA3_V = 333;

	public const int CHIP_SOFA4_H = 133;

	public const int CHIP_SOFA4_V = 334;

	public const int CHIP_SOFA5_H = 134;

	public const int CHIP_SOFA5_V = 335;

	public const int CHIP_BENCH_H = 126;

	public const int CHIP_BENCH_V = 336;

	public const int CHIP_TYABUDAI_SET_U = 258;

	public const int CHIP_TYABUDAI_SET_R = 337;

	public const int CHIP_TYABUDAI_SET_D = 338;

	public const int CHIP_TYABUDAI_SET_L = 339;

	public const int CHIP_BENKYOU_SET_U = 259;

	public const int CHIP_BENKYOU_SET_R = 340;

	public const int CHIP_BENKYOU_SET_D = 341;

	public const int CHIP_BENKYOU_SET_L = 342;

	public const int CHIP_JUKEN_SET_U = 260;

	public const int CHIP_JUKEN_SET_R = 343;

	public const int CHIP_JUKEN_SET_D = 344;

	public const int CHIP_JUKEN_SET_L = 345;

	public const int CHIP_GYOUMU_SET_U = 261;

	public const int CHIP_GYOUMU_SET_R = 346;

	public const int CHIP_GYOUMU_SET_D = 347;

	public const int CHIP_GYOUMU_SET_L = 348;

	public const int CHIP_YUUGA_SET_U = 262;

	public const int CHIP_YUUGA_SET_R = 349;

	public const int CHIP_YUUGA_SET_D = 350;

	public const int CHIP_YUUGA_SET_L = 351;

	public const int CHIP_SOFA_SET_H = 201;

	public const int CHIP_SOFA_SET_V = 352;

	public const int CHIP_DINING_SET_H = 202;

	public const int CHIP_DINING_SET_V = 353;

	public const int CHIP_GOUKA_SET_H = 205;

	public const int CHIP_GOUKA_SET_V = 354;

	public const int CHIP_TV_H = 131;

	public const int CHIP_TV_V = 355;

	public const int CHIP_YOKUSHITSU_SET_U = 263;

	public const int CHIP_YOKUSHITSU_SET_R = 356;

	public const int CHIP_YOKUSHITSU_SET_D = 357;

	public const int CHIP_YOKUSHITSU_SET_L = 358;

	public const int CHIP_VENDING = 83;

	public const int SEB_BASE00 = 7;

	public const int SEB_FLOOR09_JOINT = 32;

	public const int SEB_WALL_OUT_U = 67;

	public const int ID_DOOR_PASSAGE01 = 312;

	public const int ID_DOOR_VERANDA = 314;

	public const int WALL_NONE = 0;

	public const int WALL_UP = 1;

	public const int WALL_LEFT = 2;

	public const int DOOR_UP = 4;

	public const int DOOR_LEFT = 8;

	public const int WALL_DOOR = 12;

	public const int BUILDGROUND_PASSAGE = 1;

	public const int BUILDGROUND_GROUND = 2;

	public const int BUILDGROUND_VERANDA = 4;

	public const int BUILDGROUND_FLOOR = 8;

	public ChipModel()
	{
	}

	public ChipModel(int no, string src)
	{
	}

	public void Load(int no, string src)
	{
	}

	public bool CheckStructure()
	{
		return false;
	}

	public void NewGame()
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
	}

	public bool IsWallDeco()
	{
		return false;
	}

	public int GetNextLevelUp()
	{
		return 0;
	}

	public int GetLevel()
	{
		return 0;
	}

	public void CountUseNum()
	{
	}

	public int GetBrain()
	{
		return 0;
	}

	public int GetBrain(bool bonus)
	{
		return 0;
	}

	public int GetBonusBrain()
	{
		return 0;
	}

	public int GetTaste()
	{
		return 0;
	}

	public int GetTaste(bool bonus)
	{
		return 0;
	}

	public int GetBonusTaste()
	{
		return 0;
	}

	public int GetMotion()
	{
		return 0;
	}

	public int GetMotion(bool bonus)
	{
		return 0;
	}

	public int GetBonusMotion()
	{
		return 0;
	}

	public int GetPopular()
	{
		return 0;
	}

	public int GetPopular(bool bonus)
	{
		return 0;
	}

	public int GetBonusPopular()
	{
		return 0;
	}

	public int GetRent()
	{
		return 0;
	}

	public int GetRent(bool bonus)
	{
		return 0;
	}

	public int GetBonusRent()
	{
		return 0;
	}

	public int GetComfortable()
	{
		return 0;
	}

	public int GetComfortable(bool bonus)
	{
		return 0;
	}

	public int GetBonusComfortable()
	{
		return 0;
	}

	public void AddItemBrain(int add)
	{
	}

	public void AddItemTaste(int add)
	{
	}

	public void AddItemMotion(int add)
	{
	}

	public void AddItemPopular(int add)
	{
	}

	public void AddItemRent(int add)
	{
	}

	public void AddItemComfortable(int add)
	{
	}

	public bool IsRotate()
	{
		return false;
	}

	public int GetModelCount()
	{
		return 0;
	}

	public int GetBrain2()
	{
		return 0;
	}

	public int GetTaste2()
	{
		return 0;
	}

	public int GetMotion2()
	{
		return 0;
	}

	public int GetPopular2()
	{
		return 0;
	}

	public int GetComfortable2()
	{
		return 0;
	}

	public int GetRent2()
	{
		return 0;
	}
}
