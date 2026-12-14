using System;
using System.Runtime.InteropServices;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
public class GUIContent
{
	[SerializeField]
	private string m_Text;

	[SerializeField]
	private Texture m_Image;

	[SerializeField]
	private string m_Tooltip;

	private static readonly GUIContent s_Text;

	private static readonly GUIContent s_Image;

	private static readonly GUIContent s_TextImage;

	public static GUIContent none;

	public string text
	{
		set
		{
		}
	}

	public Texture image
	{
		set
		{
		}
	}

	public string tooltip
	{
		set
		{
		}
	}

	public GUIContent()
	{
	}

	public GUIContent(string text)
	{
	}

	public GUIContent(string text, Texture image, string tooltip)
	{
	}

	internal static GUIContent Temp(string t)
	{
		return null;
	}

	internal static GUIContent Temp(Texture i)
	{
		return null;
	}

	internal static void ClearStaticCache()
	{
	}
}
