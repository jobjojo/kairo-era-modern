using System.Runtime.InteropServices;

namespace UnityEngineInternal;

[StructLayout((LayoutKind)0, Size = 1)]
public struct MathfInternal
{
	public static float FloatMinNormal;

	public static float FloatMinDenormal;

	public static bool IsFlushToZeroEnabled;
}
