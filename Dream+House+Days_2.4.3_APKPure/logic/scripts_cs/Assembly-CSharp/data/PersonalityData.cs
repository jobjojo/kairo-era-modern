using java.io;
using main;

namespace data;

public class PersonalityData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int ratio_;

	public int ratioLove_;

	public int ratioJoy_;

	public int ratioJob_;

	public int ratioHome_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public PersonalityData()
	{
	}

	public PersonalityData(string src)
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
