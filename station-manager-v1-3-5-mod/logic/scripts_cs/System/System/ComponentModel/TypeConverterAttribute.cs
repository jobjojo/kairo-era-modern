namespace System.ComponentModel;

public sealed class TypeConverterAttribute : Attribute
{
	public static readonly TypeConverterAttribute Default;

	private string converter_type;

	public string ConverterTypeName => null;

	public TypeConverterAttribute()
	{
	}

	public TypeConverterAttribute(string typeName)
	{
	}

	public TypeConverterAttribute(Type type)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
