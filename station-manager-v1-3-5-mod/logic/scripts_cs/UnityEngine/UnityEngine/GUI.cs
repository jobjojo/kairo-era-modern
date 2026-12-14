using System;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine;

public class GUI
{
	public delegate void WindowFunction(int id);

	private static float s_ScrollStepSize;

	private static int s_HotTextField;

	private static readonly int s_BoxHash;

	private static readonly int s_RepeatButtonHash;

	private static readonly int s_ToggleHash;

	private static readonly int s_ButtonGridHash;

	private static readonly int s_SliderHash;

	private static readonly int s_BeginGroupHash;

	private static readonly int s_ScrollviewHash;

	private static GUISkin s_Skin;

	private static GenericStack s_ScrollViewStates;

	internal static DateTime nextScrollStepTime { set; }

	public static GUISkin skin
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static Color color => default;

	public static bool changed
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	internal static Material blendMaterial
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	internal static Material blitMaterial
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	static GUI()
	{
	}

	internal static void DoSetSkin(GUISkin newSkin)
	{
	}

	public static void Label(Rect position, string text, GUIStyle style)
	{
	}

	public static void Label(Rect position, GUIContent content, GUIStyle style)
	{
	}

	public static void DrawTextureWithTexCoords(Rect position, Texture image, Rect texCoords, bool alphaBlend)
	{
	}

	public static void BeginGroup(Rect position)
	{
	}

	public static void BeginGroup(Rect position, GUIContent content, GUIStyle style)
	{
	}

	public static void EndGroup()
	{
	}

	[RequiredByNativeCode]
	internal static void CallWindowDelegate(WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_get_color(out Color value)
	{
		value = default;
	}

	private static void DoLabel(Rect position, GUIContent content, IntPtr style)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_DoLabel(ref Rect position, GUIContent content, IntPtr style)
	{
	}
}
