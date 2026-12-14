using System.Runtime.Remoting;

namespace System;

[Serializable]
public abstract class MarshalByRefObject
{
	[NonSerialized]
	private ServerIdentity _identity;

	internal ServerIdentity ObjectIdentity => null;
}
