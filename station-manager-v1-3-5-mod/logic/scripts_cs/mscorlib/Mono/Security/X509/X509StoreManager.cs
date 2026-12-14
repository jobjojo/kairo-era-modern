namespace Mono.Security.X509;

internal sealed class X509StoreManager
{
	private static X509Stores _userStore;

	private static X509Stores _machineStore;

	public static X509Stores CurrentUser => null;

	public static X509Stores LocalMachine => null;

	public static X509CertificateCollection TrustedRootCertificates => null;
}
