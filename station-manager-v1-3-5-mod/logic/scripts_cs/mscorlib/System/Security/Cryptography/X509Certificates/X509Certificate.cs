using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

[Serializable]
[MonoTODO]
public class X509Certificate : ISerializable, IDeserializationCallback
{
	[StructLayout((LayoutKind)0, Size = 20)]
	internal struct CertificateContext
	{
		public uint dwCertEncodingType;

		public IntPtr pbCertEncoded;

		public uint cbCertEncoded;

		public IntPtr pCertInfo;

		public IntPtr hCertStore;
	}

	private Mono.Security.X509.X509Certificate x509;

	private bool hideDates;

	private byte[] cachedCertificateHash;

	private string issuer_name;

	private string subject_name;

	public string Issuer => null;

	public string Subject => null;

	public IntPtr Handle => (IntPtr)0;

	internal X509Certificate(byte[] data, bool dates)
	{
	}

	public X509Certificate(byte[] data)
	{
	}

	public X509Certificate(IntPtr handle)
	{
	}

	public X509Certificate(X509Certificate cert)
	{
	}

	public X509Certificate()
	{
	}

	public X509Certificate(byte[] rawData, string password)
	{
	}

	[MonoTODO]
	public X509Certificate(byte[] rawData, SecureString password)
	{
	}

	public X509Certificate(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[MonoTODO]
	public X509Certificate(byte[] rawData, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	public X509Certificate(string fileName)
	{
	}

	public X509Certificate(string fileName, string password)
	{
	}

	[MonoTODO]
	public X509Certificate(string fileName, SecureString password)
	{
	}

	public X509Certificate(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[MonoTODO]
	public X509Certificate(string fileName, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	public X509Certificate(SerializationInfo info, StreamingContext context)
	{
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	private string tostr(byte[] data)
	{
		return null;
	}

	public static X509Certificate CreateFromCertFile(string filename)
	{
		return null;
	}

	[MonoTODO]
	public static X509Certificate CreateFromSignedFile(string filename)
	{
		return null;
	}

	private void InitFromHandle(IntPtr handle)
	{
	}

	public virtual bool Equals(X509Certificate other)
	{
		return false;
	}

	public virtual byte[] GetCertHash()
	{
		return null;
	}

	public virtual string GetCertHashString()
	{
		return null;
	}

	public virtual string GetEffectiveDateString()
	{
		return null;
	}

	public virtual string GetExpirationDateString()
	{
		return null;
	}

	public virtual string GetFormat()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	[Obsolete]
	public virtual string GetIssuerName()
	{
		return null;
	}

	public virtual string GetKeyAlgorithm()
	{
		return null;
	}

	public virtual byte[] GetKeyAlgorithmParameters()
	{
		return null;
	}

	public virtual string GetKeyAlgorithmParametersString()
	{
		return null;
	}

	[Obsolete]
	public virtual string GetName()
	{
		return null;
	}

	public virtual byte[] GetPublicKey()
	{
		return null;
	}

	public virtual string GetPublicKeyString()
	{
		return null;
	}

	public virtual byte[] GetRawCertData()
	{
		return null;
	}

	public virtual string GetRawCertDataString()
	{
		return null;
	}

	public virtual byte[] GetSerialNumber()
	{
		return null;
	}

	public virtual string GetSerialNumberString()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public virtual string ToString(bool fVerbose)
	{
		return null;
	}

	private static byte[] Load(string fileName)
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	[MonoTODO]
	public virtual byte[] Export(X509ContentType contentType)
	{
		return null;
	}

	[MonoTODO]
	public virtual byte[] Export(X509ContentType contentType, string password)
	{
		return null;
	}

	[MonoTODO]
	public virtual byte[] Export(X509ContentType contentType, SecureString password)
	{
		return null;
	}

	internal byte[] Export(X509ContentType contentType, byte[] password)
	{
		return null;
	}

	public virtual void Import(byte[] rawData)
	{
	}

	[MonoTODO]
	public virtual void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[MonoTODO]
	public virtual void Import(byte[] rawData, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	public virtual void Import(string fileName)
	{
	}

	[MonoTODO]
	public virtual void Import(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[MonoTODO]
	public virtual void Import(string fileName, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	public virtual void Reset()
	{
	}
}
