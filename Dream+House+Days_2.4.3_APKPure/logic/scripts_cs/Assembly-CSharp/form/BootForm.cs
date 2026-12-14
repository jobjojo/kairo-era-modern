using System;
using java.lang;
using java.util;
using kairo.unity.ad;
using kairo.unity.surface;
using kairo.unity.ui;
using main;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	private const int WAIT = 4;

	private int frame_;

	private int loop_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private byte[] regist_;

	private new SubForm dialog_;

	private string error_;

	private JThread th_;

	private Exception e_;

	private const int RESLOAD_SEB_LOAD = 0;

	private const int RESLOAD_SEB_BILL = 1;

	private const int RESLOAD_SEB_SIGNAL = 2;

	private const int RESLOAD_SEB_BAR = 3;

	private const int RESLOAD_SEB_ICON = 4;

	private const int RESLOAD_SEB_STAR = 5;

	private const int RESLOAD_SEB_SKY = 6;

	private ResourceManager resLoad_;

	private const int STATE_BOOT = 0;

	private const int STATE_DOWNLOAD = 1;

	private const int STATE_LOAD = 2;

	private const int STATE_REGIST = 3;

	private const int STATE_ERROR = 4;

	private const int STATE_FINISH = 5;

	private const int STATE_VERSIONUP = 6;

	private const int STATE_CM = 7;

	private const int STATE_FRIEND_INPUT_NAME = 8;

	private int state_;

	private static readonly int[][] softLabels_;

	private FriendForm friendForm_;

	private JThread friendThread_;

	private bool first_boot;

	private bool httpErr_;

	private int select_;

	internal Vector lineups_;

	private int cmFrame_;

	private bool gotoTitle_;

	private InterstitialAd interstitial_;

	private static Vector classLoad_;

	public override string ToString()
	{
		return null;
	}

	public BootForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private byte[] BackupMethod()
	{
		return null;
	}

	public override bool Update()
	{
		return false;
	}

	public void DisplayInterstitial()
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

	public void LoadBox(Graphics g, string str, int cnt, int num, int fontOff, int textWidth)
	{
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	public void Run()
	{
	}

	private void ShowAdmob()
	{
	}

	public void Load()
	{
	}

	private void ClassLoad()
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
