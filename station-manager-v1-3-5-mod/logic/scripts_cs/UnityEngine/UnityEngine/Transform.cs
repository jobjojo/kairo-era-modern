using System.Collections;
using UnityEngine.Scripting;

namespace UnityEngine;

public class Transform : Component, IEnumerable
{
	private sealed class Enumerator : IEnumerator
	{
		private Transform outer;

		private int currentIndex;

		public object Current => null;

		internal Enumerator(Transform outer)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public Vector3 position
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 right => default;

	public Vector3 up => default;

	public Vector3 forward => default;

	public Quaternion rotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Quaternion localRotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localScale
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Transform parent
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Transform parentInternal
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

	public Matrix4x4 worldToLocalMatrix => default;

	public int childCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_position(out Vector3 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_position(ref Vector3 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_localPosition(out Vector3 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_localPosition(ref Vector3 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_rotation(out Quaternion value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_rotation(ref Quaternion value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_localRotation(out Quaternion value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_localRotation(ref Quaternion value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_localScale(out Vector3 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_localScale(ref Vector3 value)
	{
	}

	public void SetParent(Transform parent)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SetParent(Transform parent, bool worldPositionStays)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_worldToLocalMatrix(out Matrix4x4 value)
	{
		value = default;
	}

	public Vector3 TransformPoint(Vector3 position)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_TransformPoint(Transform self, ref Vector3 position, out Vector3 value)
	{
		value = default;
	}

	public Vector3 InverseTransformPoint(Vector3 position)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_InverseTransformPoint(Transform self, ref Vector3 position, out Vector3 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	public void SetAsFirstSibling()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public bool IsChildOf(Transform parent)
	{
		return false;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public Transform GetChild(int index)
	{
		return null;
	}
}
