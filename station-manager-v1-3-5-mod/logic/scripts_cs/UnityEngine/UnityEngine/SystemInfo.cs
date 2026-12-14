using System;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class SystemInfo
{
	public static string operatingSystem
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static OperatingSystemFamily operatingSystemFamily
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return OperatingSystemFamily.Other;
		}
	}

	public static int processorCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public static int graphicsShaderLevel
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	[Obsolete]
	public static bool supportsRenderTextures
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool supportsImageEffects
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool supports3DTextures
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool supportsComputeShaders
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static string deviceUniqueIdentifier
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string deviceName
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string deviceModel
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static DeviceType deviceType
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return DeviceType.Unknown;
		}
	}

	[GeneratedByOldBindingsGenerator]
	public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
	{
		return false;
	}
}
