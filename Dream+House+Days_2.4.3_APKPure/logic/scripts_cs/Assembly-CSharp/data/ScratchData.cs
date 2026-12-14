using java.io;
using main;

namespace data;

public class ScratchData : BaseData
{
	public static AppData apdat_;

	public int type_;

	public int ratio_;

	public int[][] execsScript_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int TYPE_GOLD = 0;

	public const int TYPE_NORMAL = 1;

	public const int TYPE_ALL = 2;

	public const int PREMIUM_TYPE_HAZURE = 0;

	public const int PREMIUM_TYPE_ITEM = 1;

	public const int PREMIUM_TYPE_CHIPMODEL = 2;

	public const int PREMIUM_TYPE_CLOTH = 3;

	public const int PREMIUM_TYPE_JOB = 4;

	public const int PREMIUM_TYPE_MONEY = 5;

	public const int PREMIUM_TYPE_RESEARCH = 6;

	public const int PREMIUM_TYPE_TICKET = 7;

	public const int PREMIUM_TYPE_CHARACTER = 8;

	public const int FLAG_INIT = 1;

	public const int FLAG_HAZURE = 2;

	public const int CLOTH_RARE = 0;

	public const int CLOTH_NORMAL = 1;

	public const int CLOTH_ALL = 2;

	public int getNum_;

	public ScratchData()
	{
	}

	public ScratchData(string src)
	{
	}

	public void Load(string src)
	{
	}

	private void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public string GetName(int index)
	{
		return null;
	}

	public int GetPremiumType()
	{
		return 0;
	}

	public int GetPremiumValue()
	{
		return 0;
	}

	public void Result(int[] argi)
	{
	}

	public bool IsClothRare()
	{
		return false;
	}

	public bool IsClothNormal()
	{
		return false;
	}

	public bool IsClothAll()
	{
		return false;
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void NewGame()
	{
	}
}
