// Dll : mscorlib.dll
// Namespace: System
internal static class ParseNumbers // TypeDefIndex: 40051
{

	// Methods

	// RVA: 0x8B7790C Offset: 0x8B7790C VA: 0x8B7790C
	public static long StringToLong(ReadOnlySpan<char> s, int radix, int flags) { }

	// RVA: 0x8B77930 Offset: 0x8B77930 VA: 0x8B77930
	public static long StringToLong(ReadOnlySpan<char> s, int radix, int flags, ref int currPos) { }

	// RVA: 0x8B78098 Offset: 0x8B78098 VA: 0x8B78098
	public static int StringToInt(ReadOnlySpan<char> s, int radix, int flags) { }

	// RVA: 0x8B780BC Offset: 0x8B780BC VA: 0x8B780BC
	public static int StringToInt(ReadOnlySpan<char> s, int radix, int flags, ref int currPos) { }

	// RVA: 0x8B787CC Offset: 0x8B787CC VA: 0x8B787CC
	public static string IntToString(int n, int radix, int width, char paddingChar, int flags) { }

	// RVA: 0x8B78B1C Offset: 0x8B78B1C VA: 0x8B78B1C
	public static string LongToString(long n, int radix, int width, char paddingChar, int flags) { }

	// RVA: 0x8B77D60 Offset: 0x8B77D60 VA: 0x8B77D60
	private static void EatWhiteSpace(ReadOnlySpan<char> s, ref int i) { }

	// RVA: 0x8B77E34 Offset: 0x8B77E34 VA: 0x8B77E34
	private static long GrabLongs(int radix, ReadOnlySpan<char> s, ref int i, bool isUnsigned) { }

	// RVA: 0x8B78530 Offset: 0x8B78530 VA: 0x8B78530
	private static int GrabInts(int radix, ReadOnlySpan<char> s, ref int i, bool isUnsigned) { }

	// RVA: 0x8B78F74 Offset: 0x8B78F74 VA: 0x8B78F74
	private static void ThrowOverflowInt32Exception() { }

	// RVA: 0x8B78ED4 Offset: 0x8B78ED4 VA: 0x8B78ED4
	private static void ThrowOverflowInt64Exception() { }

	// RVA: 0x8B78FC4 Offset: 0x8B78FC4 VA: 0x8B78FC4
	private static void ThrowOverflowUInt32Exception() { }

	// RVA: 0x8B78F24 Offset: 0x8B78F24 VA: 0x8B78F24
	private static void ThrowOverflowUInt64Exception() { }

	// RVA: 0x8B79014 Offset: 0x8B79014 VA: 0x8B79014
	private static bool IsDigit(char c, int radix, out int result) { }
}
