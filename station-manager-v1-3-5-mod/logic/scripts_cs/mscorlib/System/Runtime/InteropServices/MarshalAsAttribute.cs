namespace System.Runtime.InteropServices;

public sealed class MarshalAsAttribute : Attribute
{
	private UnmanagedType utype;

	public UnmanagedType ArraySubType;

	public string MarshalCookie;

	public string MarshalType;

	public Type MarshalTypeRef;

	public int SizeConst;

	public short SizeParamIndex;

	public MarshalAsAttribute(UnmanagedType unmanagedType)
	{
	}
}
