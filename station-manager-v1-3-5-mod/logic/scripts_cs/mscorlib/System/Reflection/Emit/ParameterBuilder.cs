using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public class ParameterBuilder : _ParameterBuilder
{
	private string name;

	private ParameterAttributes attrs;

	private int position;

	public virtual int Attributes => 0;

	public virtual string Name => null;

	public virtual int Position => 0;
}
