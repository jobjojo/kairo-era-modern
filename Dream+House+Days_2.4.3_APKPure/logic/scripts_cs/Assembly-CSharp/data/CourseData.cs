using java.io;
using main;

namespace data;

public class CourseData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int level_;

	public int icon_;

	public string explain_;

	public int bonusBrain_;

	public int bonusTaste_;

	public int bonusMotion_;

	public int bonusPopular_;

	public int termEnterBrain_;

	public int termEnterTaste_;

	public int termEnterMotion_;

	public int termEnterPopular_;

	public int termInitBrain_;

	public int termInitTaste_;

	public int termInitMotion_;

	public int termInitPopular_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public int count_;

	public CourseData()
	{
	}

	public CourseData(string src)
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
