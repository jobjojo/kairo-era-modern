using System.Configuration.Assemblies;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public sealed class AssemblyName : ICloneable, ISerializable, _AssemblyName, IDeserializationCallback
{
	private string name;

	private string codebase;

	private int major;

	private int minor;

	private int build;

	private int revision;

	private CultureInfo cultureinfo;

	private AssemblyNameFlags flags;

	private AssemblyHashAlgorithm hashalg;

	private StrongNameKeyPair keypair;

	private byte[] publicKey;

	private byte[] keyToken;

	private AssemblyVersionCompatibility versioncompat;

	private Version version;

	private ProcessorArchitecture processor_architecture;

	public string Name => null;

	public AssemblyNameFlags Flags => AssemblyNameFlags.None;

	public string FullName => null;

	public Version Version
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private bool IsPublicKeyValid => false;

	public AssemblyName()
	{
	}

	internal AssemblyName(SerializationInfo si, StreamingContext sc)
	{
	}

	public override string ToString()
	{
		return null;
	}

	private byte[] InternalGetPublicKeyToken()
	{
		return null;
	}

	private byte[] ComputePublicKeyToken()
	{
		return null;
	}

	public void SetPublicKey(byte[] publicKey)
	{
	}

	public void SetPublicKeyToken(byte[] publicKeyToken)
	{
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public object Clone()
	{
		return null;
	}

	public void OnDeserialization(object sender)
	{
	}
}
