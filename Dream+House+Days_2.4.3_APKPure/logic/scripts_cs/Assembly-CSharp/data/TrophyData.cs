using java.io;
using main;

namespace data;

public class TrophyData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public string explain_;

	public int clearPoint_;

	public int icon_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_FINISHED = 2;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public int year_;

	public int season_;

	public TrophyData()
	{
	}

	public TrophyData(string src)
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

	public int GetTicketNum()
	{
		return 0;
	}
}
