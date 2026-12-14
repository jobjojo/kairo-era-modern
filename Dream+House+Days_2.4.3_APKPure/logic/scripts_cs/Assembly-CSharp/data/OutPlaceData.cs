using java.io;
using main;

namespace data;

public class OutPlaceData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int type_;

	public string explain_;

	public int expenses_;

	public int returnHour_;

	public int hobby_;

	public int back_;

	public int caption_;

	public int[][] bonusData_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int FLAG_INIT = 1;

	public const int TYPE_JOB = 0;

	public const int TYPE_FIND_LOVER = 1;

	public const int TYPE_SKINSHIP = 2;

	public const int TYPE_HOBBY = 3;

	public const int TYPE_SCHOOL = 4;

	public const int DATA_TYPE_CHARACTER = 0;

	public const int DATA_TYPE_ITEM = 1;

	public const int DATA_TYPE_MONEY = 2;

	public const int DATA_TYPE_RESEARCH = 3;

	public const int DATA_TYPE_TICKET = 4;

	public const int DATA_TYPE = 0;

	public const int DATA_VALUE = 1;

	public const int DATA_RATIO = 2;

	public OutPlaceData()
	{
	}

	public OutPlaceData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
	{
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
