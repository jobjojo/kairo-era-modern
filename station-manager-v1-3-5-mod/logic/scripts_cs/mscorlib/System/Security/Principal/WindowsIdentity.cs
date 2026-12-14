using System.Runtime.Serialization;

namespace System.Security.Principal;

[Serializable]
public class WindowsIdentity : IDisposable, ISerializable, IDeserializationCallback, IIdentity
{
	private IntPtr _token;

	private string _type;

	private WindowsAccountType _account;

	private bool _authenticated;

	private string _name;

	private SerializationInfo _info;

	private static IntPtr invalidWindows;

	public WindowsIdentity(SerializationInfo info, StreamingContext context)
	{
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public void Dispose()
	{
	}

	internal static IntPtr GetCurrentToken()
	{
		return (IntPtr)0;
	}

	private static string GetTokenName(IntPtr token)
	{
		return null;
	}
}
