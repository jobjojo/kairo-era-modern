namespace System.Runtime.Remoting.Lifetime;

public sealed class LifetimeServices
{
	private static TimeSpan _leaseManagerPollTime;

	private static TimeSpan _leaseTime;

	private static TimeSpan _renewOnCallTime;

	private static TimeSpan _sponsorshipTimeout;

	private static LeaseManager _leaseManager;

	public static TimeSpan LeaseManagerPollTime
	{
		set
		{
		}
	}

	public static TimeSpan LeaseTime
	{
		set
		{
		}
	}

	public static TimeSpan RenewOnCallTime
	{
		set
		{
		}
	}

	public static TimeSpan SponsorshipTimeout
	{
		set
		{
		}
	}

	static LifetimeServices()
	{
	}
}
