using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StaticAccessor("GetQualitySettings()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
public sealed class QualitySettings : Object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<int, int> activeQualityLevelChanged;

	public static int vSyncCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int antiAliasing => 0;

	[NativeProperty("QualitySettingsNames")]
	public static string[] names => null;

	public static ColorSpace activeColorSpace
	{
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType.Dot)]
		[NativeName("GetColorSpace")]
		get
		{
			return ColorSpace.Gamma;
		}
	}

	[RequiredByNativeCode]
	internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel)
	{
	}

	[NativeName("GetCurrentIndex")]
	public static int GetQualityLevel()
	{
		return 0;
	}
}
