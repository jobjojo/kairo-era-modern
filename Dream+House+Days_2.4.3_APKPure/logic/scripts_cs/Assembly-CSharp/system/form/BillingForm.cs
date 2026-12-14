using form;
using java.lang;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using news;
using system.billing.ui;

namespace system.form;

public class BillingForm : MyFormBase, JRunnable
{
	private enum HistoryPageId
	{
		Buy = 0,
		Increase = 1,
		Max = 2
	}

	public const int FORMID_BILLING = 900;

	public const int TYPE_MARKET_NOTES = 0;

	public const int TYPE_HTTP_CONNECT_ERR = 1;

	public const int TYPE_SHOP = 2;

	public const int TYPE_BILLING_ITEM = 3;

	public const int TYPE_RECEIVED_MARKET = 4;

	public const int TYPE_RECEIVED_MARKET_WAIT = 5;

	public const int TYPE_SHOP_CHOICE = 6;

	public const int TYPE_RIREKI = 7;

	public const int TYPE_TICKET_TARIMASEN = 8;

	public const int TYPE_RECEIVED_MARKET_NEW_GAME = 9;

	public const int TYPE_PURCHASE_CANCELLED = 10;

	public int type_;

	private static readonly int[][] configData_;

	private int scrollValue_;

	public bool untilActiveHide_;

	private int select_;

	private int select2_;

	private int x_;

	private int y_;

	private new int loopCounter_;

	private int frame_;

	private int page_;

	private int mode_;

	private TextLayout textLay_;

	public int value1_;

	public int value2_;

	public int value3_;

	private BillingForm bform_;

	public ApplyTask task_;

	public BillingItem item_;

	public BillingItem[] sales_;

	public string[] marketNotes_;

	private bool skipUpdateSales_;

	private string password_;

	public static bool admobSkipPurchase_;

	private const int SHOW_SALE_H = 5;

	public Vector aryIncrease_;

	public Vector ary_;

	private bool bUpdateLabel_;

	private bool bRequestUpdateLabel_;

	private const int SHOW_RIREKI_H = 7;

	private const int MAKET_ITEM_GET_END_FRAME = 25;

	private const int MAKET_ITEM_GET_END_FRAME2 = 50;

	public int dialogId_;

	public new int result_;

	private const int THTYPE_GETLIST = 0;

	private const int THTYPE_PURCHASE = 1;

	private const int THTYPE_GIFT = 2;

	private const int THTYPE_KAIRO_LAND = 3;

	private int threadType_;

	private const int THSTATE_NONE = 0;

	private const int THSTATE_RUN = 1;

	private const int THSTATE_SUCCESS = 2;

	private const int THSTATE_FAILURE = 3;

	private int threadState_;

	private long threadBeginTime_;

	private int threadFrame_;

	private string error_;

	private JThread th_;

	private string[] gift_;

	private int processStep_;

	internal static readonly int RESBILLING_SEB_OWNER_L;

	internal static readonly int RESBILLING_SEB_OWNER_R;

	internal static readonly int RESBILLING_SEB_TICKET;

	internal static readonly int RESBILLING_SEB_TALK_ASSIST00R;

	internal static readonly int RESBILLING_SEB_TALK_ASSIST01R;

	internal static readonly int RESBILLING_SEB_FOUNDATION;

	internal static readonly int RESBILLING_SEB_JUMP_ASSIST00;

	internal static readonly int RESBILLING_SEB_JUMP_ASSIST01;

	internal static readonly int RESBILLING_SEB_GET;

	internal static readonly int RESBILLING_SEB_EFFECT00;

	internal static readonly int RESBILLING_SEB_AD_OFF;

	internal static readonly int RESBILLING_SEB_INSTALL_BONUS;

	internal static readonly int RESBILLING_SEB_TICKET_BTN;

	internal static ResourceManager resBilling_;

	private HistoryPageId eHistoryPageId_;

	private NewsBanner newsBanner_;

	private const int COIN_HISTORY_DATE = 0;

	private const int COIN_HISTORY_TYPE = 1;

	private const int COIN_HISTORY_OLD_NUM = 2;

	private const int COIN_HISTORY_NEW_NUM = 3;

	private static int[] drawAdOffButtoan_result;

	public override string ToString()
	{
		return null;
	}

	public BillingForm()
		: base(0)
	{
	}

	public BillingForm(int type)
		: base(0)
	{
	}

	public BillingForm(int type, ApplyTask provide)
		: base(0)
	{
	}

	public ApplyTask GetApplyTask()
	{
		return null;
	}

	public bool CheckPassWordState()
	{
		return false;
	}

	internal static void LoadResource()
	{
	}

	public static void DisposeResource()
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void DrawMedalHistoryBuy(Graphics g, int[] wnd, JDate date, JCalendar cal)
	{
	}

	private void DrawScroll(Graphics g, int x, int y, int height, int num, int showMax)
	{
	}

	private void DrawMedalHistoryIncrease(Graphics g, int[] wnd)
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update()
	{
		return false;
	}

	private void ScrollControl(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax, int value)
	{
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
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

	public override bool CheckMainWindow()
	{
		return false;
	}

	public void SetSoftlabel()
	{
	}

	public void UpdateSaleList()
	{
	}

	public void ThreadStart(int type)
	{
	}

	public void Run()
	{
	}

	public static void DrawLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawDotLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void DrawRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void FillRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void FillRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect4(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3, int color4)
	{
	}

	public static void FillRectShadow(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void DrawObi(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawGradation(Graphics g, int dx, int dy, int sx, int sy, int w, int h, int sr, int sg, int sb, int dr, int dg, int db)
	{
	}

	internal new static string Comma(long value)
	{
		return null;
	}

	public static int[] DrawAdOffButtoan(Graphics g, int dx, int dy, int dw, int dh, int frame)
	{
		return null;
	}

	public void CallPassWord()
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
