using System.Collections;

namespace System.Text.RegularExpressions;

internal abstract class LinkStack : LinkRef
{
	private Stack stack;

	public LinkStack()
	{
	}

	public void Push()
	{
	}

	public bool Pop()
	{
		return false;
	}

	protected abstract object GetCurrent();

	protected abstract void SetCurrent(object l);
}
