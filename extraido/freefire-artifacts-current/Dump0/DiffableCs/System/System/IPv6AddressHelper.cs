// Dll : System.dll
// Namespace: System
internal static class IPv6AddressHelper // TypeDefIndex: 43156
{

	// Methods

	// RVA: 0x8C836E8 Offset: 0x8C836E8 VA: 0x8C836E8
	internal static ValueTuple<int, int> FindCompressionRange(ReadOnlySpan<ushort> numbers) { }

	// RVA: 0x8C837D4 Offset: 0x8C837D4 VA: 0x8C837D4
	internal static bool ShouldHaveIpv4Embedded(ReadOnlySpan<ushort> numbers) { }

	// RVA: 0x8C838B8 Offset: 0x8C838B8 VA: 0x8C838B8
	internal static bool IsValidStrict(char* name, int start, ref int end) { }

	// RVA: 0x8C83D44 Offset: 0x8C83D44 VA: 0x8C83D44
	internal static void Parse(ReadOnlySpan<char> address, ushort* numbers, int start, ref string scopeId) { }

	// RVA: 0x8C842C4 Offset: 0x8C842C4 VA: 0x8C842C4
	internal static string ParseCanonicalName(string str, int start, ref bool isLoopback, ref string scopeId) { }

	// RVA: 0x8C84998 Offset: 0x8C84998 VA: 0x8C84998
	private static bool IsLoopback(ReadOnlySpan<ushort> numbers) { }

	// RVA: 0x8C84A84 Offset: 0x8C84A84 VA: 0x8C84A84
	private static bool InternalIsValid(char* name, int start, ref int end, bool validateStrictAddress) { }

	// RVA: 0x8C84E6C Offset: 0x8C84E6C VA: 0x8C84E6C
	internal static bool IsValid(char* name, int start, ref int end) { }
}
