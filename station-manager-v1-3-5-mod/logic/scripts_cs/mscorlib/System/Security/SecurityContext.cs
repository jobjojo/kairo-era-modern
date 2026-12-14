using System.Threading;

namespace System.Security;

public sealed class SecurityContext
{
	private bool _capture;

	private IntPtr _winid;

	private CompressedStack _stack;

	private bool _suppressFlowWindowsIdentity;

	private bool _suppressFlow;

	internal bool FlowSuppressed => false;

	internal CompressedStack CompressedStack => null;

	internal SecurityContext()
	{
	}

	internal SecurityContext(SecurityContext sc)
	{
	}

	public static SecurityContext Capture()
	{
		return null;
	}
}
