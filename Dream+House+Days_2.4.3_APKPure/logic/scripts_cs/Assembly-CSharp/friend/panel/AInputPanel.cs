using kairo.unity.panel;
using kairo.unity.ui;

namespace friend.panel;

public abstract class AInputPanel
{
	public class Display
	{
		public static void SetCurrent(AInputPanel panel)
		{
		}

		public static void SetCurrent(Canvas canvas)
		{
		}
	}

	public const int SOFT_KEY_1 = 0;

	public const int SOFT_KEY_2 = 1;

	public const int BUTTON_PRESSED = 1;

	public const int SELECTION_CHANGED = 2;

	public const int TEXT_CHANGED = 3;

	private Label label_;

	private TextBox text_;

	private Button btn1_;

	private Button btn2_;

	private bool shown_;

	private object[] event_;

	public AInputPanel()
	{
	}

	public void SetLayoutManager(object obj)
	{
	}

	public void SetComponentListener(object obj)
	{
	}

	public void SetSoftLabel(int key, string text)
	{
	}

	public int GetWidth()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public void Add(Component component)
	{
	}

	public void Show()
	{
	}

	public abstract void ComponentAction(Component c, int type, int param);

	internal int GetStringLength(string s)
	{
		return 0;
	}

	private bool IsSimpleChara(char c)
	{
		return false;
	}

	public void SetInputType(int type)
	{
	}
}
