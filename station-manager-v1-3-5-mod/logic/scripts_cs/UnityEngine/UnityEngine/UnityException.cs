using System;
using System.Runtime.Serialization;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[RequiredByNativeCode]
public class UnityException : Exception
{
	private const int Result = -2147467261;

	private string unityStackTrace;

	public UnityException()
	{
	}

	public UnityException(string message)
	{
	}

	public UnityException(string message, Exception innerException)
	{
	}

	protected UnityException(SerializationInfo info, StreamingContext context)
	{
	}
}
