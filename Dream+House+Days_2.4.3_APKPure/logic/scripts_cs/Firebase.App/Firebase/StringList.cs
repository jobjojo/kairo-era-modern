using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Firebase;

internal class StringList : IDisposable, IEnumerable, IList<string>, ICollection<string>, IEnumerable<string>
{
	public sealed class StringListEnumerator : IEnumerator, IEnumerator<string>, IDisposable
	{
		private StringList collectionRef;

		private int currentIndex;

		private object currentObject;

		private int currentSize;

		public string Current => null;

		object IEnumerator.Current => global_003A_003ASystem_002ECollections_002EIEnumerator_002Eget_Current();

		public StringListEnumerator(StringList collection)
		{
		}

		private object global_003A_003ASystem_002ECollections_002EIEnumerator_002Eget_Current()
		{
			return null;
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public void Dispose()
		{
		}
	}

	private HandleRef swigCPtr;

	protected bool swigCMemOwn;

	public bool IsReadOnly => false;

	public string this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Count => 0;

	internal StringList(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	~StringList()
	{
	}

	public void Dispose()
	{
	}

	public virtual void Dispose(bool disposing)
	{
	}

	public void CopyTo(string[] array, int arrayIndex)
	{
	}

	public void CopyTo(int index, string[] array, int arrayIndex, int count)
	{
	}

	IEnumerator<string> IEnumerable<string>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Clear()
	{
	}

	public void Add(string x)
	{
	}

	private uint size()
	{
		return 0u;
	}

	private string getitemcopy(int index)
	{
		return null;
	}

	private string getitem(int index)
	{
		return null;
	}

	private void setitem(int index, string val)
	{
	}

	public void Insert(int index, string x)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public bool Contains(string value)
	{
		return false;
	}

	public int IndexOf(string value)
	{
		return 0;
	}

	public bool Remove(string value)
	{
		return false;
	}
}
