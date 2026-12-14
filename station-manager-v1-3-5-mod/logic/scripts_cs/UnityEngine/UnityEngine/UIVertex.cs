using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 76)]
[UsedByNativeCode]
public struct UIVertex
{
	public Vector3 position;

	public Vector3 normal;

	public Color32 color;

	public Vector2 uv0;

	public Vector2 uv1;

	public Vector2 uv2;

	public Vector2 uv3;

	public Vector4 tangent;

	private static readonly Color32 s_DefaultColor;

	private static readonly Vector4 s_DefaultTangent;

	public static UIVertex simpleVert;
}
