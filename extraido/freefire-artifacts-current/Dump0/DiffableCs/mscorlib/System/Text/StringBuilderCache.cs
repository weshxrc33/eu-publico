// Dll : mscorlib.dll
// Namespace: System.Text
internal static class StringBuilderCache // TypeDefIndex: 40426
{

	// Fields
	[ThreadStatic]
	private static StringBuilder t_cachedInstance; // 0x0

	// Methods

	// RVA: 0x89B5400 Offset: 0x89B5400 VA: 0x89B5400
	public static StringBuilder Acquire(int capacity = 16) { }

	// RVA: 0x89B54F0 Offset: 0x89B54F0 VA: 0x89B54F0
	public static void Release(StringBuilder sb) { }

	// RVA: 0x89B557C Offset: 0x89B557C VA: 0x89B557C
	public static string GetStringAndRelease(StringBuilder sb) { }
}
