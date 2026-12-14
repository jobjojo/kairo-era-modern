using java.io;
using main;

namespace data;

public class NoroiData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int comfortable_;

	public int rent_;

	public int upkeep_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public NoroiData()
	{
	}

	public NoroiData(string src)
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
