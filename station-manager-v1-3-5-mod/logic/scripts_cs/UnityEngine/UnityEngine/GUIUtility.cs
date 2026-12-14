using System;
using UnityEngine.Scripting;

namespace UnityEngine;

public class GUIUtility
{
	internal static int s_SkinMode;

	internal static int s_OriginalID;

	internal static Vector2 s_EditorScreenPointOffset;

	internal static float pixelsPerPoint => 0f;

	internal static bool guiIsExiting { set; }

	public static int hotControl => 0;

	public static int keyboardControl => 0;

	public static string systemCopyBuffer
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

	internal static bool mouseUsed
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	internal static GUISkin GetDefaultSkin()
	{
		return null;
	}

	[RequiredByNativeCode]
	internal static bool ProcessEvent(int instanceID, IntPtr nativeEventPtr)
	{
		return false;
	}

	[RequiredByNativeCode]
	internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout)
	{
	}

	[RequiredByNativeCode]
	internal static void EndGUI(int layoutType)
	{
	}

	[RequiredByNativeCode]
	internal static bool EndGUIFromException(Exception exception)
	{
		return false;
	}

	[RequiredByNativeCode]
	internal static bool EndContainerGUIFromException(Exception exception)
	{
		return false;
	}

	internal static bool ShouldRethrowException(Exception exception)
	{
		return false;
	}

	internal static void CheckOnGUI()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static float Internal_GetPixelsPerPoint()
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	public static int GetControlID(int hint, FocusType focus)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int Internal_GetHotControl()
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int Internal_GetKeyboardControl()
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static GUISkin Internal_GetDefaultSkin(int skinMode)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_ExitGUI()
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal static int Internal_GetGUIDepth()
	{
		return 0;
	}
}
