using UnityEngine.Bindings;

namespace UnityEngine;

[StaticAccessor("GetQualitySettings()", StaticAccessorType.Dot)]
[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
public sealed class QualitySettings : Object
{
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
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType.Dot)]
		get
		{
			return ColorSpace.Gamma;
		}
	}

	[NativeName("GetCurrentIndex")]
	public static int GetQualityLevel()
	{
		return 0;
	}
}
