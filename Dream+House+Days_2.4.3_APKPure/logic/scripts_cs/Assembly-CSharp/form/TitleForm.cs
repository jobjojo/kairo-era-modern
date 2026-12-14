using game;
using java.lang;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using main;

namespace form;

public class TitleForm : MyFormBase
{
	private new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	private const int RESTITLE_SEB_BG = 0;

	private const int RESTITLE_SEB_TITLE = 1;

	private const int RESTITLE_SEB_BG2 = 2;

	private const int RESTITLE_SEB_MENU00 = 3;

	private const int RESTITLE_SEB_HOUSE00 = 4;

	private const int RESTITLE_SEB_CLOUD00 = 8;

	private const int RESTITLE_SEB_BUILDING00 = 9;

	private const int RESTITLE_SEB_TREE00 = 10;

	private const int RESTITLE_SEB_SKY = 12;

	private const int RESTITLE_SEB_AD_OFF = 11;

	private const int RESTITLE_IMG_MENU = 3;

	private const int RESTITLE_IMG_YOHAKU = 15;

	private ResourceManager resTitle_;

	private const int STATE_MENU = 0;

	private const int STATE_SAVESLOT = 1;

	private int state_;

	private static readonly int[][] softLabels_;

	private const int MENU_START = 0;

	private const int MENU_RELEASE = 1;

	private const int MENU_RANKING = 2;

	private const int MENU_TRIAL = 3;

	private const int MENU_END = 4;

	private int selMenu_;

	private new SubForm dialog_;

	private SubForm newGameDialog_;

	private int bgFrame_;

	private int titleFrame_;

	private int titleY_;

	private int sunY_;

	private bool playLoopBgm_;

	private int POUND_PRESS_CNT;

	private bool STAR;

	private int selectSave_;

	private int currentSave_;

	private int norenType_;

	public string newGameName_;

	public int newGameFrame1_;

	public int newGameFrame2_;

	public Vector humans_;

	public Vector pets_;

	private Human leftHuman_;

	private Vector centerHumans_;

	private Human centerPet_;

	private Human rightHuman_;

	private Human topHuman_;

	private Human bottomHuman_;

	private Vector passageHumans_;

	private int charaFrame_;

	private const int RANK_TOP_SCORE = 0;

	private const int RANK_MY_RANK = 1;

	private const int RANK_MAX = 2;

	private const int RANK_END = 3;

	private long[] rankInfo_;

	private int selectSaveType_;

	private int select2_;

	private JThread connThread_;

	private string[] title_;

	private int[] menu_;

	private int _cloudX0_;

	private int _cloudX1_;

	private int _cloudX2_;

	private int _animEndFrame;

	private bool _finishTitleAnim;

	private int frame2_;

	internal int frame_;

	public override string ToString()
	{
		return null;
	}

	public TitleForm()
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

	private void ContinueGame()
	{
	}

	private void NewGame()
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

	public void InitHumans()
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
