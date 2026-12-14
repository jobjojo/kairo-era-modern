using System;
using System.Collections.Generic;

namespace Firebase.Messaging;

public sealed class FirebaseMessage
{
	public string CollapseKey { get; private set; }

	public IDictionary<string, string> Data { get; private set; }

	public string Error { get; private set; }

	public string ErrorDescription { get; private set; }

	public string From { get; private set; }

	public Uri Link { get; private set; }

	public string MessageId { get; private set; }

	public string MessageType { get; private set; }

	public FirebaseNotification Notification { get; private set; }

	public bool NotificationOpened { get; private set; }

	public string Priority { get; private set; }

	public byte[] RawData { get; private set; }

	public TimeSpan TimeToLive { get; private set; }

	public string To { get; private set; }

	internal static FirebaseMessage FromInternal(FirebaseMessageInternal other)
	{
		return null;
	}
}
