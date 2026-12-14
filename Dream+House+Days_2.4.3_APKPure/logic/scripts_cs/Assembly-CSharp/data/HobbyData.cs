using java.io;
using main;

namespace data;

public class HobbyData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int[] actItems_;

	public int[][] jobs_;

	public int icon_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public const int JOB_EXP = 0;

	public const int JOB_ID = 1;

	public HobbyData()
	{
	}

	public HobbyData(string src)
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
