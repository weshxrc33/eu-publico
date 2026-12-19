// Dll : System.dll
// Namespace: System
internal static class UriHelper // TypeDefIndex: 43174
{

	// Fields
	private static readonly char[] HexUpperChars; // 0x0

	// Methods

	// RVA: 0x8C87FFC Offset: 0x8C87FFC VA: 0x8C87FFC
	internal static char[] EscapeString(string input, int start, int end, char[] dest, ref int destPos, bool isUriString, char force1, char force2, char rsvd) { }

	// RVA: 0x8C88754 Offset: 0x8C88754 VA: 0x8C88754
	private static char[] EnsureDestinationSize(char* pStr, char[] dest, int currentInputPos, short charsToAdd, short minReallocateChars, ref int destPos, int prevInputPos) { }

	// RVA: 0x8C88C24 Offset: 0x8C88C24 VA: 0x8C88C24
	internal static char[] UnescapeString(string input, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery) { }

	// RVA: 0x8C88CFC Offset: 0x8C88CFC VA: 0x8C88CFC
	internal static char[] UnescapeString(char* pStr, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery) { }

	// RVA: 0x8C87618 Offset: 0x8C87618 VA: 0x8C87618
	internal static void MatchUTF8Sequence(char* pDest, char[] dest, ref int destOffset, char[] unescapedChars, int charCount, byte[] bytes, int byteCount, bool isQuery, bool iriParsing) { }

	// RVA: 0x8C87ED0 Offset: 0x8C87ED0 VA: 0x8C87ED0
	internal static void EscapeAsciiChar(char ch, char[] to, ref int pos) { }

	// RVA: 0x8C87540 Offset: 0x8C87540 VA: 0x8C87540
	internal static char EscapedAscii(char digit, char next) { }

	// RVA: 0x8C875A8 Offset: 0x8C875A8 VA: 0x8C875A8
	internal static bool IsNotSafeForUnescape(char ch) { }

	// RVA: 0x8C88A88 Offset: 0x8C88A88 VA: 0x8C88A88
	private static bool IsReservedUnreservedOrHash(char c) { }

	// RVA: 0x8C88910 Offset: 0x8C88910 VA: 0x8C88910
	internal static bool IsUnreserved(char c) { }

	// RVA: 0x8C8986C Offset: 0x8C8986C VA: 0x8C8986C
	internal static bool Is3986Unreserved(char c) { }

	// RVA: 0x8C8993C Offset: 0x8C8993C VA: 0x8C8993C
	private static void .cctor() { }
}
