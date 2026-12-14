namespace System;

[Serializable]
public class UnhandledExceptionEventArgs : EventArgs
{
	private object exception;

	private bool m_isTerminating;

	public object ExceptionObject => null;

	public bool IsTerminating => false;

	public UnhandledExceptionEventArgs(object exception, bool isTerminating)
	{
	}
}
