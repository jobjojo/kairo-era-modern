using System.ComponentModel;

namespace System.Diagnostics;

public class MonitoringDescriptionAttribute : DescriptionAttribute
{
	public override string Description => null;

	public MonitoringDescriptionAttribute(string description)
	{
	}
}
