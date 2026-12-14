using System.Runtime.Serialization;

namespace System.Collections.Specialized;

[Serializable]
public abstract class NameObjectCollectionBase : ICollection, IDeserializationCallback, IEnumerable, ISerializable
{
	internal class _Item
	{
		public string key;

		public object value;

		public _Item(string key, object value)
		{
		}
	}

	[Serializable]
	internal class _KeysEnumerator : IEnumerator
	{
		private NameObjectCollectionBase m_collection;

		private int m_position;

		public object Current => null;

		internal _KeysEnumerator(NameObjectCollectionBase collection)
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

	[Serializable]
	public class KeysCollection : ICollection, IEnumerable
	{
		private NameObjectCollectionBase m_collection;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		public int Count => 0;

		internal KeysCollection(NameObjectCollectionBase collection)
		{
		}

		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}

		public IEnumerator GetEnumerator()
		{
			return null;
		}
	}

	private Hashtable m_ItemsContainer;

	private _Item m_NullKeyItem;

	private ArrayList m_ItemsArray;

	private IHashCodeProvider m_hashprovider;

	private IComparer m_comparer;

	private int m_defCapacity;

	private bool m_readonly;

	private SerializationInfo infoCopy;

	private KeysCollection keyscoll;

	private IEqualityComparer equality_comparer;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	public virtual KeysCollection Keys => null;

	public virtual int Count => 0;

	protected bool IsReadOnly => false;

	protected NameObjectCollectionBase()
	{
	}

	protected NameObjectCollectionBase(SerializationInfo info, StreamingContext context)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	private void Init()
	{
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void OnDeserialization(object sender)
	{
	}

	protected void BaseAdd(string name, object value)
	{
	}

	protected object BaseGet(int index)
	{
		return null;
	}

	protected object BaseGet(string name)
	{
		return null;
	}

	protected string BaseGetKey(int index)
	{
		return null;
	}

	[System.MonoTODO]
	private _Item FindFirstMatchedItem(string name)
	{
		return null;
	}
}
