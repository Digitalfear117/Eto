#if NET20
// The compiler looks for these by name
namespace System.Runtime.CompilerServices
{
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method)]
	sealed class ExtensionAttribute : Attribute
	{
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	sealed class CallerMemberNameAttribute : Attribute
	{
	}

	[AttributeUsage(AttributeTargets.Parameter)]
	sealed class CallerFilePathAttribute : Attribute
	{
	}

	static class IsExternalInit
	{
	}
}
#endif
