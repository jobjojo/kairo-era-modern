using System.Collections;

namespace System.Runtime.Remoting.Lifetime;

internal class Lease : MarshalByRefObject, ILease
{
	private delegate TimeSpan RenewalDelegate(ILease lease);

	private DateTime _leaseExpireTime;

	private LeaseState _currentState;

	private TimeSpan _initialLeaseTime;

	private TimeSpan _renewOnCallTime;

	private TimeSpan _sponsorshipTimeout;

	private ArrayList _sponsors;

	private Queue _renewingSponsors;

	private RenewalDelegate _renewalDelegate;
}
