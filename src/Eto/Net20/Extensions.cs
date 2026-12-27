#if NET20
namespace Eto.Net20
{
	/// <summary>
	/// Members that later versions of the framework added to existing types
	/// </summary>
	public static class Extensions
	{
		public static IEnumerable<object> AsObjects<T>(this IEnumerable<T> source) => source == null ? null : source as IEnumerable<object> ?? new ObjectCollection<T>(source);

		public static bool HasFlag(this Enum value, Enum flag)
		{
			ulong bits = ToBits(flag);
			return (ToBits(value) & bits) == bits;
		}

		static ulong ToBits(Enum value)
		{
			switch (value.GetTypeCode())
			{
				case TypeCode.Byte:
				case TypeCode.UInt16:
				case TypeCode.UInt32:
				case TypeCode.UInt64:
					return Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				default:
					return unchecked((ulong)Convert.ToInt64(value, CultureInfo.InvariantCulture));
			}
		}

		public static void CopyTo(this Stream source, Stream destination)
		{
			byte[] buffer = new byte[4096];
			int read;
			while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
				destination.Write(buffer, 0, read);
		}

		public static T GetCustomAttribute<T>(this MemberInfo member, bool inherit = true) where T : Attribute
			=> (T)Attribute.GetCustomAttribute(member, typeof(T), inherit);

		public static T GetCustomAttribute<T>(this Assembly assembly) where T : Attribute
			=> (T)Attribute.GetCustomAttribute(assembly, typeof(T));

		public static IEnumerable<T> GetCustomAttributes<T>(this Assembly assembly) where T : Attribute
			=> (T[])Attribute.GetCustomAttributes(assembly, typeof(T));

		const BindingFlags AllMembers = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		public static Type GetTypeInfo(this Type type) => type;

		public static PropertyInfo GetDeclaredProperty(this Type type, string name) => type.GetProperty(name, AllMembers | BindingFlags.DeclaredOnly);

		public static IEnumerable<PropertyInfo> GetRuntimeProperties(this Type type) => type.GetProperties(AllMembers);

		public static IEnumerable<MethodInfo> GetRuntimeMethods(this Type type) => type.GetMethods(AllMembers);

		public static PropertyInfo GetRuntimeProperty(this Type type, string name) => type.GetProperty(name);

		public static MethodInfo GetRuntimeMethod(this Type type, string name, Type[] parameters) => type.GetMethod(name, parameters);

		public static EventInfo GetRuntimeEvent(this Type type, string name) => type.GetEvent(name);

		public static FieldInfo GetRuntimeField(this Type type, string name) => type.GetField(name);

		public static MethodInfo GetRuntimeBaseDefinition(this MethodInfo method) => method.GetBaseDefinition();

		public static object GetValue(this PropertyInfo property, object obj) => property.GetValue(obj, null);

		public static void SetValue(this PropertyInfo property, object obj, object value) => property.SetValue(obj, value, null);
	}

	/// <summary>
	/// Lets a collection of any type be used where objects are expected. Later versions do this by themselves.
	/// </summary>
	sealed class ObjectCollection<T> : IEnumerable<object>, INotifyCollectionChanged
	{
		public readonly IEnumerable<T> Source;

		public ObjectCollection(IEnumerable<T> source)
		{
			Source = source;
		}

		event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
		{
			add
			{
				if (Source is INotifyCollectionChanged notify)
					notify.CollectionChanged += value;
			}
			remove
			{
				if (Source is INotifyCollectionChanged notify)
					notify.CollectionChanged -= value;
			}
		}

		public IEnumerator<object> GetEnumerator()
		{
			foreach (T item in Source)
				yield return item;
		}

		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	}
}
#endif
