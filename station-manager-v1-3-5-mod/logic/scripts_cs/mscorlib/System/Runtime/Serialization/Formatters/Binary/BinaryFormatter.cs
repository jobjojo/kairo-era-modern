using System.IO;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters.Binary;

public sealed class BinaryFormatter : IRemotingFormatter, IFormatter
{
	private FormatterAssemblyStyle assembly_format;

	private SerializationBinder binder;

	private StreamingContext context;

	private ISurrogateSelector surrogate_selector;

	private FormatterTypeStyle type_format;

	private TypeFilterLevel filter_level;

	public static ISurrogateSelector DefaultSurrogateSelector { get; }

	public FormatterAssemblyStyle AssemblyFormat
	{
		set
		{
		}
	}

	public SerializationBinder Binder => null;

	public StreamingContext Context => default;

	public ISurrogateSelector SurrogateSelector => null;

	public TypeFilterLevel FilterLevel => (TypeFilterLevel)0;

	public BinaryFormatter()
	{
	}

	public BinaryFormatter(ISurrogateSelector selector, StreamingContext context)
	{
	}

	public object Deserialize(Stream serializationStream)
	{
		return null;
	}

	private object NoCheckDeserialize(Stream serializationStream, HeaderHandler handler)
	{
		return null;
	}

	private void ReadBinaryHeader(BinaryReader reader, out bool hasHeaders)
	{
		hasHeaders = default;
	}
}
