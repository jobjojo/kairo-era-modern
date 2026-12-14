using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.ComponentModel;

[Serializable]
[SuppressUnmanagedCodeSecurity]
public class Win32Exception : ExternalException
{
	private int native_error_code;

	public Win32Exception()
	{
	}

	public Win32Exception(int error)
	{
	}

	public Win32Exception(int error, string message)
	{
	}

	protected Win32Exception(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal static string W32ErrorMessage(int error_code)
	{
		return null;
	}
}
