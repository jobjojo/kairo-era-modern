using system.tapjoy.ui;

namespace system.tapjoy;

public class MyTapjoy : Tapjoy
{
	private const string OFFEREALL_NAME = "GetFreeTicket";

	private const string SDK_KEY = "nMMPm0reTOKMOTJMoxOrKwEC0hLpZDfhDr4tvrrjgrhFiM1Vl7HiDRqHzBsc";

	public MyTapjoy()
		: base(null, null, log: false)
	{
	}

	public new static MyTapjoy GetInstance()
	{
		return null;
	}
}
