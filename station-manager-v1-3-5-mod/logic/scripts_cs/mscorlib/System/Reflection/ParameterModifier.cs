using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0, Size = 4)]
public struct ParameterModifier
{
	private bool[] _byref;
}
