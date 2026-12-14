using java.io;
using main;

namespace data;

public class PlaceData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int cost_;

	public int value_;

	public int sebBack_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int FLAG_INIT = 1;

	public PlaceData()
	{
	}

	public PlaceData(string src)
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
