namespace System.Runtime.Serialization;

public class FormatterConverter : IFormatterConverter
{
	public object Convert(object value, Type type)
	{
		return null;
	}

	public bool ToBoolean(object value)
	{
		return false;
	}

	public short ToInt16(object value)
	{
		return 0;
	}

	public int ToInt32(object value)
	{
		return 0;
	}

	public long ToInt64(object value)
	{
		return 0L;
	}

	public string ToString(object value)
	{
		return null;
	}
}
