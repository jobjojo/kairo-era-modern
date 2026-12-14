using System.Collections.Generic;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine;

public class GUILayoutUtility
{
	internal sealed class LayoutCache
	{
		internal GUILayoutGroup topLevel;

		internal GenericStack layoutGroups;

		internal GUILayoutGroup windows;

		internal LayoutCache()
		{
		}
	}

	private static Dictionary<int, LayoutCache> s_StoredLayouts;

	private static Dictionary<int, LayoutCache> s_StoredWindows;

	internal static LayoutCache current;

	internal static readonly Rect kDummyRect;

	private static GUIStyle s_SpaceStyle;

	internal static GUIStyle spaceStyle => null;

	internal static LayoutCache SelectIDList(int instanceID, bool isWindow)
	{
		return null;
	}

	internal static void Begin(int instanceID)
	{
	}

	internal static void BeginWindow(int windowID, GUIStyle style, GUILayoutOption[] options)
	{
	}

	internal static void Layout()
	{
	}

	internal static void LayoutFromEditorWindow()
	{
	}

	internal static void LayoutFreeGroup(GUILayoutGroup toplevel)
	{
	}

	private static void LayoutSingleGroup(GUILayoutGroup i)
	{
	}

	private static Rect Internal_GetWindowRect(int windowID)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_GetWindowRect(int windowID, out Rect value)
	{
		value = default;
	}

	private static void Internal_MoveWindow(int windowID, Rect r)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_MoveWindow(int windowID, ref Rect r)
	{
	}
}
