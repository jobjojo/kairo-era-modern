namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class DecimalConstantAttribute : Attribute
{
	private byte scale;

	private bool sign;

	private int hi;

	private int mid;

	private int low;

	public DecimalConstantAttribute(byte scale, byte sign, uint hi, uint mid, uint low)
	{
	}
}
