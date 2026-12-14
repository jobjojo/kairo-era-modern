using java.io;
using main;

namespace data;

public class PresentData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int cost_;

	public int[] values_;

	public int icon_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int FLAG_INIT = 1;

	public const int FLAG_PROPOSE = 2;

	public const int FLAG_TICKET = 4;

	public PresentData()
	{
	}

	public PresentData(string src)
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
