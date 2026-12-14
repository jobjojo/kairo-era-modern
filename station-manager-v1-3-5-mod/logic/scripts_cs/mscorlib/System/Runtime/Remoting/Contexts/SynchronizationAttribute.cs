using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Messaging;
using System.Threading;

namespace System.Runtime.Remoting.Contexts;

[Serializable]
public class SynchronizationAttribute : ContextAttribute, IContributeClientContextSink, IContributeServerContextSink
{
	private bool _bReEntrant;

	private int _flavor;

	[NonSerialized]
	private int _lockCount;

	[NonSerialized]
	private Mutex _mutex;

	[NonSerialized]
	private Thread _ownerThread;

	public virtual bool Locked
	{
		set
		{
		}
	}

	public SynchronizationAttribute()
		: base(null)
	{
	}

	public SynchronizationAttribute(int flag, bool reEntrant)
		: base(null)
	{
	}

	internal void ReleaseLock()
	{
	}

	public override void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
	{
	}

	public virtual IMessageSink GetClientContextSink(IMessageSink nextSink)
	{
		return null;
	}

	public virtual IMessageSink GetServerContextSink(IMessageSink nextSink)
	{
		return null;
	}

	public override bool IsContextOK(Context ctx, IConstructionCallMessage msg)
	{
		return false;
	}

	internal static void ExitContext()
	{
	}

	internal static void EnterContext()
	{
	}
}
