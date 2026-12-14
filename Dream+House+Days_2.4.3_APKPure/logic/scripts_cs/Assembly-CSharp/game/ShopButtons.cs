using kairo.unity.ui;
using main;
using surface;

namespace game;

public class ShopButtons
{
	private enum STATE
	{
		HIDE = 0,
		FRAME_IN = 1,
		STAY = 2,
		FRAME_OUT = 3
	}

	public enum ButtonId
	{
		SHOP = 0,
		SCRATCH = 1,
		SHARE = 2,
		MAX = 3
	}

	private AppData apdat_;

	private GameView view_;

	private STATE state_;

	private int counter_;

	private int leftX_;

	private bool bScreenShotEnable_;

	private const int IMAGE_ID = 73;

	private object MyHomeBase;

	public void Update()
	{
	}

	public void Draw(Graphics g, bool bShowShareButtonOnly)
	{
	}

	public void StateFrameInOut(bool bFrameIn)
	{
	}

	private int GetPosByCos(int maxFrame, int counter, int startPos, int endPos)
	{
		return 0;
	}
}
