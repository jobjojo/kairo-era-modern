using System;
using UnityEngine.Scripting;

namespace UnityEngine;

public class Material : Object
{
	public Shader shader
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public Texture mainTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int passCount
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	[Obsolete]
	public Material(string contents)
	{
	}

	public Material(Shader shader)
	{
	}

	public Material(Material source)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void SetFloatImpl(int nameID, float value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void SetIntImpl(int nameID, int value)
	{
	}

	private void SetColorImpl(int nameID, Color value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetColorImpl(Material self, int nameID, ref Color value)
	{
	}

	private void SetVectorImpl(int nameID, Vector4 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetVectorImpl(Material self, int nameID, ref Vector4 value)
	{
	}

	private void SetMatrixImpl(int nameID, Matrix4x4 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetMatrixImpl(Material self, int nameID, ref Matrix4x4 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void SetTextureImpl(int nameID, Texture value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void SetBufferImpl(int nameID, ComputeBuffer value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private Texture GetTextureImpl(int nameID)
	{
		return null;
	}

	public bool HasProperty(string propertyName)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public bool HasProperty(int nameID)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public bool SetPass(int pass)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_CreateWithString([Writable] Material mono, string contents)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_CreateWithShader([Writable] Material mono, Shader shader)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_CreateWithMaterial([Writable] Material mono, Material source)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void EnableKeyword(string keyword)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void DisableKeyword(string keyword)
	{
	}

	public void SetFloat(string name, float value)
	{
	}

	public void SetFloat(int nameID, float value)
	{
	}

	public void SetInt(string name, int value)
	{
	}

	public void SetInt(int nameID, int value)
	{
	}

	public void SetColor(string name, Color value)
	{
	}

	public void SetColor(int nameID, Color value)
	{
	}

	public void SetVector(string name, Vector4 value)
	{
	}

	public void SetVector(int nameID, Vector4 value)
	{
	}

	public void SetMatrix(string name, Matrix4x4 value)
	{
	}

	public void SetMatrix(int nameID, Matrix4x4 value)
	{
	}

	public void SetTexture(string name, Texture value)
	{
	}

	public void SetTexture(int nameID, Texture value)
	{
	}

	public void SetBuffer(string name, ComputeBuffer value)
	{
	}

	public void SetBuffer(int nameID, ComputeBuffer value)
	{
	}

	public Texture GetTexture(string name)
	{
		return null;
	}

	public Texture GetTexture(int nameID)
	{
		return null;
	}
}
