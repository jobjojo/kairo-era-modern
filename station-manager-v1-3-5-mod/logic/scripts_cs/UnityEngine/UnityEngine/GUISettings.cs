using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
public sealed class GUISettings
{
	[SerializeField]
	private bool m_DoubleClickSelectsWord;

	[SerializeField]
	private bool m_TripleClickSelectsLine;

	[SerializeField]
	private Color m_CursorColor;

	[SerializeField]
	private float m_CursorFlashSpeed;

	[SerializeField]
	private Color m_SelectionColor;

	public Color cursorColor => default;

	public float cursorFlashSpeed => 0f;

	public Color selectionColor => default;

	[GeneratedByOldBindingsGenerator]
	private static float Internal_GetCursorFlashSpeed()
	{
		return 0f;
	}
}
