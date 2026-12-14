using System.Runtime.Hosting;
using System.Security;
using System.Security.Policy;

namespace System;

[Serializable]
public sealed class AppDomainSetup
{
	private string application_base;

	private string application_name;

	private string cache_path;

	private string configuration_file;

	private string dynamic_base;

	private string license_file;

	private string private_bin_path;

	private string private_bin_path_probe;

	private string shadow_copy_directories;

	private string shadow_copy_files;

	private bool publisher_policy;

	private bool path_changed;

	private LoaderOptimization loader_optimization;

	private bool disallow_binding_redirects;

	private bool disallow_code_downloads;

	private ActivationArguments _activationArguments;

	private AppDomainInitializer domain_initializer;

	[NonSerialized]
	private ApplicationTrust application_trust;

	private string[] domain_initializer_args;

	private SecurityElement application_trust_xml;

	private bool disallow_appbase_probe;

	private byte[] configuration_bytes;
}
