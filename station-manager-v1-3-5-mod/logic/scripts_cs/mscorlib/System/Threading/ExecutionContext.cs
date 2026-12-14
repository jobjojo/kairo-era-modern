using System.Runtime.Serialization;
using System.Security;

namespace System.Threading;

[Serializable]
public sealed class ExecutionContext : ISerializable
{
	private SecurityContext _sc;

	private bool _suppressFlow;

	private bool _capture;

	internal SecurityContext SecurityContext
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool FlowSuppressed => false;

	internal ExecutionContext()
	{
	}

	internal ExecutionContext(ExecutionContext ec)
	{
	}

	[MonoTODO]
	internal ExecutionContext(SerializationInfo info, StreamingContext context)
	{
	}

	public static ExecutionContext Capture()
	{
		return null;
	}

	[MonoTODO]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public static bool IsFlowSuppressed()
	{
		return false;
	}
}
