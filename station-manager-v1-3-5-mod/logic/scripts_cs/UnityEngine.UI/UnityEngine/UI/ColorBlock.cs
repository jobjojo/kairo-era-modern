using System;
using System.Runtime.InteropServices;

namespace UnityEngine.UI;

[Serializable]
[StructLayout((LayoutKind)0, Size = 72)]
public struct ColorBlock : IEquatable<ColorBlock>
{
	[SerializeField]
	private Color m_NormalColor;

	[SerializeField]
	private Color m_HighlightedColor;

	[SerializeField]
	private Color m_PressedColor;

	[SerializeField]
	private Color m_DisabledColor;

	[SerializeField]
	private float m_ColorMultiplier;

	[SerializeField]
	private float m_FadeDuration;

	public Color normalColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color highlightedColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color pressedColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color disabledColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float colorMultiplier
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float fadeDuration
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public static ColorBlock defaultColorBlock => default;

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(ColorBlock other)
	{
		return false;
	}

	public static bool operator ==(ColorBlock point1, ColorBlock point2)
	{
		return false;
	}

	public static bool operator !=(ColorBlock point1, ColorBlock point2)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
