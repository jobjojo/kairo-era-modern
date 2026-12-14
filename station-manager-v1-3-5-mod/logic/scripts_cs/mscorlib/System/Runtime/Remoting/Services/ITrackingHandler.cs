namespace System.Runtime.Remoting.Services;

public interface ITrackingHandler
{
	void UnmarshaledObject(object obj, ObjRef or);
}
