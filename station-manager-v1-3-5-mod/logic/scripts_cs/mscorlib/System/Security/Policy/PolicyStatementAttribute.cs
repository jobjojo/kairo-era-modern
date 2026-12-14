namespace System.Security.Policy;

[Serializable]
[Flags]
public enum PolicyStatementAttribute
{
	Nothing = 0,
	Exclusive = 1,
	LevelFinal = 2,
	All = Exclusive | LevelFinal
}
