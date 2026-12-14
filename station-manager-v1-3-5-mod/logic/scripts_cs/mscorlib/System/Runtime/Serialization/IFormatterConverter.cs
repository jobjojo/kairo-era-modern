namespace System.Runtime.Serialization;

public interface IFormatterConverter
{
	object Convert(object value, Type type);

	bool ToBoolean(object value);

	short ToInt16(object value);

	int ToInt32(object value);

	long ToInt64(object value);

	string ToString(object value);
}
