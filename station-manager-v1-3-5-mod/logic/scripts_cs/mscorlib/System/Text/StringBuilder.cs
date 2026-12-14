using System.Runtime.Serialization;

namespace System.Text;

[Serializable]
[MonoTODO]
public sealed class StringBuilder : ISerializable
{
	private const int constDefaultCapacity = 16;

	private int _length;

	private string _str;

	private string _cached_str;

	private int _maxCapacity;

	public int Capacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Length
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	// C# has no syntax for parameterized property 'Chars'.
	public char get_Chars(int index)
	{
		return '\0';
	}

	public void set_Chars(int index, char value)
	{
	}

	public StringBuilder(string value, int startIndex, int length, int capacity)
	{
	}

	private StringBuilder(string value, int startIndex, int length, int capacity, int maxCapacity)
	{
	}

	public StringBuilder()
	{
	}

	public StringBuilder(int capacity)
	{
	}

	public StringBuilder(string value)
	{
	}

	public StringBuilder(string value, int capacity)
	{
	}

	private StringBuilder(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(int startIndex, int length)
	{
		return null;
	}

	public StringBuilder Remove(int startIndex, int length)
	{
		return null;
	}

	public StringBuilder Replace(string oldValue, string newValue)
	{
		return null;
	}

	public StringBuilder Replace(string oldValue, string newValue, int startIndex, int count)
	{
		return null;
	}

	public StringBuilder Append(char[] value)
	{
		return null;
	}

	public StringBuilder Append(string value)
	{
		return null;
	}

	public StringBuilder Append(int value)
	{
		return null;
	}

	public StringBuilder Append(long value)
	{
		return null;
	}

	public StringBuilder Append(object value)
	{
		return null;
	}

	public StringBuilder Append(char value)
	{
		return null;
	}

	public StringBuilder Append(char value, int repeatCount)
	{
		return null;
	}

	public StringBuilder Append(char[] value, int startIndex, int charCount)
	{
		return null;
	}

	public StringBuilder Append(string value, int startIndex, int count)
	{
		return null;
	}

	public StringBuilder AppendLine()
	{
		return null;
	}

	public StringBuilder AppendLine(string value)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, params object[] args)
	{
		return null;
	}

	public StringBuilder AppendFormat(IFormatProvider provider, string format, params object[] args)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, object arg0)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, object arg0, object arg1)
	{
		return null;
	}

	public StringBuilder AppendFormat(string format, object arg0, object arg1, object arg2)
	{
		return null;
	}

	public StringBuilder Insert(int index, string value)
	{
		return null;
	}

	public StringBuilder Insert(int index, char value)
	{
		return null;
	}

	public StringBuilder Insert(int index, string value, int count)
	{
		return null;
	}

	private void InternalEnsureCapacity(int size)
	{
	}
}
