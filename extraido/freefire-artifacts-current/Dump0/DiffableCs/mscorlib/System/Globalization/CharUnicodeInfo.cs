// Dll : mscorlib.dll
// Namespace: System.Globalization
public static class CharUnicodeInfo // TypeDefIndex: 41211
{

	// Properties
	private static ReadOnlySpan<byte> CategoryLevel1Index { get; }
	private static ReadOnlySpan<byte> CategoryLevel2Index { get; }
	private static ReadOnlySpan<byte> CategoryLevel3Index { get; }
	private static ReadOnlySpan<byte> CategoriesValue { get; }

	// Methods

	// RVA: 0x8AEA110 Offset: 0x8AEA110 VA: 0x8AEA110
	internal static int InternalConvertToUtf32(string s, int index) { }

	// RVA: 0x8AEA1B8 Offset: 0x8AEA1B8 VA: 0x8AEA1B8
	public static UnicodeCategory GetUnicodeCategory(char ch) { }

	// RVA: 0x8AEA1E8 Offset: 0x8AEA1E8 VA: 0x8AEA1E8
	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	// RVA: 0x8AEA1D0 Offset: 0x8AEA1D0 VA: 0x8AEA1D0
	public static UnicodeCategory GetUnicodeCategory(int codePoint) { }

	// RVA: 0x8AEA358 Offset: 0x8AEA358 VA: 0x8AEA358
	internal static byte InternalGetCategoryValue(int ch, int offset) { }

	// RVA: 0x8AEA2A0 Offset: 0x8AEA2A0 VA: 0x8AEA2A0
	internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index) { }

	// RVA: 0x8AEA650 Offset: 0x8AEA650 VA: 0x8AEA650
	internal static bool IsWhiteSpace(char c) { }

	// RVA: 0x8AEA500 Offset: 0x8AEA500 VA: 0x8AEA500
	private static ReadOnlySpan<byte> get_CategoryLevel1Index() { }

	// RVA: 0x8AEA554 Offset: 0x8AEA554 VA: 0x8AEA554
	private static ReadOnlySpan<byte> get_CategoryLevel2Index() { }

	// RVA: 0x8AEA5A8 Offset: 0x8AEA5A8 VA: 0x8AEA5A8
	private static ReadOnlySpan<byte> get_CategoryLevel3Index() { }

	// RVA: 0x8AEA5FC Offset: 0x8AEA5FC VA: 0x8AEA5FC
	private static ReadOnlySpan<byte> get_CategoriesValue() { }
}
