namespace System.Security.Cryptography.X509Certificates;

public sealed class X509ChainPolicy
{
	private OidCollection apps;

	private OidCollection cert;

	private X509Certificate2Collection store;

	private X509RevocationFlag rflag;

	private X509RevocationMode mode;

	private TimeSpan timeout;

	private X509VerificationFlags vflags;

	private DateTime vtime;

	public X509Certificate2Collection ExtraStore => null;

	public X509RevocationFlag RevocationFlag => X509RevocationFlag.EndCertificateOnly;

	public X509RevocationMode RevocationMode => X509RevocationMode.NoCheck;

	public X509VerificationFlags VerificationFlags => X509VerificationFlags.NoFlag;

	public DateTime VerificationTime => default;

	public void Reset()
	{
	}
}
