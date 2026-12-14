using System;
using System.Runtime.InteropServices;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0, Size = 44)]
public struct ContactFilter2D
{
	public bool useTriggers;

	public bool useLayerMask;

	public bool useDepth;

	public bool useOutsideDepth;

	public bool useNormalAngle;

	public bool useOutsideNormalAngle;

	public LayerMask layerMask;

	public float minDepth;

	public float maxDepth;

	public float minNormalAngle;

	public float maxNormalAngle;

	private void CheckConsistency()
	{
	}

	public void SetLayerMask(LayerMask layerMask)
	{
	}

	public void SetDepth(float minDepth, float maxDepth)
	{
	}

	internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth)
	{
		return default;
	}
}
