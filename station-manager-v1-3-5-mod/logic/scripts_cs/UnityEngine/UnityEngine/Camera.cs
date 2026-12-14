using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public sealed class Camera : Behaviour
{
	public delegate void CameraCallback(Camera cam);

	public static CameraCallback onPreCull;

	public static CameraCallback onPreRender;

	public static CameraCallback onPostRender;

	public float fieldOfView
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
	}

	public float nearClipPlane
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
	}

	public float farClipPlane
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
	}

	[Obsolete]
	public bool hdr
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public float orthographicSize
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public float depth
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public float aspect
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
	}

	public int cullingMask
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int eventMask
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public Color backgroundColor
	{
		set
		{
		}
	}

	public Rect pixelRect => default;

	public RenderTexture targetTexture
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int pixelWidth
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public int pixelHeight
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public Matrix4x4 worldToCameraMatrix => default;

	public Matrix4x4 projectionMatrix => default;

	public CameraClearFlags clearFlags
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return (CameraClearFlags)0;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int targetDisplay
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public static Camera main
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static int allCamerasCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public DepthTextureMode depthTextureMode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return DepthTextureMode.None;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_backgroundColor(ref Color value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_pixelRect(out Rect value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_worldToCameraMatrix(out Matrix4x4 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_projectionMatrix(out Matrix4x4 value)
	{
		value = default;
	}

	public Vector3 WorldToViewportPoint(Vector3 position)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_WorldToViewportPoint(Camera self, ref Vector3 position, out Vector3 value)
	{
		value = default;
	}

	public Vector3 ScreenToViewportPoint(Vector3 position)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ScreenToViewportPoint(Camera self, ref Vector3 position, out Vector3 value)
	{
		value = default;
	}

	public Ray ScreenPointToRay(Vector3 position)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ScreenPointToRay(Camera self, ref Vector3 position, out Ray value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	public static int GetAllCameras(Camera[] cameras)
	{
		return 0;
	}

	[RequiredByNativeCode]
	private static void FireOnPreCull(Camera cam)
	{
	}

	[RequiredByNativeCode]
	private static void FireOnPreRender(Camera cam)
	{
	}

	[RequiredByNativeCode]
	private static void FireOnPostRender(Camera cam)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void Render()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void RenderWithShader(Shader shader, string replacementTag)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void CopyFrom(Camera other)
	{
	}

	internal GameObject RaycastTry(Ray ray, float distance, int layerMask)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static GameObject INTERNAL_CALL_RaycastTry(Camera self, ref Ray ray, float distance, int layerMask)
	{
		return null;
	}

	internal GameObject RaycastTry2D(Ray ray, float distance, int layerMask)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static GameObject INTERNAL_CALL_RaycastTry2D(Camera self, ref Ray ray, float distance, int layerMask)
	{
		return null;
	}
}
