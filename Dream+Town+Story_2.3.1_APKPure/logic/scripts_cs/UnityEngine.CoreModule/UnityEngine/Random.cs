using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Export/Random/Random.bindings.h")]
public static class Random
{
	public static float value
	{
		[FreeFunction]
		get
		{
			return 0f;
		}
	}

	[FreeFunction]
	public static float Range(float minInclusive, float maxInclusive)
	{
		return 0f;
	}

	public static int Range(int minInclusive, int maxExclusive)
	{
		return 0;
	}

	[FreeFunction]
	private static int RandomRangeInt(int minInclusive, int maxExclusive)
	{
		return 0;
	}
}
