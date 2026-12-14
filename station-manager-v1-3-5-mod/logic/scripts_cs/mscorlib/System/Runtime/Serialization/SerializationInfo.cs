using System.Collections;

namespace System.Runtime.Serialization;

public sealed class SerializationInfo
{
	private Hashtable serialized;

	private ArrayList values;

	private string assemblyName;

	private string fullTypeName;

	private IFormatterConverter converter;

	public SerializationInfo(Type type, IFormatterConverter converter)
	{
	}

	public void AddValue(string name, object value, Type type)
	{
	}

	public object GetValue(string name, Type type)
	{
		return null;
	}

	public void SetType(Type type)
	{
	}

	public SerializationInfoEnumerator GetEnumerator()
	{
		return null;
	}

	public void AddValue(string name, short value)
	{
	}

	public void AddValue(string name, int value)
	{
	}

	public void AddValue(string name, bool value)
	{
	}

	public void AddValue(string name, DateTime value)
	{
	}

	public void AddValue(string name, float value)
	{
	}

	public void AddValue(string name, long value)
	{
	}

	public void AddValue(string name, ulong value)
	{
	}

	public void AddValue(string name, object value)
	{
	}

	public bool GetBoolean(string name)
	{
		return false;
	}

	public short GetInt16(string name)
	{
		return 0;
	}

	public int GetInt32(string name)
	{
		return 0;
	}

	public long GetInt64(string name)
	{
		return 0L;
	}

	public string GetString(string name)
	{
		return null;
	}
}
