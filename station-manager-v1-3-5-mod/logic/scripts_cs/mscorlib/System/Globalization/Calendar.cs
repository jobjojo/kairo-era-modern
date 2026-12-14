namespace System.Globalization;

[Serializable]
public abstract class Calendar : ICloneable
{
	[NonSerialized]
	private bool m_isReadOnly;

	[NonSerialized]
	internal int twoDigitYearMax;

	[NonSerialized]
	internal string[] M_AbbrEraNames;

	[NonSerialized]
	internal string[] M_EraNames;

	public abstract int[] Eras { get; }

	internal string[] EraNames => null;

	public virtual object Clone()
	{
		return null;
	}

	internal void CheckReadOnly()
	{
	}

	public abstract int GetDayOfMonth(DateTime time);

	public abstract DayOfWeek GetDayOfWeek(DateTime time);

	public abstract int GetEra(DateTime time);

	public abstract int GetMonth(DateTime time);

	public abstract int GetYear(DateTime time);
}
