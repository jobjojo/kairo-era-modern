namespace System.Reflection;

public class ManifestResourceInfo
{
	private Assembly _assembly;

	private string _filename;

	private ResourceLocation _location;

	public virtual string FileName => null;

	public virtual Assembly ReferencedAssembly => null;

	public virtual ResourceLocation ResourceLocation => (ResourceLocation)0;

	internal ManifestResourceInfo()
	{
	}
}
