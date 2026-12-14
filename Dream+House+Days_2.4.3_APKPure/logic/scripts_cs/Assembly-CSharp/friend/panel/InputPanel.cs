using kairo.unity.panel;
using kairo.unity.ui;

namespace friend.panel;

public class InputPanel : AInputPanel
{
	private Label lbl1;

	private TextBox txtBox;

	private Button btn;

	private Button btn2;

	private Canvas bkCanvas_;

	private int maxLength_;

	private char[] prohibition_;

	private string itemName_;

	private bool endMark_;

	private bool end_;

	public string result_;

	public string defaultText_;

	public string originalText_;

	public InputPanel()
	{
	}

	public InputPanel(string label, string defaultText)
	{
	}

	public InputPanel(string label, string defaultText, int maxLength)
	{
	}

	private void Init(string label, string defaultText, int maxLength)
	{
	}

	public string Show(Canvas canvas)
	{
		return null;
	}

	public override void ComponentAction(Component c, int type, int param)
	{
	}

	public void SetProhibition(char[] words)
	{
	}

	public void SetItemName(string name)
	{
	}

	public void SetEndMark(bool enable)
	{
	}
}
