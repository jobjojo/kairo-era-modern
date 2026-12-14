using System;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[NativeHeader("Runtime/Shaders/GraphicsCapsScriptBindings.h")]
[NativeHeader("Runtime/Camera/RenderLoops/MotionVectorRenderLoop.h")]
[NativeHeader("Runtime/Misc/SystemInfo.h")]
public sealed class SystemInfo
{
	public static string operatingSystem => null;

	public static OperatingSystemFamily operatingSystemFamily => OperatingSystemFamily.Other;

	public static int processorCount => 0;

	public static string deviceUniqueIdentifier => null;

	public static string deviceName => null;

	public static string deviceModel => null;

	public static DeviceType deviceType => DeviceType.Unknown;

	public static int graphicsShaderLevel => 0;

	[Obsolete("supportsRenderTextures always returns true, no need to call it")]
	public static bool supportsRenderTextures => false;

	[Obsolete("supportsImageEffects always returns true, no need to call it")]
	public static bool supportsImageEffects => false;

	public static bool supports3DTextures => false;

	public static bool supportsComputeShaders => false;

	public static int supportedRandomWriteTargetCount => 0;

	public static int maxTextureSize => 0;

	internal static int maxRenderTextureSize => 0;

	public static long maxGraphicsBufferSize => 0L;

	public static bool supportsIndirectArgumentsBuffer => false;

	private static bool IsValidEnumValue(Enum value)
	{
		return false;
	}

	public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
	{
		return false;
	}

	public static bool SupportsTextureFormat(TextureFormat format)
	{
		return false;
	}

	[FreeFunction("systeminfo::GetOperatingSystem")]
	private static string GetOperatingSystem()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetOperatingSystemFamily")]
	private static OperatingSystemFamily GetOperatingSystemFamily()
	{
		return OperatingSystemFamily.Other;
	}

	[FreeFunction("systeminfo::GetProcessorCount")]
	private static int GetProcessorCount()
	{
		return 0;
	}

	[FreeFunction("systeminfo::GetDeviceUniqueIdentifier")]
	private static string GetDeviceUniqueIdentifier()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetDeviceName")]
	private static string GetDeviceName()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetDeviceModel")]
	private static string GetDeviceModel()
	{
		return null;
	}

	[FreeFunction("systeminfo::GetDeviceType")]
	private static DeviceType GetDeviceType()
	{
		return DeviceType.Unknown;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsShaderLevel")]
	private static int GetGraphicsShaderLevel()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::Supports3DTextures")]
	private static bool Supports3DTextures()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsComputeShaders")]
	private static bool SupportsComputeShaders()
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportedRandomWriteTargetCount")]
	private static int SupportedRandomWriteTargetCount()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::HasRenderTexture")]
	private static bool HasRenderTextureNative(RenderTextureFormat format)
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureFormat")]
	private static bool SupportsTextureFormatNative(TextureFormat format)
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureSize")]
	private static int GetMaxTextureSize()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetMaxRenderTextureSize")]
	private static int GetMaxRenderTextureSize()
	{
		return 0;
	}

	[FreeFunction("ScriptingGraphicsCaps::MaxGraphicsBufferSize")]
	private static long MaxGraphicsBufferSize()
	{
		return 0L;
	}

	[FreeFunction("ScriptingGraphicsCaps::IsFormatSupported")]
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage)
	{
		return false;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetCompatibleFormat")]
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage)
	{
		return GraphicsFormat.None;
	}

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsFormat")]
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format)
	{
		return GraphicsFormat.None;
	}

	[FreeFunction("ScriptingGraphicsCaps::SupportsIndirectArgumentsBuffer")]
	private static bool SupportsIndirectArgumentsBuffer()
	{
		return false;
	}
}
