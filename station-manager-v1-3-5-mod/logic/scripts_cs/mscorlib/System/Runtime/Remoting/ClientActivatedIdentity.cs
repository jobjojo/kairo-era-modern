namespace System.Runtime.Remoting;

internal class ClientActivatedIdentity : ServerIdentity
{
	public MarshalByRefObject GetServerObject()
	{
		return null;
	}
}
