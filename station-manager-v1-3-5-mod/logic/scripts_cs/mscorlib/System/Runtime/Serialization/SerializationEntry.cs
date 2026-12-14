namespace System.Runtime.Serialization;

public struct SerializationEntry
{
	private string name = null;

	private Type objectType = null;

	private object value = null;

	public string Name => null;

	public object Value => null;

	internal SerializationEntry(string name, Type type, object value)
	{
	}
}
