using System.Security.Cryptography;
using Mono.Security.Protocol.Tls.Handshake;

namespace Mono.Security.Protocol.Tls;

internal abstract class Context
{
	private SecurityProtocolType securityProtocol;

	private byte[] sessionId;

	private SecurityCompressionType compressionMethod;

	private TlsServerSettings serverSettings;

	private TlsClientSettings clientSettings;

	private SecurityParameters current;

	private SecurityParameters negotiating;

	private SecurityParameters read;

	private SecurityParameters write;

	private CipherSuiteCollection supportedCiphers;

	private HandshakeType lastHandshakeMsg;

	private HandshakeState handshakeState;

	private bool abbreviatedHandshake;

	private bool receivedConnectionEnd;

	private bool sentConnectionEnd;

	private bool protocolNegotiated;

	private ulong writeSequenceNumber;

	private ulong readSequenceNumber;

	private byte[] clientRandom;

	private byte[] serverRandom;

	private byte[] randomCS;

	private byte[] randomSC;

	private byte[] masterSecret;

	private byte[] clientWriteKey;

	private byte[] serverWriteKey;

	private byte[] clientWriteIV;

	private byte[] serverWriteIV;

	private TlsStream handshakeMessages;

	private RandomNumberGenerator random;

	private RecordProtocol recordProtocol;

	public bool AbbreviatedHandshake
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ProtocolNegotiated
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SecurityProtocolType SecurityProtocol
	{
		get
		{
			return (SecurityProtocolType)0;
		}
		set
		{
		}
	}

	public SecurityProtocolType SecurityProtocolFlags => (SecurityProtocolType)0;

	public short Protocol => 0;

	public byte[] SessionId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SecurityCompressionType CompressionMethod
	{
		get
		{
			return SecurityCompressionType.None;
		}
		set
		{
		}
	}

	public TlsServerSettings ServerSettings => null;

	public TlsClientSettings ClientSettings => null;

	public HandshakeType LastHandshakeMsg
	{
		get
		{
			return HandshakeType.HelloRequest;
		}
		set
		{
		}
	}

	public HandshakeState HandshakeState
	{
		get
		{
			return HandshakeState.None;
		}
		set
		{
		}
	}

	public bool ReceivedConnectionEnd
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool SentConnectionEnd
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public CipherSuiteCollection SupportedCiphers
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public TlsStream HandshakeMessages => null;

	public ulong WriteSequenceNumber
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	public ulong ReadSequenceNumber
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	public byte[] ClientRandom
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] ServerRandom
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] RandomCS
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] RandomSC
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] MasterSecret
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] ClientWriteKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] ServerWriteKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] ClientWriteIV
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] ServerWriteIV
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RecordProtocol RecordProtocol
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SecurityParameters Current => null;

	public SecurityParameters Negotiating => null;

	public SecurityParameters Read => null;

	public SecurityParameters Write => null;

	public Context(SecurityProtocolType securityProtocolType)
	{
	}

	public int GetUnixTime()
	{
		return 0;
	}

	public byte[] GetSecureRandomBytes(int count)
	{
		return null;
	}

	public virtual void Clear()
	{
	}

	public virtual void ClearKeyInfo()
	{
	}

	public SecurityProtocolType DecodeProtocolCode(short code)
	{
		return (SecurityProtocolType)0;
	}

	public void ChangeProtocol(short protocol)
	{
	}

	public void StartSwitchingSecurityParameters(bool client)
	{
	}

	public void EndSwitchingSecurityParameters(bool client)
	{
	}
}
