using kairo.unity.system.lobi;
using main;

namespace lobi;

public class MyLobi : LobiManager
{
	private AppData apdat_;

	private const bool GLOBAL = false;

	public const int CHAT_NUMBER_GENERAL = 0;

	public const int RANKING_NUMBER_COINS = 0;

	public const int RANKING_NUMBER_RANK = 1;

	protected override long[][] GetScoreList()
	{
		return null;
	}

	private MyLobi()
	{
	}

	public new static MyLobi GetInstance()
	{
		return null;
	}

	protected override bool IsGlobal()
	{
		return false;
	}
}
