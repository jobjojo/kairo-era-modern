using JetBrains.Annotations;

namespace Unity.Services.Core.Internal;

public sealed class CoreRegistry
{
	private readonly string InstanceId;

	public static CoreRegistry Instance { get; internal set; }

	internal ServicesType Type { get; private set; }

	internal InitializationOptions Options { get; }

	[NotNull]
	internal IPackageRegistry PackageRegistry { get; private set; }

	[NotNull]
	internal IComponentRegistry ComponentRegistry { get; private set; }

	[NotNull]
	private IServiceRegistry ServiceRegistry { set; }

	internal CoreRegistry(IPackageRegistry packageRegistry, ServicesType type = ServicesType.Default, string instanceId = null)
	{
	}

	public CoreRegistration RegisterPackage<TPackage>([NotNull] TPackage package) where TPackage : IInitializablePackage
	{
		return default;
	}

	public void RegisterServiceComponent<TComponent>([NotNull] TComponent component) where TComponent : IServiceComponent
	{
	}

	public TComponent GetServiceComponent<TComponent>() where TComponent : IServiceComponent
	{
		return default;
	}

	internal void LockComponentRegistration()
	{
	}
}
