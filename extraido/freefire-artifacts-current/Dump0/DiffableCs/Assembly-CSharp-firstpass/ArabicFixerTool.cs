// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
internal class ArabicFixerTool // TypeDefIndex: 41704
{

	// Fields
	internal static bool showTashkeel; // 0x0
	internal static bool combineTashkeel; // 0x1
	internal static bool useHinduNumbers; // 0x2
	private static string PersianChar; // 0x8
	private static string UrduChar; // 0x10

	// Methods

	// RVA: 0x14F7FAC Offset: 0x14F7FAC VA: 0x14F7FAC
	internal static string RemoveTashkeel(string str, out List<TashkeelLocation> tashkeelLocation) { }

	// RVA: 0x14F8684 Offset: 0x14F8684 VA: 0x14F8684
	internal static char[] ReturnTashkeel(char[] letters, List<TashkeelLocation> tashkeelLocation) { }

	// RVA: 0x14F88DC Offset: 0x14F88DC VA: 0x14F88DC
	internal static string FixLine(string str, bool needReverse) { }

	// RVA: 0x14F9DAC Offset: 0x14F9DAC VA: 0x14F9DAC
	internal static bool IsIgnoredCharacter(char ch) { }

	// RVA: 0x14FA4B0 Offset: 0x14FA4B0 VA: 0x14FA4B0
	internal static bool IsLeadingLetter(char[] letters, int index) { }

	// RVA: 0x14FA304 Offset: 0x14FA304 VA: 0x14FA304
	internal static bool IsFinishingLetter(char[] letters, int index) { }

	// RVA: 0x14F9F28 Offset: 0x14F9F28 VA: 0x14F9F28
	internal static bool IsMiddleLetter(char[] letters, int index) { }

	// RVA: 0x14FA8E8 Offset: 0x14FA8E8 VA: 0x14FA8E8
	public void .ctor() { }

	// RVA: 0x14FA8F0 Offset: 0x14FA8F0 VA: 0x14FA8F0
	private static void .cctor() { }
}
