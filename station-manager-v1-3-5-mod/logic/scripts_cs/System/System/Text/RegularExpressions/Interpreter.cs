using System.Runtime.InteropServices;

namespace System.Text.RegularExpressions;

internal class Interpreter : BaseMachine
{
	[StructLayout((LayoutKind)0, Size = 8)]
	private struct IntStack
	{
		private int[] values;

		private int count;

		public int Count
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Pop()
		{
			return 0;
		}

		public void Push(int value)
		{
		}
	}

	private class RepeatContext
	{
		private int start;

		private int min;

		private int max;

		private bool lazy;

		private int expr_pc;

		private RepeatContext previous;

		private int count;

		public int Count
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int Start
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsMinimum => false;

		public bool IsMaximum => false;

		public bool IsLazy => false;

		public int Expression => 0;

		public RepeatContext Previous => null;

		public RepeatContext(RepeatContext previous, int min, int max, bool lazy, int expr_pc)
		{
		}
	}

	private enum Mode
	{
		Search = 0,
		Match = 1,
		Count = 2
	}

	private ushort[] program;

	private int program_start;

	private string text;

	private int text_end;

	private int group_count;

	private int match_min;

	private QuickSearch qs;

	private int scan_ptr;

	private RepeatContext repeat;

	private RepeatContext fast;

	private IntStack stack;

	private RepeatContext deep;

	private Mark[] marks;

	private int mark_start;

	private int mark_end;

	private int[] groups;

	public Interpreter(ushort[] program)
	{
	}

	private int ReadProgramCount(int ptr)
	{
		return 0;
	}

	public override Match Scan(Regex regex, string text, int start, int end)
	{
		return null;
	}

	private void Reset()
	{
	}

	private bool Eval(Mode mode, ref int ref_ptr, int pc)
	{
		return false;
	}

	private bool EvalChar(Mode mode, ref int ptr, ref int pc, bool multi)
	{
		return false;
	}

	private bool TryMatch(ref int ref_ptr, int pc)
	{
		return false;
	}

	private bool IsPosition(Position pos, int ptr)
	{
		return false;
	}

	private bool IsWordChar(char c)
	{
		return false;
	}

	private string GetString(int pc)
	{
		return null;
	}

	private void Open(int gid, int ptr)
	{
	}

	private void Close(int gid, int ptr)
	{
	}

	private bool Balance(int gid, int balance_gid, bool capture, int ptr)
	{
		return false;
	}

	private int Checkpoint()
	{
		return 0;
	}

	private void Backtrack(int cp)
	{
	}

	private void ResetGroups()
	{
	}

	private int GetLastDefined(int gid)
	{
		return 0;
	}

	private int CreateMark(int previous)
	{
		return 0;
	}

	private void GetGroupInfo(int gid, out int first_mark_index, out int n_caps)
	{
		first_mark_index = default;
		n_caps = default;
	}

	private void PopulateGroup(Group g, int first_mark_index, int n_caps)
	{
	}

	private Match GenerateMatch(Regex regex)
	{
		return null;
	}
}
