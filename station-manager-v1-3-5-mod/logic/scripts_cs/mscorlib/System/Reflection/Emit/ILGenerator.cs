using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public class ILGenerator : _ILGenerator
{
	[StructLayout((LayoutKind)0, Size = 12)]
	private struct LabelFixup
	{
		public int offset;

		public int pos;

		public int label_idx;
	}

	[StructLayout((LayoutKind)0, Size = 8)]
	private struct LabelData
	{
		public int addr;

		public int maxStack;
	}

	private static readonly Type void_type;

	private byte[] code;

	private int code_len;

	private int max_stack;

	private int cur_stack;

	private int num_token_fixups;

	private ILTokenInfo[] token_fixups;

	private LabelData[] labels;

	private LabelFixup[] fixups;

	private int num_fixups;

	internal Module module;

	private TokenGenerator token_gen;

	internal ILGenerator(Module m, TokenGenerator token_gen, int size)
	{
	}

	private void add_token_fixup(MemberInfo mi)
	{
	}

	private void make_room(int nbytes)
	{
	}

	private void emit_int(int val)
	{
	}

	private void ll_emit(OpCode opcode)
	{
	}

	public virtual void Emit(OpCode opcode)
	{
	}

	public virtual void Emit(OpCode opcode, ConstructorInfo con)
	{
	}

	internal void label_fixup()
	{
	}

	[Obsolete]
	internal static int Mono_GetCurrentOffset(ILGenerator ig)
	{
		return 0;
	}
}
