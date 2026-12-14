using java.io;
using main;

namespace data;

public class Advertisement : BaseData
{
	public static AppData apdat_;

	public string name_;

	public string explain_;

	public string explain2_;

	public int max_;

	public int research_;

	public int chara_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_FINISHED = 2;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public const int FLAG_EXCLUDE_RESIDENT = 2;

	public const int FLAG_ONCE = 4;

	public const int FLAG_TICKET = 8;

	public Advertisement()
	{
	}

	public Advertisement(string src)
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
