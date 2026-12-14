namespace System.Reflection.Emit;

internal class ByRefType : DerivedType
{
	public override Type BaseType => null;

	internal ByRefType(Type elementType)
		: base(null)
	{
	}

	protected override bool IsByRefImpl()
	{
		return false;
	}

	internal override string FormatName(string elementName)
	{
		return null;
	}

	public override Type MakeByRefType()
	{
		return null;
	}
}
