namespace System.Diagnostics;

[Serializable]
[MonoTODO]
public class StackTrace
{
	public const int METHODS_TO_SKIP = 0;

	private StackFrame[] frames;

	private bool debug_info;

	public virtual int FrameCount => 0;

	public StackTrace()
	{
	}

	public StackTrace(int skipFrames, bool fNeedFileInfo)
	{
	}

	public StackTrace(Exception e, bool fNeedFileInfo)
	{
	}

	public StackTrace(Exception e, int skipFrames, bool fNeedFileInfo)
	{
	}

	internal StackTrace(Exception e, int skipFrames, bool fNeedFileInfo, bool returnNativeFrames)
	{
	}

	private void init_frames(int skipFrames, bool fNeedFileInfo)
	{
	}

	private static StackFrame[] get_trace(Exception e, int skipFrames, bool fNeedFileInfo)
	{
		return null;
	}

	public virtual StackFrame GetFrame(int index)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
