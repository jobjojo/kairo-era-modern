using System.Runtime.Serialization;

namespace System;

[Serializable]
public sealed class ActivationContext : IDisposable, ISerializable
{
	private bool _disposed;

	[MonoTODO]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	~ActivationContext()
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}
}
