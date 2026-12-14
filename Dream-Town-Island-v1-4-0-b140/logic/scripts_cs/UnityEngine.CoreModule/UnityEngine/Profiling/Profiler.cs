using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Profiling;

[NativeHeader("Runtime/ScriptingBackend/ScriptingApi.h")]
[NativeHeader("Runtime/Utilities/MemoryUtilities.h")]
[UsedByNativeCode]
[MovedFrom("UnityEngine")]
[NativeHeader("Runtime/Profiler/Profiler.h")]
[NativeHeader("Runtime/Allocator/MemoryManager.h")]
[NativeHeader("Runtime/Profiler/ScriptBindings/Profiler.bindings.h")]
public sealed class Profiler
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[Conditional("ENABLE_PROFILER")]
	public static void BeginSample(string name)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void ValidateArguments(string name)
	{
	}

	[NativeMethod(Name = "ProfilerBindings::BeginSample", IsFreeFunction = true, IsThreadSafe = true)]
	private static void BeginSampleImpl(string name, Object targetObject)
	{
	}

	[NativeMethod(Name = "ProfilerBindings::EndSample", IsFreeFunction = true, IsThreadSafe = true)]
	[Conditional("ENABLE_PROFILER")]
	public static void EndSample()
	{
	}
}
