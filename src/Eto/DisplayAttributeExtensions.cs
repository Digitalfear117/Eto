#if !NET20
using System.ComponentModel.DataAnnotations;
#endif

namespace Eto;

class BaseAttributeWrapper<T>
	where T : Attribute
{
	public static T Get(Type type) => type.GetTypeInfo().GetCustomAttribute<T>();

	public static T Get(PropertyDescriptor descriptor) => descriptor.Attributes.OfType<T>().FirstOrDefault();

}

class EditorAttributeWrapper : BaseAttributeWrapper<EditorAttribute> { }

#if NET20
// The framework has no attribute for this, so nothing ever has one
class DisplayAttribute : Attribute
{
	public string GetName() => null;
	public string GetDescription() => null;
	public string GetGroupName() => null;
	public string GetShortName() => null;
	public int? GetOrder() => null;
}
#endif

class DisplayAttributeWrapper : BaseAttributeWrapper<DisplayAttribute> { }