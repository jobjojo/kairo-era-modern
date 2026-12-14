using System;
using friend;
using java.lang;
using kairo.unity.surface;
using kairo.unity.ui;
using main;

namespace form;

public class FriendForm : MyFormBase
{
	public int type_;

	public const int TYPE_INPUT_NAME = 0;

	public const int TYPE_RENAME = 1;

	public const int TYPE_FRIEND_LIST = 2;

	public const int TYPE_SEARCH = 3;

	public const int TYPE_APPLY = 4;

	public const int TYPE_APPLY_CONFIRM = 5;

	public const int TYPE_APPROVE = 6;

	public const int TYPE_APPROVE2 = 7;

	public const int TYPE_REFUSE = 8;

	public const int TYPE_REFUSE2 = 9;

	public const int TYPE_ERROR_MSG = 10;

	public const int TYPE_ABOUT_FRIEND = 11;

	public const int TYPE_PLAY_BONUS1 = 12;

	public const int TYPE_PLAY_BONUS2 = 13;

	public const int TYPE_NEW_FRIEND_BONUS1 = 14;

	public const int TYPE_NEW_FRIEND_BONUS2 = 15;

	private new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	private const int PLAY_BONUS_END_FRAME = 24;

	private const int PLAY_BONUS2_END_FRAME = 50;

	private int frame_;

	private int select_;

	private int select2_;

	private int page_;

	private int value1_;

	private int value2_;

	private new SubForm dialog_;

	private FriendForm next_;

	private string error_;

	private string text_;

	private string text2_;

	private TextLayout textLay_;

	private FriendData friendData_;

	public FriendData.Friend friend_;

	private Exception e_;

	private const int FRIEND_LIST_MAX = 5;

	private JThread connThread_;

	private const int THSTATE_NONE = 0;

	private const int THSTATE_RUN = 1;

	private const int THSTATE_SUCCESS = 2;

	private const int THSTATE_FAILURE = 3;

	private int threadState_;

	private FriendData.Friend searchFriend_;

	private static readonly int[][] softLabels_;

	public static readonly int COLOR_WHITE;

	public static readonly int COLOR_BLACK;

	public static readonly int COLOR_RED;

	public static readonly int COLOR_GREEN;

	public static readonly int COLOR_BLUE;

	public static readonly int COLOR_AQUA;

	internal new int[] drawWindow_tmp;

	public override string ToString()
	{
		return null;
	}

	public FriendForm()
		: base(0)
	{
	}

	public FriendForm(int type)
		: base(0)
	{
	}

	public static FriendForm MakeErrorMsgForm(string msg, string msg_sub)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public void _draw(Graphics g)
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

	internal override int[] DrawWindow(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int flag)
	{
		return null;
	}

	internal override int[] DrawWindow(Graphics g, int width, int height, string title, int sideSpace, int topSpace, int bottomSpace, int flag, int page, int pageMax)
	{
		return null;
	}

	public new static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public new static int GetBoxFooterY(int boxBottom)
	{
		return 0;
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

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public new void SetSoftLabel(string left, string right, string soft3 = null, string soft4 = null)
	{
	}
}
