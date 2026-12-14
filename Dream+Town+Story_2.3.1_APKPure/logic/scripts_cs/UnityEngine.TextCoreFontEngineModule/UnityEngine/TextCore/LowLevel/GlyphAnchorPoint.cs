using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel;

[Serializable]
[UsedByNativeCode]
internal struct GlyphAnchorPoint
{
	[NativeName("xPositionAdjustment")]
	[SerializeField]
	private float m_XCoordinate;

	[NativeName("yPositionAdjustment")]
	[SerializeField]
	private float m_YCoordinate;

	public float xCoordinate => 0f;

	public float yCoordinate => 0f;
}
