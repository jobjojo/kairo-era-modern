using System.Collections;
using System.IO;

namespace System.Resources;

[Serializable]
public class ResourceSet : IEnumerable, IDisposable
{
	[NonSerialized]
	protected IResourceReader Reader;

	protected Hashtable Table;

	private bool resources_read;

	[NonSerialized]
	private bool disposed;

	protected ResourceSet()
	{
	}

	public ResourceSet(Stream stream)
	{
	}

	internal ResourceSet(UnmanagedMemoryStream stream)
	{
	}

	public ResourceSet(string fileName)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	private object GetObjectInternal(string name, bool ignoreCase)
	{
		return null;
	}

	public virtual object GetObject(string name)
	{
		return null;
	}

	public virtual object GetObject(string name, bool ignoreCase)
	{
		return null;
	}

	protected virtual void ReadResources()
	{
	}
}
