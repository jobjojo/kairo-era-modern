using System.Collections;

namespace System.Runtime.Remoting.Messaging;

[Serializable]
internal class MethodDictionary : IEnumerable, ICollection, IDictionary
{
	private class DictionaryEnumerator : IEnumerator, IDictionaryEnumerator
	{
		private MethodDictionary _methodDictionary;

		private IDictionaryEnumerator _hashtableEnum;

		private int _posMethod;

		public object Current => null;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public DictionaryEnumerator(MethodDictionary methodDictionary)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	private IDictionary _internalProperties;

	protected IMethodMessage _message;

	private string[] _methodKeys;

	private bool _ownProperties;

	public string[] MethodKeys
	{
		set
		{
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(object key)
	{
		return null;
	}

	public void set_Item(object key, object value)
	{
	}

	public ICollection Keys => null;

	public ICollection Values => null;

	public int Count => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	public MethodDictionary(IMethodMessage message)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	protected virtual IDictionary AllocInternalProperties()
	{
		return null;
	}

	public IDictionary GetInternalProperties()
	{
		return null;
	}

	private bool IsOverridenKey(string key)
	{
		return false;
	}

	protected virtual object GetMethodProperty(string key)
	{
		return null;
	}

	protected virtual void SetMethodProperty(string key, object value)
	{
	}

	public void Add(object key, object value)
	{
	}

	public bool Contains(object key)
	{
		return false;
	}

	public void Remove(object key)
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}
}
