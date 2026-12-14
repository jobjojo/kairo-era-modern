using java.lang;
using kairo.unity.ui;
using main;

namespace form;

public class RankForm : MyFormBase, JRunnable
{
	private new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	private int frame_;

	private int page_;

	private ResourceManager resEvents_;

	private const int STATE_TOP = 0;

	private const int STATE_RANK_MENU = 1;

	private const int STATE_RANK = 2;

	private const int STATE_MY_RANK = 3;

	private int state_;

	private static readonly int[][] softLabels_;

	private static readonly string[] TOP_MENU;

	private const int TOPMENU_MY_RANK = 0;

	private const int TOPMENU_RANK = 1;

	private int topMenuSelect_;

	private static readonly string[] RANK_MENU;

	private static readonly int[] RANK_MODE;

	private int rankMenuSelect_;

	private const int MYRANK_TODAY = 0;

	private const int MYRANK_WEEK = 1;

	private const int MYRANK_MONTH = 2;

	private const int MYRANK_ALL = 3;

	private string[] myRank_;

	private const int RANKFOCUS_MY = 0;

	private const int RANKFOCUS_HIGH = 1;

	private int rankPage_;

	private int rankPageNext_;

	private string[][] rankData_;

	private int rankFocus_;

	private int nextRankFocus_;

	private string url_;

	private byte[] recv_;

	private JThread th_;

	private bool connected_;

	public override string ToString()
	{
		return null;
	}

	public RankForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public void Connected()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private void SetSoftLabel()
	{
	}

	private void Connect(string url)
	{
	}

	public void Run()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
