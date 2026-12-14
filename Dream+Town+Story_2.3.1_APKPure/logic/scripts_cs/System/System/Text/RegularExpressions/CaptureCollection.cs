using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Text.RegularExpressions;

[DebuggerTypeProxy(typeof(CollectionDebuggerProxy<Capture>))]
[DebuggerDisplay("Count = {Count}")]
public class CaptureCollection : IList<Capture>, ICollection<Capture>, IEnumerable<Capture>, IEnumerable, IReadOnlyList<Capture>, IReadOnlyCollection<Capture>, IList, ICollection
{
	[Serializable]
	private sealed class Enumerator : IEnumerator<Capture>, IDisposable, IEnumerator
	{
		private readonly CaptureCollection _collection;

		private int _index;

		public Capture Current => null;

		object IEnumerator.Current => null;

		internal Enumerator(CaptureCollection collection)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		void IDisposable.Dispose()
		{
		}
	}

	private readonly Group _group;

	private readonly int _capcount;

	private Capture[] _captures;

	public bool IsReadOnly => false;

	public int Count => 0;

	public Capture this[int i] => null;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	Capture IList<Capture>.this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	bool IList.IsFixedSize => false;

	object IList.this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	IEnumerator<Capture> IEnumerable<Capture>.GetEnumerator()
	{
		return null;
	}

	private Capture GetCapture(int i)
	{
		return null;
	}

	internal void ForceInitialized()
	{
	}

	public void CopyTo(Array array, int arrayIndex)
	{
	}

	public void CopyTo(Capture[] array, int arrayIndex)
	{
	}

	int IList<Capture>.IndexOf(Capture item)
	{
		return 0;
	}

	void IList<Capture>.Insert(int index, Capture item)
	{
	}

	void IList<Capture>.RemoveAt(int index)
	{
	}

	void ICollection<Capture>.Add(Capture item)
	{
	}

	void ICollection<Capture>.Clear()
	{
	}

	bool ICollection<Capture>.Contains(Capture item)
	{
		return false;
	}

	bool ICollection<Capture>.Remove(Capture item)
	{
		return false;
	}

	int IList.Add(object value)
	{
		return 0;
	}

	void IList.Clear()
	{
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}

	void IList.RemoveAt(int index)
	{
	}

	internal CaptureCollection()
	{
	}
}
