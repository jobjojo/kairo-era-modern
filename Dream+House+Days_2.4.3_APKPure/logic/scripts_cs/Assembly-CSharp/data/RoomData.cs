using java.io;
using main;

namespace data;

public class RoomData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public string filename_;

	public int rent_;

	public int objectNum_;

	public int doorNum_;

	public int startNum_;

	public int max_;

	public int height_;

	public int width_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public const int FLAG_PET = 2;

	public RoomData()
	{
	}

	public RoomData(string src)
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
