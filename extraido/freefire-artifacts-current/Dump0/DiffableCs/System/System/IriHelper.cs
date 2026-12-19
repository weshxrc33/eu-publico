// Dll : System.dll
// Namespace: System
internal static class IriHelper // TypeDefIndex: 43159
{

	// Methods

	// RVA: 0x8C86234 Offset: 0x8C86234 VA: 0x8C86234
	internal static bool CheckIriUnicodeRange(char unicode, bool isQuery) { }

	// RVA: 0x8C8628C Offset: 0x8C8628C VA: 0x8C8628C
	internal static bool CheckIriUnicodeRange(char highSurr, char lowSurr, ref bool surrogatePair, bool isQuery) { }

	// RVA: 0x8C86908 Offset: 0x8C86908 VA: 0x8C86908
	internal static bool CheckIsReserved(char ch, UriComponents component) { }

	// RVA: 0x8C86A84 Offset: 0x8C86A84 VA: 0x8C86A84
	internal static string EscapeUnescapeIri(char* pInput, int start, int end, UriComponents component) { }
}
