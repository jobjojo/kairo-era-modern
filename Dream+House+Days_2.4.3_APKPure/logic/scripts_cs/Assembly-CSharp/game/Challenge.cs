using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Challenge
{
	private static AppData apdat_;

	public Human human_;

	public TitleData title_;

	public Consultation consul_;

	public int x_;

	public int offY_;

	public int frame_;

	public Vector data_;

	public bool success_;

	public int state_;

	public int year_;

	public int season_;

	public int day_;

	public const int STATE_WAIT = 0;

	public const int STATE_WALK = 1;

	public const int STATE_HARDLE = 2;

	public const int STATE_ITEM = 3;

	public const int STATE_GOAL = 4;

	public const int STATE_FAILE = 6;

	public const int STATE_FEED_IN = 7;

	public const int STATE_FEED_OUT = 8;

	public const int STATE_HIDE = 9;

	public const int STATE_FINISH = 10;

	public const int STATE_RETRY = 11;

	public const int POS_START = 20;

	public const int POS_GOAL = 206;

	public const int POS_CHARA = 223;

	public const int DATA_TYPE_HARDLE = 0;

	public const int DATA_TYPE_ITEM = 1;

	public const int DATA_TYPE_GOAL = 2;

	public const int DATA_TYPE_START = 3;

	public const int DATA_TYPE_CHARA = 4;

	public const int DATA_TYPE = 0;

	public const int DATA_X = 1;

	public const int DATA_ID = 2;

	public const int DATA_VALUE = 3;

	public const int DATA_FLAG = 4;

	public const int DATA_FLAG_FAILE = 1;

	public const int DATA_FLAG_PASS = 2;

	public const int BACK_HEIGHT = 35;

	public const int SEB_ITEM = 0;

	public Challenge()
	{
	}

	public Challenge(Human h, Consultation charaEvent, bool success)
	{
	}

	private void InitData(bool success)
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Update()
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	public int[] GetData(int x)
	{
		return null;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public int GetHardleCount()
	{
		return 0;
	}

	public bool IsRunnning()
	{
		return false;
	}

	public void Retry(bool success)
	{
	}
}
