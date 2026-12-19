// Dll : Assembly-CSharp-firstpass.dll
// Namespace: ArabicSupport
public class ArabicFixer // TypeDefIndex: 42091
{

	// Fields
	private const string AMBIGUOUS_CHARS = " ,.;?!~()[]{}<>";
	private const string LTR_PUNCTUATIONS = "\t\n\r";

	// Methods

	// RVA: 0x147206C Offset: 0x147206C VA: 0x147206C
	public static string Fix(string str, bool needReverse) { }

	// RVA: 0x1472304 Offset: 0x1472304 VA: 0x1472304
	public static bool HasFixed(string s) { }

	// RVA: 0x14723F4 Offset: 0x14723F4 VA: 0x14723F4
	public static bool IsArabic(char character) { }

	// RVA: 0x147245C Offset: 0x147245C VA: 0x147245C
	public static bool IsArabic(string str) { }

	// RVA: 0x1472548 Offset: 0x1472548 VA: 0x1472548
	public static bool MaybeArabic(string str, float percent) { }

	// RVA: 0x1472650 Offset: 0x1472650 VA: 0x1472650
	public static bool IsRTL(string text, int index) { }

	// RVA: 0x1472998 Offset: 0x1472998 VA: 0x1472998
	private static int GetNextIndexByStep(string text, int index, int step) { }

	// RVA: 0x1472D04 Offset: 0x1472D04 VA: 0x1472D04
	private static ArabicFixer.Segment[] SplitByDirection(string str) { }

	// RVA: 0x147332C Offset: 0x147332C VA: 0x147332C
	public static string FixRTL(string str, bool rtl, bool needReverse) { }

	// RVA: 0x147207C Offset: 0x147207C VA: 0x147207C
	public static string Fix(string str, bool showTashkeel, bool useHinduNumbers, bool needReverse) { }

	// RVA: 0x14735E8 Offset: 0x14735E8 VA: 0x14735E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class Segment // TypeDefIndex: 42090
{

	// Fields
	public string Text; // 0x10
	public bool IsRTL; // 0x18

	// Methods

	// RVA: 0x1473324 Offset: 0x1473324 VA: 0x1473324
	public void .ctor() { }
}
