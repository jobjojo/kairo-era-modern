using System.Collections;

namespace System.Text.RegularExpressions;

internal class InterpreterFactory : IMachineFactory
{
	private IDictionary mapping;

	private ushort[] pattern;

	private string[] namesMapping;

	private int gap;

	public int GroupCount => 0;

	public int Gap
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public IDictionary Mapping
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string[] NamesMapping
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public InterpreterFactory(ushort[] pattern)
	{
	}

	public IMachine NewInstance()
	{
		return null;
	}
}
