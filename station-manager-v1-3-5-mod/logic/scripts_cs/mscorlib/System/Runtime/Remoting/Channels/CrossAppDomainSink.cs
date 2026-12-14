using System.Collections;
using System.Reflection;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels;

[MonoTODO]
internal class CrossAppDomainSink : IMessageSink
{
	private static Hashtable s_sinks;

	private static MethodInfo processMessageMethod;

	private int _domainID;

	internal int TargetDomainId => 0;

	internal CrossAppDomainSink(int domainID)
	{
	}

	internal static CrossAppDomainSink GetSink(int domainID)
	{
		return null;
	}
}
