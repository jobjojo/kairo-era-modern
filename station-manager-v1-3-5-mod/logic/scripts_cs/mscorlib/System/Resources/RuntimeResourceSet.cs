using System.IO;

namespace System.Resources;

[Serializable]
internal class RuntimeResourceSet : ResourceSet
{
	public RuntimeResourceSet(UnmanagedMemoryStream stream)
	{
	}

	public RuntimeResourceSet(Stream stream)
	{
	}

	public RuntimeResourceSet(string fileName)
	{
	}

	public override object GetObject(string name)
	{
		return null;
	}

	public override object GetObject(string name, bool ignoreCase)
	{
		return null;
	}

	private object CloneDisposableObjectIfPossible(object value)
	{
		return null;
	}
}
