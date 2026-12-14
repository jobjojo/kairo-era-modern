namespace System.IO;

internal class MonoSyncFileStream : FileStream
{
	private delegate void WriteDelegate(byte[] buffer, int offset, int count);

	private delegate int ReadDelegate(byte[] buffer, int offset, int count);

	public MonoSyncFileStream(IntPtr handle, FileAccess access, bool ownsHandle, int bufferSize)
		: base((IntPtr)0, (FileAccess)0, ownsHandle: false, 0, isAsync: false)
	{
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}
}
