using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/Camera/RenderManager.h")]
[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Shaders/Shader.h")]
[RequireComponent(typeof(Transform))]
[NativeHeader("Runtime/Misc/GameObjectUtility.h")]
[NativeHeader("Runtime/Camera/Camera.h")]
[NativeHeader("Runtime/Graphics/RenderTexture.h")]
[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
public sealed class Camera : Behaviour
{
	public enum MonoOrStereoscopicEye
	{
		Left = 0,
		Right = 1,
		Mono = 2
	}

	public delegate void CameraCallback(Camera cam);

	public const float kMinAperture = 0.7f;

	public const float kMaxAperture = 32f;

	public const int kMinBladeCount = 3;

	public const int kMaxBladeCount = 11;

	public static CameraCallback onPreCull;

	public static CameraCallback onPreRender;

	public static CameraCallback onPostRender;

	[NativeProperty("Near")]
	public float nearClipPlane => 0f;

	[NativeProperty("Far")]
	public float farClipPlane => 0f;

	[NativeProperty("VerticalFieldOfView")]
	public float fieldOfView => 0f;

	public bool allowHDR => false;

	public float orthographicSize
	{
		set
		{
		}
	}

	public float depth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float aspect => 0f;

	public int cullingMask
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int eventMask => 0;

	public Color backgroundColor
	{
		set
		{
		}
	}

	public CameraClearFlags clearFlags
	{
		get
		{
			return (CameraClearFlags)0;
		}
		set
		{
		}
	}

	public DepthTextureMode depthTextureMode
	{
		get
		{
			return DepthTextureMode.None;
		}
		set
		{
		}
	}

	[NativeProperty("ScreenViewportRect")]
	public Rect pixelRect => default;

	public int pixelWidth
	{
		[FreeFunction("CameraScripting::GetPixelWidth", HasExplicitThis = true)]
		get
		{
			return 0;
		}
	}

	public int pixelHeight
	{
		[FreeFunction("CameraScripting::GetPixelHeight", HasExplicitThis = true)]
		get
		{
			return 0;
		}
	}

	public RenderTexture targetTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int targetDisplay => 0;

	public Matrix4x4 worldToCameraMatrix => default;

	public Matrix4x4 projectionMatrix => default;

	public static Camera main
	{
		[FreeFunction("FindMainCamera")]
		get
		{
			return null;
		}
	}

	public static Camera current
	{
		[FreeFunction("GetCurrentCameraPPtr")]
		get
		{
			return null;
		}
	}

	public static int allCamerasCount => 0;

	public Vector3 WorldToScreenPoint(Vector3 position, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Vector3 WorldToViewportPoint(Vector3 position, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Vector3 WorldToScreenPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 WorldToViewportPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 ScreenToViewportPoint(Vector3 position)
	{
		return default;
	}

	private Ray ScreenPointToRay(Vector2 pos, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Ray ScreenPointToRay(Vector3 pos, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Ray ScreenPointToRay(Vector3 pos)
	{
		return default;
	}

	[FreeFunction("CameraScripting::GetAllCamerasCount")]
	private static int GetAllCamerasCount()
	{
		return 0;
	}

	[FreeFunction("CameraScripting::GetAllCameras")]
	private static int GetAllCamerasImpl([Out][NotNull("ArgumentNullException")] Camera[] cam)
	{
		return 0;
	}

	public static int GetAllCameras(Camera[] cameras)
	{
		return 0;
	}

	[FreeFunction("CameraScripting::Render", HasExplicitThis = true)]
	public void Render()
	{
	}

	[FreeFunction("CameraScripting::RenderWithShader", HasExplicitThis = true)]
	public void RenderWithShader(Shader shader, string replacementTag)
	{
	}

	[FreeFunction("CameraScripting::SetupCurrent")]
	public static void SetupCurrent(Camera cur)
	{
	}

	[FreeFunction("CameraScripting::CopyFrom", HasExplicitThis = true)]
	public void CopyFrom(Camera other)
	{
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

	[SpecialName]
	private void set_backgroundColor_Injected(ref Color value)
	{
	}

	[SpecialName]
	private void get_pixelRect_Injected(out Rect ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_worldToCameraMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_projectionMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	private void WorldToScreenPoint_Injected(ref Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret)
	{
		ret = default;
	}

	private void WorldToViewportPoint_Injected(ref Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret)
	{
		ret = default;
	}

	private void ScreenToViewportPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	private void ScreenPointToRay_Injected(ref Vector2 pos, MonoOrStereoscopicEye eye, out Ray ret)
	{
		ret = default;
	}
}
