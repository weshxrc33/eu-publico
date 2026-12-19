// Dll : System.dll
// Namespace: System
internal static class IPv4AddressHelper // TypeDefIndex: 43155
{

	// Methods

	// RVA: 0x8C829D4 Offset: 0x8C829D4 VA: 0x8C829D4
	internal static int ParseHostNumber(ReadOnlySpan<char> str, int start, int end) { }

	// RVA: 0x8C82BDC Offset: 0x8C82BDC VA: 0x8C82BDC
	internal static bool IsValid(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile, bool unknownScheme) { }

	// RVA: 0x8C82A08 Offset: 0x8C82A08 VA: 0x8C82A08
	private static bool ParseCanonical(ReadOnlySpan<char> name, byte* numbers, int start, int end) { }

	// RVA: 0x8C82C08 Offset: 0x8C82C08 VA: 0x8C82C08
	internal static bool IsValidCanonical(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile) { }

	// RVA: 0x8C82F14 Offset: 0x8C82F14 VA: 0x8C82F14
	internal static long ParseNonCanonical(char* name, int start, ref int end, bool notImplicitFile) { }

	// RVA: 0x8C832F8 Offset: 0x8C832F8 VA: 0x8C832F8
	internal static string ParseCanonicalName(string str, int start, int end, ref bool isLoopback) { }

	// RVA: 0x8C83678 Offset: 0x8C83678 VA: 0x8C83678
	private static bool Parse(string name, byte* numbers, int start, int end) { }
}
