namespace System.Runtime.InteropServices;

[StructLayout((LayoutKind)0, Size = 4)]
[MonoTODO]
public struct GCHandle
{
	private int handle = 0;

	public bool IsAllocated => false;

	public object Target => null;

	private GCHandle(object value, GCHandleType type)
	{
	}

	public static GCHandle Alloc(object value, GCHandleType type)
	{
		return default;
	}

	public void Free()
	{
	}

	private static object GetTarget(int handle)
	{
		return null;
	}

	private static int GetTargetHandle(object obj, int handle, GCHandleType type)
	{
		return 0;
	}

	private static void FreeHandle(int handle)
	{
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
