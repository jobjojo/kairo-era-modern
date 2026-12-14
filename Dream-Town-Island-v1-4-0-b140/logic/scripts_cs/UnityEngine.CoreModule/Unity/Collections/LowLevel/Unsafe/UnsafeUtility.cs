using UnityEngine.Bindings;

namespace Unity.Collections.LowLevel.Unsafe;

[NativeHeader("Runtime/Export/Unsafe/UnsafeUtility.bindings.h")]
[StaticAccessor("UnsafeUtility", StaticAccessorType.DoubleColon)]
public static class UnsafeUtility
{
	private struct AlignOfHelper<T> where T : struct
	{
		public byte dummy;

		public T data;
	}

	public unsafe static T ReadArrayElement<T>(void* source, int index)
	{
		return default;
	}

	public unsafe static void WriteArrayElement<T>(void* destination, int index, T value)
	{
	}

	public static int SizeOf<T>() where T : struct
	{
		return 0;
	}

	public static int AlignOf<T>() where T : struct
	{
		return 0;
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void* Malloc(long size, int alignment, Allocator allocator)
	{
		return null;
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void Free(void* memory, Allocator allocator)
	{
	}

	[ThreadSafe(ThrowsException = true)]
	public unsafe static void MemCpy(void* destination, void* source, long size)
	{
	}
}
