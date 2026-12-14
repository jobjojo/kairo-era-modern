using System.Collections.Generic;

namespace Firebase.Messaging;

public sealed class FirebaseNotification
{
	private AndroidNotificationParams Android { set; }

	private string Badge { set; }

	private string Body { set; }

	private IEnumerable<string> BodyLocalizationArgs { set; }

	private string BodyLocalizationKey { set; }

	private string ClickAction { set; }

	private string Color { set; }

	private string Icon { set; }

	private string Sound { set; }

	private string Tag { set; }

	private string Title { set; }

	private IEnumerable<string> TitleLocalizationArgs { set; }

	private string TitleLocalizationKey { set; }

	internal static FirebaseNotification FromInternal(FirebaseNotificationInternal other)
	{
		return null;
	}
}
