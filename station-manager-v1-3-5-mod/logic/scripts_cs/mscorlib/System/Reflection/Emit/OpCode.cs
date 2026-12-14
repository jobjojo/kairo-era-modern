using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

[StructLayout((LayoutKind)0, Size = 8)]
public struct OpCode
{
	internal byte op1 = 0;

	internal byte op2 = 0;

	private byte push = 0;

	private byte pop = 0;

	private byte size = 0;

	private byte type = 0;

	private byte args = 0;

	private byte flow = 0;

	public string Name => null;

	public int Size => 0;

	public StackBehaviour StackBehaviourPop => StackBehaviour.Pop0;

	public StackBehaviour StackBehaviourPush => StackBehaviour.Pop0;

	internal OpCode(int p, int q)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
