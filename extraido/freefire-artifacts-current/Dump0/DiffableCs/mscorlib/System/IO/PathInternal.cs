// Dll : mscorlib.dll
// Namespace: System.IO
internal static class PathInternal // TypeDefIndex: 41137
{

	// Fields
	private static readonly bool s_isCaseSensitive; // 0x0

	// Properties
	internal static StringComparison StringComparison { get; }
	internal static bool IsCaseSensitive { get; }

	// Methods

	// RVA: 0x8A99548 Offset: 0x8A99548 VA: 0x8A99548
	internal static int GetRootLength(ReadOnlySpan<char> path) { }

	// RVA: 0x8A995DC Offset: 0x8A995DC VA: 0x8A995DC
	internal static bool IsDirectorySeparator(char c) { }

	// RVA: 0x8A995E8 Offset: 0x8A995E8 VA: 0x8A995E8
	internal static bool EndsInDirectorySeparator(ReadOnlySpan<char> path) { }

	// RVA: 0x8A99680 Offset: 0x8A99680 VA: 0x8A99680
	internal static bool StartsWithDirectorySeparator(ReadOnlySpan<char> path) { }

	// RVA: 0x8A99714 Offset: 0x8A99714 VA: 0x8A99714
	internal static string EnsureTrailingSeparator(string path) { }

	// RVA: 0x8A99880 Offset: 0x8A99880 VA: 0x8A99880
	internal static string TrimEndingDirectorySeparator(string path) { }

	// RVA: 0x8A99B64 Offset: 0x8A99B64 VA: 0x8A99B64
	internal static ReadOnlySpan<char> TrimEndingDirectorySeparator(ReadOnlySpan<char> path) { }

	// RVA: 0x8A99A64 Offset: 0x8A99A64 VA: 0x8A99A64
	internal static bool IsRoot(ReadOnlySpan<char> path) { }

	// RVA: 0x8A99CF8 Offset: 0x8A99CF8 VA: 0x8A99CF8
	internal static StringComparison get_StringComparison() { }

	// RVA: 0x8A99D60 Offset: 0x8A99D60 VA: 0x8A99D60
	internal static bool get_IsCaseSensitive() { }

	// RVA: 0x8A99DDC Offset: 0x8A99DDC VA: 0x8A99DDC
	private static bool GetIsCaseSensitive() { }

	// RVA: 0x8A9A0C4 Offset: 0x8A9A0C4 VA: 0x8A9A0C4
	public static bool IsPartiallyQualified(string path) { }

	// RVA: 0x8A9A0CC Offset: 0x8A9A0CC VA: 0x8A9A0CC
	private static void .cctor() { }
}
