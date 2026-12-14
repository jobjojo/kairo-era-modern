namespace UnityEngine;

public class AndroidJavaProxy
{
	public readonly AndroidJavaClass javaInterface;

	public AndroidJavaProxy(string javaInterface)
	{
	}

	public AndroidJavaProxy(AndroidJavaClass javaInterface)
	{
	}

	public virtual AndroidJavaObject Invoke(string methodName, object[] args)
	{
		return null;
	}

	public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs)
	{
		return null;
	}
}
