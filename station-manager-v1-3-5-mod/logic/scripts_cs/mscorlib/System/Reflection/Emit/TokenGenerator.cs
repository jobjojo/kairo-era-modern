namespace System.Reflection.Emit;

internal interface TokenGenerator
{
	int GetToken(MemberInfo member);
}
