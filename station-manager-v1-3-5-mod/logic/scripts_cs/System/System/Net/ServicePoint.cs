namespace System.Net;

public class ServicePoint
{
	private Uri uri;

	private int connectionLimit;

	private int maxIdleTime;

	private int currentConnections;

	private DateTime idleSince;

	private bool usesProxy;

	private bool sendContinue;

	private bool useConnect;

	private object locker;

	private object hostE;

	private bool useNagle;

	public Uri Address => null;

	public int CurrentConnections => 0;

	public DateTime IdleSince
	{
		get
		{
			return default;
		}
		internal set
		{
		}
	}

	public bool Expect100Continue
	{
		set
		{
		}
	}

	public bool UseNagleAlgorithm
	{
		set
		{
		}
	}

	internal bool SendContinue
	{
		set
		{
		}
	}

	internal bool UsesProxy
	{
		set
		{
		}
	}

	internal bool UseConnect
	{
		set
		{
		}
	}

	internal bool AvailableForRecycling => false;

	internal ServicePoint(Uri uri, int connectionLimit, int maxIdleTime)
	{
	}
}
