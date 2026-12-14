using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Lifetime;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting;

internal abstract class ServerIdentity : Identity
{
	protected Type _objectType;

	protected MarshalByRefObject _serverObject;

	protected IMessageSink _serverSink;

	protected Context _context;

	protected Lease _lease;

	public Type ObjectType => null;

	public ServerIdentity(string objectUri, Context context, Type objectType)
		: base(null)
	{
	}

	public override ObjRef CreateObjRef(Type requestedType)
	{
		return null;
	}
}
