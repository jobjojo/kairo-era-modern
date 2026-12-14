using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public sealed class GUIStyle
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	[NonSerialized]
	private GUIStyleState m_Normal;

	[NonSerialized]
	private GUIStyleState m_Hover;

	[NonSerialized]
	private GUIStyleState m_Active;

	[NonSerialized]
	private GUIStyleState m_Focused;

	[NonSerialized]
	private GUIStyleState m_OnNormal;

	[NonSerialized]
	private GUIStyleState m_OnHover;

	[NonSerialized]
	private GUIStyleState m_OnActive;

	[NonSerialized]
	private GUIStyleState m_OnFocused;

	[NonSerialized]
	private RectOffset m_Border;

	[NonSerialized]
	private RectOffset m_Padding;

	[NonSerialized]
	private RectOffset m_Margin;

	[NonSerialized]
	private RectOffset m_Overflow;

	[NonSerialized]
	private Font m_FontInternal;

	internal static bool showKeyboardFocus;

	private static GUIStyle s_None;

	public GUIStyleState normal
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState hover
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState active
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState onNormal
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState onHover
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState onActive
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState focused
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState onFocused
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RectOffset border
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RectOffset margin
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RectOffset padding
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RectOffset overflow
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[Obsolete]
	public Vector2 clipOffset
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Font font
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public float lineHeight => 0f;

	public static GUIStyle none => null;

	public bool isHeightDependantOnWidth => false;

	public string name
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

	public ImagePosition imagePosition
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return ImagePosition.ImageLeft;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public TextAnchor alignment
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return TextAnchor.UpperLeft;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool wordWrap
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public TextClipping clipping
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return TextClipping.Overflow;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public Vector2 contentOffset
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal Vector2 Internal_clipOffset
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float fixedWidth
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

	public float fixedHeight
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

	public bool stretchWidth
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool stretchHeight
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public int fontSize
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

	public FontStyle fontStyle
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return FontStyle.Normal;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool richText
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public GUIStyle()
	{
	}

	public GUIStyle(GUIStyle other)
	{
	}

	~GUIStyle()
	{
	}

	internal static void CleanupRoots()
	{
	}

	internal void InternalOnAfterDeserialize()
	{
	}

	private static void Internal_Draw(IntPtr target, Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void Draw(Rect position, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void Draw(Rect position, string text, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void Draw(Rect position, Texture image, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void Draw(Rect position, GUIContent content, int controlID)
	{
	}

	public void Draw(Rect position, GUIContent content, int controlID, bool on)
	{
	}

	public void DrawCursor(Rect position, GUIContent content, int controlID, int Character)
	{
	}

	internal void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition)
	{
	}

	public void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter)
	{
	}

	public static implicit operator GUIStyle(string str)
	{
		return null;
	}

	public Vector2 GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex)
	{
		return default;
	}

	public int GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition)
	{
		return 0;
	}

	internal int GetNumCharactersThatFitWithinWidth(string text, float width)
	{
		return 0;
	}

	public Vector2 CalcSize(GUIContent content)
	{
		return default;
	}

	internal Vector2 CalcSizeWithConstraints(GUIContent content, Vector2 constraints)
	{
		return default;
	}

	public Vector2 CalcScreenSize(Vector2 contentSize)
	{
		return default;
	}

	public float CalcHeight(GUIContent content, float width)
	{
		return 0f;
	}

	public void CalcMinMaxWidth(GUIContent content, out float minWidth, out float maxWidth)
	{
		minWidth = default;
		maxWidth = default;
	}

	public override string ToString()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private void Init()
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void InitCopy(GUIStyle other)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void Cleanup()
	{
	}

	[ThreadAndSerializationSafe]
	private IntPtr GetStyleStatePtr(int idx)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetStyleStatePtr(GUIStyle self, int idx, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void AssignStyleState(int idx, IntPtr srcStyleState)
	{
	}

	private IntPtr GetRectOffsetPtr(int idx)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetRectOffsetPtr(GUIStyle self, int idx, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void AssignRectOffset(int idx, IntPtr srcRectOffset)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_contentOffset(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_contentOffset(ref Vector2 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_Internal_clipOffset(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_Internal_clipOffset(ref Vector2 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static float Internal_GetLineHeight(IntPtr target)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	private void SetFontInternal(Font value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private Font GetFontInternalDuringLoadingThread()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private Font GetFontInternal()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_Draw(GUIContent content, ref Internal_DrawArguments arguments)
	{
	}

	private static void Internal_Draw2(IntPtr style, Rect position, GUIContent content, int controlID, bool on)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_Draw2(IntPtr style, ref Rect position, GUIContent content, int controlID, bool on)
	{
	}

	internal void SetMouseTooltip(string tooltip, Rect screenRect)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetMouseTooltip(GUIStyle self, string tooltip, ref Rect screenRect)
	{
	}

	private static void Internal_DrawPrefixLabel(IntPtr style, Rect position, GUIContent content, int controlID, bool on)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_DrawPrefixLabel(IntPtr style, ref Rect position, GUIContent content, int controlID, bool on)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static float Internal_GetCursorFlashOffset()
	{
		return 0f;
	}

	private static void Internal_DrawCursor(IntPtr target, Rect position, GUIContent content, int pos, Color cursorColor)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_DrawCursor(IntPtr target, ref Rect position, GUIContent content, int pos, ref Color cursorColor)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_DrawWithTextSelection(GUIContent content, ref Internal_DrawWithTextSelectionArguments arguments)
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal static void SetDefaultFont(Font font)
	{
	}

	internal static void Internal_GetCursorPixelPosition(IntPtr target, Rect position, GUIContent content, int cursorStringIndex, out Vector2 ret)
	{
		ret = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_GetCursorPixelPosition(IntPtr target, ref Rect position, GUIContent content, int cursorStringIndex, out Vector2 ret)
	{
		ret = default;
	}

	internal static int Internal_GetCursorStringIndex(IntPtr target, Rect position, GUIContent content, Vector2 cursorPixelPosition)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_Internal_GetCursorStringIndex(IntPtr target, ref Rect position, GUIContent content, ref Vector2 cursorPixelPosition)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	internal static int Internal_GetNumCharactersThatFitWithinWidth(IntPtr target, string text, float width)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	internal static void Internal_CalcSize(IntPtr target, GUIContent content, out Vector2 ret)
	{
		ret = default;
	}

	internal static void Internal_CalcSizeWithConstraints(IntPtr target, GUIContent content, Vector2 maxSize, out Vector2 ret)
	{
		ret = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_CalcSizeWithConstraints(IntPtr target, GUIContent content, ref Vector2 maxSize, out Vector2 ret)
	{
		ret = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static float Internal_CalcHeight(IntPtr target, GUIContent content, float width)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_CalcMinMaxWidth(IntPtr target, GUIContent content, out float minWidth, out float maxWidth)
	{
		minWidth = default;
		maxWidth = default;
	}
}
