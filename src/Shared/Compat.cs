namespace Eto;

/// <summary>
/// Things that .NET Framework 2.0 does differently, or not at all
/// </summary>
static class Compat
{
	public static bool Is64BitProcess => IntPtr.Size == 8;

	public static bool IsNullOrWhiteSpace(string value) => value == null || value.Trim().Length == 0;

	public static bool TryParseEnum<T>(string value, bool ignoreCase, out T result) where T : struct
	{
#if NET20
		try
		{
			result = (T)Enum.Parse(typeof(T), value, ignoreCase);
			return true;
		}
		catch (ArgumentException)
		{
			result = default(T);
			return false;
		}
#else
		return Enum.TryParse(value, ignoreCase, out result);
#endif
	}
}
