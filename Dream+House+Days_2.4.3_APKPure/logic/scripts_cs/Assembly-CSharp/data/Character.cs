using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class Character : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int type_;

	public int[] group_;

	public int job_;

	public int generation_;

	public int gender_;

	public int head_;

	public int clothHair_;

	public int clothBody_;

	public int clothFoot_;

	public int clothShoe_;

	public int clothAccessory1_;

	public int clothAccessory2_;

	public int talk_;

	public int physique_;

	public int height_;

	public int[] advertisements_;

	public int rent_;

	public int comfortable_;

	public int brain_;

	public int taste_;

	public int motion_;

	public int popular_;

	public const int NUDE_HAND = 0;

	public const int NUDE_HAIR = -1;

	public const int NUDE_HEAD = 0;

	public const int NUDE_BODY = 15;

	public const int NUDE_FOOT = 0;

	public const int NUDE_MOUTH = -1;

	public const int NUDE_EYE = -1;

	public const int NUDE_SHOE = -1;

	public const int NUDE_ACCESSORY = -1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_INIT_CUSTOMER = 2;

	public const int FLAG_LOVER = 4;

	public const int FLAG_ASOBIKATA = 8;

	public const int FLAG_TITLE = 16;

	public const int ESTIMATION_MAX = 5;

	public const int TYPE_NORMAL = 0;

	public const int TYPE_BABY = 1;

	public const int TYPE_YOUZI = 2;

	public const int TYPE_CHILD_MALE = 3;

	public const int TYPE_CHILD_FEMALE = 4;

	public const int TYPE_PET = 5;

	public const int TYPE_SENIOR_MALE = 6;

	public const int TYPE_SENIOR_FEMALE = 7;

	public const int TYPE_OTHER = 8;

	public const int ID_DOG = 88;

	public const int ID_CAT = 89;

	public const int ID_PIG = 90;

	public const int ID_KAIROKUN = 91;

	public const int ID_CHINPANG = 92;

	public const int ID_KUMAX = 93;

	public const int ID_WAIROKUN = 94;

	public const int ID_URAMESHI = 95;

	public const int ID_AHIRU = 96;

	public const int ID_SOHUKO = 97;

	public const int ID_PANDA = 98;

	public const int ID_ARUPAKA = 99;

	public const int GENDER_MALE = 0;

	public const int GENDER_FEMALE = 1;

	public const int GENDER_ALL = 2;

	public const int PHYSIQUE_NORMAL = 0;

	public const int PHYSIQUE_CHILD = 1;

	public const int PHYSIQUE_PET = 2;

	public const int PHYSIQUE_BABY = 3;

	public const int PHYSIQUE_YOUZI = 4;

	public const int PHYSIQUE_SENIOR = 5;

	public const int POPULARITY_MAX = 100;

	public const int SPEVTTIMING_FACILITY = 0;

	public const int SPEVTTIMING_CHECKOUT = 1;

	public static readonly string[] GENDER_TEXT;

	public const int RESIDENT_HISYO = -2;

	public const int RESIDENT_PRESIDENT = -3;

	public const int GENERATION_BABY = 0;

	public const int GENERATION_YOUZI = 1;

	public const int GENERATION_CHILD = 2;

	public const int GENERATION_STUDENT = 3;

	public const int GENERATION_ADULT = 4;

	public const int GENERATION_SENIOR = 5;

	public const int GENERATION_END = 7;

	public static readonly int[] GENERATION_HEIGHT;

	public static readonly int[] GENERATION_PHYSIQUE;

	public static readonly string[] GENERATION_NAME;

	public static readonly int[] GENERATION_AGE;

	public const int NAME_PATTERN_FIRST = 0;

	public const int NAME_PATTERN_LAST = 1;

	public Character()
	{
	}

	public Character(int id, string src)
	{
	}

	public void NewGame()
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public JobData GetJob()
	{
		return null;
	}

	public void Draw(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public static int GetHeight(int physique, int generation)
	{
		return 0;
	}

	public int GetAge()
	{
		return 0;
	}

	public static int GetGeneration(int age)
	{
		return 0;
	}

	public static string GetGenerationName(int age)
	{
		return null;
	}

	public string MakeFirstName(int getnder)
	{
		return null;
	}

	public string MakeLastName(int gender)
	{
		return null;
	}

	public static Vector<string> GetNames(int pattern, int gender)
	{
		return null;
	}
}
