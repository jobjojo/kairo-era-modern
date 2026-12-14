using java.io;
using main;

namespace data;

public class ResearchData : BaseData
{
	public static AppData apdat_;

	public int sort_;

	public string name_;

	public int category_;

	public int type_;

	public string explain_;

	public int cost_;

	public int research_;

	public int period_;

	public int finishHour_;

	public int icon_;

	public int[][] execsScript_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_FINISH = 2;

	public int state_;

	public bool new_;

	public const int CATEGORY_ALL = 0;

	public const int CATEGORY_ROOM = 1;

	public const int CATEGORY_FACILITY = 2;

	public const int CATEGORY_OTHER = 3;

	public const int CATEGORY_END = 4;

	public static readonly string[] CATEGORY_NAME;

	public const int TYPE_FACILITY = 0;

	public const int TYPE_PET = 1;

	public const int TYPE_MULTI = 2;

	public const int TYPE_CHILD = 3;

	public const int TYPE_ADVERTISEMENT = 4;

	public const int TYPE_ENLARGE = 5;

	public const int FLAG_INIT = 1;

	public const int FLAG_INFINITY = 2;

	public ResearchData()
	{
	}

	public ResearchData(int no, string src)
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
	{
	}

	public string GetName()
	{
		return null;
	}

	public string GetTitle(string param)
	{
		return null;
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public ChipModel GetChipModel()
	{
		return null;
	}

	public void NewGame()
	{
	}
}
