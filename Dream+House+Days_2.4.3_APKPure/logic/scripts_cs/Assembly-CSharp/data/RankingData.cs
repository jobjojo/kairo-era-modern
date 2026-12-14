using java.io;
using main;

namespace data;

public class RankingData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int type_;

	public string explain_;

	public int star_;

	public int icon_;

	public int bonusType_;

	public float bonusBase_;

	public int nominate_;

	public int[] top20_;

	public int[][] termsScript_;

	public int[][] execsJoinScript_;

	public int[][] execsResultScript_;

	public int ticket_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_ENTER = 2;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public int ranking_;

	public int best_;

	public long bestValue_;

	public int bestRoomIndex_;

	public const int TYPE_RENT = 0;

	public const int TYPE_COMFORTABLE = 1;

	public const int TYPE_BRAIN = 2;

	public const int TYPE_TASTE = 3;

	public const int TYPE_MOTION = 4;

	public const int TYPE_POPULAR = 5;

	public const int TYPE_RESIDENT_NUM = 6;

	public const int TYPE_MONEY = 7;

	public const int BONUS_TYPE_MONEY = 0;

	public const int BONUS_TYPE_RESEARCH = 1;

	public const int BONUS_TYPE_TICKET = 2;

	public static long RANKING_COEFFICIENT;

	private int[] DIVISOR;

	public RankingData()
	{
	}

	public RankingData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
	{
	}

	public void ExecBonus()
	{
	}

	public long GetBonusValue(int ranking)
	{
		return 0L;
	}

	public int GetRanking(long value)
	{
		return 0;
	}

	public void Enter()
	{
	}

	public string GetPrizeText()
	{
		return null;
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public string GetTypeName()
	{
		return null;
	}

	public void NewGame()
	{
	}

	public string GetEntryPrizeItemName()
	{
		return null;
	}
}
