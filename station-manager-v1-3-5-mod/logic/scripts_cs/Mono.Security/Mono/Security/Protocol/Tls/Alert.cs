namespace Mono.Security.Protocol.Tls;

internal class Alert
{
	private AlertLevel level;

	private AlertDescription description;

	public AlertLevel Level => (AlertLevel)0;

	public AlertDescription Description => AlertDescription.CloseNotify;

	public bool IsWarning => false;

	public bool IsCloseNotify => false;

	public Alert(AlertDescription description)
	{
	}

	public Alert(AlertLevel level, AlertDescription description)
	{
	}

	private void inferAlertLevel()
	{
	}

	public static string GetAlertMessage(AlertDescription description)
	{
		return null;
	}
}
