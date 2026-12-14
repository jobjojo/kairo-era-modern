using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/QualitySettingsTypes.h")]
[NativeHeader("Runtime/Camera/RenderSettings.h")]
[StaticAccessor("GetRenderSettings()", StaticAccessorType.Dot)]
public sealed class RenderSettings : Object
{
	[NativeProperty("LinearFogStart")]
	public static float fogStartDistance => 0f;

	[NativeProperty("LinearFogEnd")]
	public static float fogEndDistance => 0f;

	public static FogMode fogMode => (FogMode)0;

	public static float fogDensity => 0f;
}
