using System;

namespace Mono.Security.Protocol.Tls;

internal class ClientSessionInfo : IDisposable
{
	private static readonly int ValidityInterval;

	private bool disposed;

	private DateTime validuntil;

	private string host;

	private byte[] sid;

	private byte[] masterSecret;

	public string HostName => null;

	public byte[] Id => null;

	public bool Valid => false;

	public ClientSessionInfo(string hostname, byte[] id)
	{
	}

	static ClientSessionInfo()
	{
	}

	~ClientSessionInfo()
	{
	}

	public void GetContext(Context context)
	{
	}

	public void SetContext(Context context)
	{
	}

	public void KeepAlive()
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}

	private void CheckDisposed()
	{
	}
}
