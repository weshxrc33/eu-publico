// Dll : System.dll
// Namespace: System
internal class DomainNameHelper // TypeDefIndex: 43179
{

	// Methods

	// RVA: 0x8C8AE08 Offset: 0x8C8AE08 VA: 0x8C8AE08
	internal static string ParseCanonicalName(string str, int start, int end, ref bool loopback) { }

	// RVA: 0x8C8AFA8 Offset: 0x8C8AFA8 VA: 0x8C8AFA8
	internal static bool IsValid(char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile) { }

	// RVA: 0x8C8B1D0 Offset: 0x8C8B1D0 VA: 0x8C8B1D0
	internal static bool IsValidByIri(char* name, ushort pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile) { }

	// RVA: 0x8C8B3C8 Offset: 0x8C8B3C8 VA: 0x8C8B3C8
	internal static string IdnEquivalent(string hostname) { }

	// RVA: 0x8C8B41C Offset: 0x8C8B41C VA: 0x8C8B41C
	internal static string IdnEquivalent(char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn) { }

	// RVA: 0x8C8B768 Offset: 0x8C8B768 VA: 0x8C8B768
	internal static string IdnEquivalent(char* hostname, int start, int end, ref bool allAscii, ref string bidiStrippedHost) { }

	// RVA: 0x8C8B9D0 Offset: 0x8C8B9D0 VA: 0x8C8B9D0
	private static bool IsIdnAce(string input, int index) { }

	// RVA: 0x8C8B984 Offset: 0x8C8B984 VA: 0x8C8B984
	private static bool IsIdnAce(char* input, int index) { }

	// RVA: 0x8C8BA64 Offset: 0x8C8BA64 VA: 0x8C8BA64
	internal static string UnicodeEquivalent(string idnHost, char* hostname, int start, int end) { }

	// RVA: 0x8C8BBA0 Offset: 0x8C8BBA0 VA: 0x8C8BBA0
	internal static string UnicodeEquivalent(char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn) { }

	// RVA: 0x8C8B148 Offset: 0x8C8B148 VA: 0x8C8B148
	private static bool IsASCIILetterOrDigit(char character, ref bool notCanonical) { }

	// RVA: 0x8C8B184 Offset: 0x8C8B184 VA: 0x8C8B184
	private static bool IsValidDomainLabelCharacter(char character, ref bool notCanonical) { }
}
