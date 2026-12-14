namespace System.Runtime.Serialization;

[Serializable]
public abstract class SerializationBinder
{
	public abstract Type BindToType(string assemblyName, string typeName);
}
