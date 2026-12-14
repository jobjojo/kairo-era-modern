using java.io;

namespace data;

public class Combination : BaseData
{
	public int sort_;

	public string name_;

	public int[][] facilities_;

	public int floor_;

	public int bonusRent_;

	public int bonusComfortable_;

	public int bonusBrain_;

	public int bonusTaste_;

	public int bonusMotion_;

	public int bonusPopular_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public const int FACILITY_TYPE = 0;

	public const int FACILITY_ID = 1;

	public const int FACILITY_TYPE_CHIPMODEL = 0;

	public const int FACILITY_TYPE_CHIPTYPE = 1;

	public Combination()
	{
	}

	public Combination(int id, string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void ChangeState(int state)
	{
	}

	public int ContainChipModel(ChipModel model)
	{
		return 0;
	}
}
