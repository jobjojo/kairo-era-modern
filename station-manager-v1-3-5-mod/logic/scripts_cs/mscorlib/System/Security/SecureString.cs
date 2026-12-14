using System.Runtime.ConstrainedExecution;

namespace System.Security;

[MonoTODO]
public sealed class SecureString : CriticalFinalizerObject, IDisposable
{
	private int length;

	private bool disposed;

	private byte[] data;

	public int Length => 0;

	static SecureString()
	{
	}

	public void Dispose()
	{
	}

	private void Encrypt()
	{
	}

	private void Decrypt()
	{
	}

	internal byte[] GetBuffer()
	{
		return null;
	}
}
