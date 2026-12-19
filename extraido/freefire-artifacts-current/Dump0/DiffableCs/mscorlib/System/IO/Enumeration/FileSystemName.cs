// Dll : mscorlib.dll
// Namespace: System.IO.Enumeration
public static class FileSystemName // TypeDefIndex: 41209
{

	// Fields
	private static readonly char[] s_wildcardChars; // 0x0
	private static readonly char[] s_simpleWildcardChars; // 0x8

	// Methods

	// RVA: 0x8AE7C78 Offset: 0x8AE7C78 VA: 0x8AE7C78
	public static string TranslateWin32Expression(string expression) { }

	// RVA: 0x8AE856C Offset: 0x8AE856C VA: 0x8AE856C
	public static bool MatchesWin32Expression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = true) { }

	// RVA: 0x8AE84D8 Offset: 0x8AE84D8 VA: 0x8AE84D8
	public static bool MatchesSimpleExpression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = true) { }

	// RVA: 0x8AE9848 Offset: 0x8AE9848 VA: 0x8AE9848
	private static bool MatchPattern(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase, bool useExtendedWildcards) { }

	// RVA: 0x8AEA028 Offset: 0x8AEA028 VA: 0x8AEA028
	private static void .cctor() { }
}
