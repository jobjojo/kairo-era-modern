namespace System.ComponentModel;

public interface ISite : IServiceProvider
{
	IContainer Container { get; }

	string Name { get; }
}
