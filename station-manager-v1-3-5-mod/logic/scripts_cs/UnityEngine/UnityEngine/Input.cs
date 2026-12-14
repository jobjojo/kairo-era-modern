using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Input
{
	private static Gyroscope m_MainGyro;

	public static Vector3 mousePosition => default;

	public static Vector2 mouseScrollDelta => default;

	public static bool mousePresent
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static int touchCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public static bool touchSupported
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool multiTouchEnabled
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static IMECompositionMode imeCompositionMode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return IMECompositionMode.Auto;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public static string compositionString
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static Vector2 compositionCursorPos
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	private static bool GetKeyInt(int key)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool GetKeyDownInt(int key)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static float GetAxis(string axisName)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	public static float GetAxisRaw(string axisName)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool GetButtonDown(string buttonName)
	{
		return false;
	}

	public static bool GetKey(KeyCode key)
	{
		return false;
	}

	public static bool GetKeyDown(KeyCode key)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool GetMouseButton(int button)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool GetMouseButtonDown(int button)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool GetMouseButtonUp(int button)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_get_mousePosition(out Vector3 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_get_mouseScrollDelta(out Vector2 value)
	{
		value = default;
	}

	public static Touch GetTouch(int index)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetTouch(int index, out Touch value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_get_compositionCursorPos(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_set_compositionCursorPos(ref Vector2 value)
	{
	}
}
