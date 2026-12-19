// Dll : System.dll
// Namespace: System.Net
internal class IPAddressParser // TypeDefIndex: 43328
{

	// Methods

	// RVA: 0x8CBDE2C Offset: 0x8CBDE2C VA: 0x8CBDE2C
	internal static IPAddress Parse(ReadOnlySpan<char> ipSpan, bool tryParse) { }

	// RVA: 0x8CBE924 Offset: 0x8CBE924 VA: 0x8CBE924
	internal static string IPv4AddressToString(uint address) { }

	// RVA: 0x8CBF9A4 Offset: 0x8CBF9A4 VA: 0x8CBF9A4
	internal static void IPv4AddressToString(uint address, StringBuilder destination) { }

	// RVA: 0x8CBF6C4 Offset: 0x8CBF6C4 VA: 0x8CBF6C4
	private static int IPv4AddressToStringHelper(uint address, char* addressString) { }

	// RVA: 0x8CBE90C Offset: 0x8CBE90C VA: 0x8CBE90C
	internal static string IPv6AddressToString(ushort[] address, uint scopeId) { }

	// RVA: 0x8CBFAFC Offset: 0x8CBFAFC VA: 0x8CBFAFC
	internal static StringBuilder IPv6AddressToStringHelper(ushort[] address, uint scopeId) { }

	// RVA: 0x8CBFA24 Offset: 0x8CBFA24 VA: 0x8CBFA24
	private static void FormatIPv4AddressNumber(int number, char* addressString, ref int offset) { }

	// RVA: 0x8CBF604 Offset: 0x8CBF604 VA: 0x8CBF604
	public static bool Ipv4StringToAddress(ReadOnlySpan<char> ipSpan, out long address) { }

	// RVA: 0x8CBF49C Offset: 0x8CBF49C VA: 0x8CBF49C
	public static bool Ipv6StringToAddress(ReadOnlySpan<char> ipSpan, ushort* numbers, int numbersLength, out uint scope) { }

	// RVA: 0x8CBFC8C Offset: 0x8CBFC8C VA: 0x8CBFC8C
	private static void AppendSections(ushort[] address, int fromInclusive, int toExclusive, StringBuilder buffer) { }

	// RVA: 0x8CC0008 Offset: 0x8CC0008 VA: 0x8CC0008
	private static void AppendHex(ushort value, StringBuilder buffer) { }

	// RVA: 0x8CBFFD0 Offset: 0x8CBFFD0 VA: 0x8CBFFD0
	private static uint ExtractIPv4Address(ushort[] address) { }

	// RVA: 0x8CC00A4 Offset: 0x8CC00A4 VA: 0x8CC00A4
	private static ushort Reverse(ushort number) { }
}
