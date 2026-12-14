using System;

namespace UnityEngine;

public class AndroidJavaObject : IDisposable
{
	private static bool enableDebugPrints;

	private bool m_disposed;

	protected IntPtr m_jobject;

	protected IntPtr m_jclass;

	private static AndroidJavaClass s_JavaLangClass;

	protected static AndroidJavaClass JavaLangClass => null;

	public AndroidJavaObject(string className, params object[] args)
	{
	}

	internal AndroidJavaObject(IntPtr jobject)
	{
	}

	internal AndroidJavaObject()
	{
	}

	public void Dispose()
	{
	}

	public void Call(string methodName, params object[] args)
	{
	}

	public void CallStatic(string methodName, params object[] args)
	{
	}

	public FieldType Get<FieldType>(string fieldName)
	{
		return default;
	}

	public void Set<FieldType>(string fieldName, FieldType val)
	{
	}

	public FieldType GetStatic<FieldType>(string fieldName)
	{
		return default;
	}

	public void SetStatic<FieldType>(string fieldName, FieldType val)
	{
	}

	public IntPtr GetRawObject()
	{
		return (IntPtr)0;
	}

	public IntPtr GetRawClass()
	{
		return (IntPtr)0;
	}

	public ReturnType Call<ReturnType>(string methodName, params object[] args)
	{
		return default;
	}

	public ReturnType CallStatic<ReturnType>(string methodName, params object[] args)
	{
		return default;
	}

	protected void DebugPrint(string msg)
	{
	}

	protected void DebugPrint(string call, string methodName, string signature, object[] args)
	{
	}

	private void _AndroidJavaObject(string className, params object[] args)
	{
	}

	~AndroidJavaObject()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	protected void _Dispose()
	{
	}

	protected void _Call(string methodName, params object[] args)
	{
	}

	protected ReturnType _Call<ReturnType>(string methodName, params object[] args)
	{
		return default;
	}

	protected FieldType _Get<FieldType>(string fieldName)
	{
		return default;
	}

	protected void _Set<FieldType>(string fieldName, FieldType val)
	{
	}

	protected void _CallStatic(string methodName, params object[] args)
	{
	}

	protected ReturnType _CallStatic<ReturnType>(string methodName, params object[] args)
	{
		return default;
	}

	protected FieldType _GetStatic<FieldType>(string fieldName)
	{
		return default;
	}

	protected void _SetStatic<FieldType>(string fieldName, FieldType val)
	{
	}

	internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(IntPtr jobject)
	{
		return null;
	}

	internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(IntPtr jclass)
	{
		return null;
	}

	protected IntPtr _GetRawObject()
	{
		return (IntPtr)0;
	}

	protected IntPtr _GetRawClass()
	{
		return (IntPtr)0;
	}

	protected static AndroidJavaObject FindClass(string name)
	{
		return null;
	}
}
