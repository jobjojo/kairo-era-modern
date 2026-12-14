namespace TapjoyUnity;

public sealed class TJPrivacyPolicy
{
	private TJPrivacyPolicy()
	{
	}

	public static TJPrivacyPolicy GetPrivacyPolicy()
	{
		return null;
	}

	public void SetSubjectToGDPR(bool gdprApplicable)
	{
	}

	public void SetUserConsent(string consent)
	{
	}

	public void SetBelowConsentAge(bool isBelowConsentAge)
	{
	}

	public void SetUSPrivacy(string privacyPolicy)
	{
	}
}
