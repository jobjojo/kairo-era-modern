using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Internal;

namespace Unity.Collections;

[NativeContainer]
[DebuggerDisplay("Length = {Length}")]
[NativeContainerSupportsDeallocateOnJobCompletion]
[DebuggerTypeProxy(typeof(NativeArrayDebugView<>))]
[NativeContainerSupportsDeferredConvertListToArray]
[NativeContainerSupportsMinMaxWriteRestriction]
public unsafe struct NativeArray<T>(T[] array, Allocator allocator) : IDisposable, IEnumerable<T>, IEnumerable, IEquatable<NativeArray<T>> where T : struct
{
	[ExcludeFromDocs]
	public struct Enumerator(ref NativeArray<T> array) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private NativeArray<T> m_Array = default;

		private int m_Index = 0;

		public T Current => default;

		object IEnumerator.Current => null;

		public void Dispose()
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

	[NativeDisableUnsafePtrRestriction]
	internal unsafe void* m_Buffer = null;

	internal int m_Length = 0;

	internal Allocator m_AllocatorLabel = Allocator.Invalid;

	public int Length => 0;

	public T this[int index]
	{
		get
		{
			return default;
		}
		[WriteAccessRequired]
		set
		{
		}
	}

	public bool IsCreated => false;

	private static void Allocate(int length, Allocator allocator, out NativeArray<T> array)
	{
		array = default;
	}

	[WriteAccessRequired]
	public void Dispose()
	{
	}

	public T[] ToArray()
	{
		return null;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public bool Equals(NativeArray<T> other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static void Copy(T[] src, NativeArray<T> dst)
	{
	}

	public static void Copy(NativeArray<T> src, T[] dst, int length)
	{
	}

	public static void Copy(T[] src, int srcIndex, NativeArray<T> dst, int dstIndex, int length)
	{
	}

	public static void Copy(NativeArray<T> src, int srcIndex, T[] dst, int dstIndex, int length)
	{
	}
}
