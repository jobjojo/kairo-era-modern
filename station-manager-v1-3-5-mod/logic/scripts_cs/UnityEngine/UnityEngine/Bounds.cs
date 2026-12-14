using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 24)]
[UsedByNativeCode]
public struct Bounds(Vector3 center, Vector3 size)
{
	private Vector3 m_Center = default;

	private Vector3 m_Extents = default;

	public Vector3 center
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 size
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 extents
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 min => default;

	public Vector3 max => default;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static bool operator ==(Bounds lhs, Bounds rhs)
	{
		return false;
	}

	public static bool operator !=(Bounds lhs, Bounds rhs)
	{
		return false;
	}

	public void SetMinMax(Vector3 min, Vector3 max)
	{
	}

	public void Encapsulate(Vector3 point)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
