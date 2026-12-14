using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Collections;

[Serializable]
public class Hashtable : IEnumerable, ICloneable, ISerializable, ICollection, IDictionary, IDeserializationCallback
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 8)]
	internal struct Slot
	{
		internal object key;

		internal object value;
	}

	[Serializable]
	internal class KeyMarker
	{
		public static readonly KeyMarker Removed;
	}

	private enum EnumeratorMode
	{
		KEY_MODE = 0,
		VALUE_MODE = 1,
		ENTRY_MODE = 2
	}

	[Serializable]
	private sealed class Enumerator : IEnumerator, IDictionaryEnumerator
	{
		private Hashtable host;

		private int stamp;

		private int pos;

		private int size;

		private EnumeratorMode mode;

		private object currentKey;

		private object currentValue;

		private static readonly string xstr;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public object Current => null;

		public Enumerator(Hashtable host, EnumeratorMode mode)
		{
		}

		private void FailFast()
		{
		}

		public void Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	[Serializable]
	private class HashKeys : IEnumerable, ICollection
	{
		private Hashtable host;

		public virtual int Count => 0;

		public virtual bool IsSynchronized => false;

		public virtual object SyncRoot => null;

		public HashKeys(Hashtable host)
		{
		}

		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}
	}

	[Serializable]
	private class HashValues : IEnumerable, ICollection
	{
		private Hashtable host;

		public virtual int Count => 0;

		public virtual bool IsSynchronized => false;

		public virtual object SyncRoot => null;

		public HashValues(Hashtable host)
		{
		}

		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}
	}

	[Serializable]
	private class SyncHashtable : Hashtable, IEnumerable
	{
		private Hashtable host;

		public override int Count => 0;

		public override bool IsSynchronized => false;

		public override object SyncRoot => null;

		public override ICollection Keys => null;

		public override ICollection Values => null;

		// C# has no syntax for parameterized property 'Item'.
		public override object get_Item(object key)
		{
			return null;
		}

		public override void set_Item(object key, object value)
		{
		}

		public SyncHashtable(Hashtable host)
		{
		}

		internal SyncHashtable(SerializationInfo info, StreamingContext context)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		public override void CopyTo(Array array, int arrayIndex)
		{
		}

		public override void Add(object key, object value)
		{
		}

		public override void Clear()
		{
		}

		public override bool Contains(object key)
		{
			return false;
		}

		public override IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		public override void Remove(object key)
		{
		}

		public override bool ContainsKey(object key)
		{
			return false;
		}

		public override object Clone()
		{
			return null;
		}
	}

	private const int CHAIN_MARKER = int.MinValue;

	private int inUse;

	private int modificationCount;

	private float loadFactor;

	private Slot[] table;

	private int[] hashes;

	private int threshold;

	private HashKeys hashKeys;

	private HashValues hashValues;

	private IHashCodeProvider hcpRef;

	private IComparer comparerRef;

	private SerializationInfo serializationInfo;

	private IEqualityComparer equalityComparer;

	private static readonly int[] primeTbl;

	[Obsolete]
	protected IComparer comparer
	{
		set
		{
		}
	}

	[Obsolete]
	protected IHashCodeProvider hcp
	{
		set
		{
		}
	}

	public virtual int Count => 0;

	public virtual bool IsSynchronized => false;

	public virtual object SyncRoot => null;

	public virtual ICollection Keys => null;

	public virtual ICollection Values => null;

	// C# has no syntax for parameterized property 'Item'.
	public virtual object get_Item(object key)
	{
		return null;
	}

	public virtual void set_Item(object key, object value)
	{
	}

	public Hashtable()
	{
	}

	[Obsolete]
	public Hashtable(int capacity, float loadFactor, IHashCodeProvider hcp, IComparer comparer)
	{
	}

	public Hashtable(int capacity, float loadFactor)
	{
	}

	public Hashtable(int capacity)
	{
	}

	internal Hashtable(Hashtable source)
	{
	}

	[Obsolete]
	public Hashtable(int capacity, IHashCodeProvider hcp, IComparer comparer)
	{
	}

	[Obsolete]
	public Hashtable(IDictionary d, float loadFactor, IHashCodeProvider hcp, IComparer comparer)
	{
	}

	[Obsolete]
	public Hashtable(IDictionary d, IHashCodeProvider hcp, IComparer comparer)
	{
	}

	[Obsolete]
	public Hashtable(IHashCodeProvider hcp, IComparer comparer)
	{
	}

	public Hashtable(SerializationInfo info, StreamingContext context)
	{
	}

	public Hashtable(int capacity, IEqualityComparer equalityComparer)
	{
	}

	public Hashtable(int capacity, float loadFactor, IEqualityComparer equalityComparer)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public virtual void CopyTo(Array array, int arrayIndex)
	{
	}

	public virtual void Add(object key, object value)
	{
	}

	public virtual void Clear()
	{
	}

	public virtual bool Contains(object key)
	{
		return false;
	}

	public virtual IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual void Remove(object key)
	{
	}

	public virtual bool ContainsKey(object key)
	{
		return false;
	}

	public virtual object Clone()
	{
		return null;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	[MonoTODO]
	public virtual void OnDeserialization(object sender)
	{
	}

	public static Hashtable Synchronized(Hashtable table)
	{
		return null;
	}

	protected virtual int GetHash(object key)
	{
		return 0;
	}

	protected virtual bool KeyEquals(object item, object key)
	{
		return false;
	}

	private void AdjustThreshold()
	{
	}

	private void SetTable(Slot[] table, int[] hashes)
	{
	}

	private int Find(object key)
	{
		return 0;
	}

	private void Rehash()
	{
	}

	private void PutImpl(object key, object value, bool overwrite)
	{
	}

	private void CopyToArray(Array arr, int i, EnumeratorMode mode)
	{
	}

	internal static bool TestPrime(int x)
	{
		return false;
	}

	internal static int CalcPrime(int x)
	{
		return 0;
	}

	internal static int ToPrime(int x)
	{
		return 0;
	}
}
