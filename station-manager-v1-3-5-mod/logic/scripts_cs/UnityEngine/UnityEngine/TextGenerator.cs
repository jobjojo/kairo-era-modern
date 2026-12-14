using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UsedByNativeCode]
public sealed class TextGenerator : IDisposable
{
	internal IntPtr m_Ptr;

	private string m_LastString;

	private TextGenerationSettings m_LastSettings;

	private bool m_HasGenerated;

	private TextGenerationError m_LastValid;

	private readonly List<UIVertex> m_Verts;

	private readonly List<UICharInfo> m_Characters;

	private readonly List<UILineInfo> m_Lines;

	private bool m_CachedVerts;

	private bool m_CachedCharacters;

	private bool m_CachedLines;

	public IList<UIVertex> verts => null;

	public IList<UICharInfo> characters => null;

	public IList<UILineInfo> lines => null;

	public Rect rectExtents => default;

	public int characterCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public int characterCountVisible => 0;

	public int lineCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public TextGenerator()
	{
	}

	public TextGenerator(int initialCapacity)
	{
	}

	~TextGenerator()
	{
	}

	void IDisposable.Dispose()
	{
	}

	private TextGenerationSettings ValidatedSettings(TextGenerationSettings settings)
	{
		return default;
	}

	public void Invalidate()
	{
	}

	public void GetCharacters(List<UICharInfo> characters)
	{
	}

	public void GetLines(List<UILineInfo> lines)
	{
	}

	public void GetVertices(List<UIVertex> vertices)
	{
	}

	public float GetPreferredWidth(string str, TextGenerationSettings settings)
	{
		return 0f;
	}

	public float GetPreferredHeight(string str, TextGenerationSettings settings)
	{
		return 0f;
	}

	public bool PopulateWithErrors(string str, TextGenerationSettings settings, GameObject context)
	{
		return false;
	}

	public bool Populate(string str, TextGenerationSettings settings)
	{
		return false;
	}

	private TextGenerationError PopulateWithError(string str, TextGenerationSettings settings)
	{
		return TextGenerationError.None;
	}

	private TextGenerationError PopulateAlways(string str, TextGenerationSettings settings)
	{
		return TextGenerationError.None;
	}

	[GeneratedByOldBindingsGenerator]
	private void Init()
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void Dispose_cpp()
	{
	}

	internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, VerticalWrapMode verticalOverFlow, HorizontalWrapMode horizontalOverflow, bool updateBounds, TextAnchor anchor, Vector2 extents, Vector2 pivot, bool generateOutOfBounds, bool alignByGeometry, out TextGenerationError error)
	{
		error = default;
		return false;
	}

	internal bool Populate_Internal_cpp(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error)
	{
		error = default;
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_Populate_Internal_cpp(TextGenerator self, string str, Font font, ref Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error)
	{
		error = default;
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_rectExtents(out Rect value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void GetVerticesInternal(object vertices)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void GetCharactersInternal(object characters)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void GetLinesInternal(object lines)
	{
	}
}
