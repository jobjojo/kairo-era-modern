namespace Mono.Security.Protocol.Tls;

public class ValidationResult
{
	private bool trusted;

	private int error_code;

	public bool Trusted => false;

	public int ErrorCode => 0;
}
