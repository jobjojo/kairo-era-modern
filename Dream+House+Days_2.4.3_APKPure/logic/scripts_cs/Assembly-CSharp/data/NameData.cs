using java.io;
using main;

namespace data;

public class NameData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int gender_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int FLAG_INIT = 1;

	public const int FLAG_LAST_NAME0 = 2;

	public const int FLAG_LAST_NAME1 = 4;

	public const int FLAG_FIRST_NAME0 = 8;

	public const int FLAG_FIRST_NAME1 = 16;

	public const int FLAG_SINGLE_NG = 32;

	public const int FLAG_SINGLE_ONLY = 64;

	public NameData()
	{
	}

	public NameData(string src)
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
