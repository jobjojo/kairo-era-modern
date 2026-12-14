using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Resources;

public sealed class ResourceReader : IEnumerable, IDisposable, IResourceReader
{
	[StructLayout((LayoutKind)0, Size = 16)]
	private struct ResourceInfo(string resourceName, long valuePosition, int type_index)
	{
		public readonly long ValuePosition = 0L;

		public readonly string ResourceName = null;

		public readonly int TypeIndex = 0;
	}

	[StructLayout((LayoutKind)0, Size = 8)]
	private struct ResourceCacheItem(string name, object value)
	{
		public readonly string ResourceName = null;

		public readonly object ResourceValue = null;
	}

	internal sealed class ResourceEnumerator : IEnumerator, IDictionaryEnumerator
	{
		private ResourceReader reader;

		private int index;

		private bool finished;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public object Current => null;

		internal ResourceEnumerator(ResourceReader readerToEnumerate)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		private void FillCache()
		{
		}
	}

	private BinaryReader reader;

	private object readerLock;

	private IFormatter formatter;

	internal int resourceCount;

	private int typeCount;

	private string[] typeNames;

	private int[] hashes;

	private ResourceInfo[] infos;

	private int dataSectionOffset;

	private long nameSectionOffset;

	private int resource_ver;

	private ResourceCacheItem[] cache;

	private object cache_lock;

	public ResourceReader(Stream stream)
	{
	}

	public ResourceReader(string fileName)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	void IDisposable.Dispose()
	{
	}

	private void ReadHeaders()
	{
	}

	private void CreateResourceInfo(long position, ref ResourceInfo info)
	{
	}

	private int Read7BitEncodedInt()
	{
		return 0;
	}

	private object ReadValueVer2(int type_index)
	{
		return null;
	}

	private object ReadValueVer1(Type type)
	{
		return null;
	}

	private object ReadNonPredefinedValue(Type exp_type)
	{
		return null;
	}

	private void LoadResourceValues(ResourceCacheItem[] store)
	{
	}

	public void Close()
	{
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	private void Dispose(bool disposing)
	{
	}
}
