#if NET20
namespace Eto.Net20
{
	/// <summary>
	/// Finds out what a simple lambda calls, as there are no expression trees to look at
	/// </summary>
	static class LambdaReader
	{
		/// <summary>
		/// Gets the names of the properties for a lambda such as c =&gt; c.Child.Name, separated by dots
		/// </summary>
		/// <returns>The names, or null if the lambda does anything else</returns>
		public static string GetPropertyPath(Delegate lambda)
		{
			List<MethodBase> calls = GetCalls(lambda);
			if (calls == null || calls.Count == 0)
				return null;

			List<string> names = new List<string>();
			foreach (MethodBase call in calls)
			{
				if (call.IsStatic || !call.IsSpecialName || !call.Name.StartsWith("get_", StringComparison.Ordinal) || call.GetParameters().Length != 0)
					return null;
				names.Add(call.Name.Substring(4));
			}
			return string.Join(".", names.ToArray());
		}

		/// <summary>
		/// Gets the method for a lambda such as c =&gt; c.OnClick(null)
		/// </summary>
		public static MethodInfo GetMethod(Delegate lambda)
		{
			List<MethodBase> calls = GetCalls(lambda);
			if (calls == null || calls.Count != 1)
				throw new ArgumentException("The lambda should only call a single method", nameof(lambda));
			return (MethodInfo)calls[0];
		}

		static List<MethodBase> GetCalls(Delegate lambda)
		{
			MethodInfo method = lambda.Method;
			MethodBody body = method.GetMethodBody();
			if (body == null)
				return null;

			// Not ?. as that calls it directly, and newer versions of .NET override it
			byte[] il = body.GetILAsByteArray();
			if (il == null)
				return null;

			Type[] typeArguments = method.DeclaringType.IsGenericType ? method.DeclaringType.GetGenericArguments() : null;
			Type[] methodArguments = method.IsGenericMethod ? method.GetGenericArguments() : null;
			List<MethodBase> calls = new List<MethodBase>();

			for (int i = 0; i < il.Length;)
			{
				byte code = il[i++];
				switch (code)
				{
					case 0x00: // nop
					case 0x03: // ldarg.1
					case 0x06: // ldloc.0
					case 0x0A: // stloc.0
					case 0x14: // ldnull
					case 0x2A: // ret
						break;
					case 0x02: // ldarg.0, which is the closure unless the method is static
						if (!method.IsStatic)
							return null;
						break;
					case 0x0F: // ldarga.s
					case 0x2B: // br.s
						i++;
						break;
					case 0x74: // castclass
					case 0x8C: // box
						i += 4;
						break;
					case 0x28: // call
					case 0x6F: // callvirt
						calls.Add(method.Module.ResolveMethod(BitConverter.ToInt32(il, i), typeArguments, methodArguments));
						i += 4;
						break;
					case 0xFE: // constrained
						if (il[i] != 0x16)
							return null;
						i += 5;
						break;
					default:
						return null;
				}
			}
			return calls;
		}
	}
}
#endif
