namespace System;

[Serializable]
public enum LoaderOptimization
{
	NotSpecified = 0,
	SingleDomain = 1,
	MultiDomain = 2,
	MultiDomainHost = 3,
	[Obsolete]
	DomainMask = MultiDomainHost,
	[Obsolete]
	DisallowBindings = 4
}
