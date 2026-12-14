using System;

namespace Firebase.Messaging;

public static class FirebaseMessaging
{
	public static bool TokenRegistrationOnInitEnabled
	{
		set
		{
		}
	}

	public static event EventHandler<TokenReceivedEventArgs> TokenReceived
	{
		add
		{
		}
		remove
		{
		}
	}
}
