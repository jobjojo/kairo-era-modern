using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 16)]
[UsedByNativeCode]
public struct Rect(float x, float y, float width, float height)
{
	private float m_XMin = 0f;

	private float m_YMin = 0f;

	private float m_Width = 0f;

	private float m_Height = 0f;

	public float x
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float y
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector2 position => default;

	public Vector2 center => default;

	public Vector2 min => default;

	public Vector2 max => default;

	public float width
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float height
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector2 size => default;

	public float xMin
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float yMin
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float xMax
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float yMax
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool Contains(Vector2 point)
	{
		return false;
	}

	public bool Contains(Vector3 point)
	{
		return false;
	}

	private static Rect OrderMinMax(Rect rect)
	{
		return default;
	}

	public bool Overlaps(Rect other)
	{
		return false;
	}

	public bool Overlaps(Rect other, bool allowInverse)
	{
		return false;
	}

	public static bool operator !=(Rect lhs, Rect rhs)
	{
		return false;
	}

	public static bool operator ==(Rect lhs, Rect rhs)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
