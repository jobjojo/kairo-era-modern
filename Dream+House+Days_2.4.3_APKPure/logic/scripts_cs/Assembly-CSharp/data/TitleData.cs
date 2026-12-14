using java.io;
using main;

namespace data;

public class TitleData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int charaIndex_;

	public int bonusMoney_;

	public int hardleMin_;

	public int hardleMax_;

	public int itemMin_;

	public int itemMax_;

	public int[] hardles_;

	public int backFrame_;

	public string text1_;

	public string text2_;

	public int icon_;

	public int brain_;

	public int motion_;

	public int taste_;

	public int popular_;

	public int value_;

	public int baseYear_;

	public int intervalYear_;

	public int intervalSeason_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public const int FLAG_MARRIAGE = 2;

	public int lastSuccessYear_;

	public TitleData()
	{
	}

	public TitleData(string src)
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
