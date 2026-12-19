// Dll : mscorlib.dll
// Namespace: System.Globalization
internal class HebrewNumber // TypeDefIndex: 41231
{

	// Fields
	private static readonly HebrewNumber.HebrewValue[] s_hebrewValues; // 0x0
	private static char s_maxHebrewNumberCh; // 0x8
	private static readonly HebrewNumber.HS[] s_numberPasingState; // 0x10

	// Methods

	// RVA: 0x8AF9884 Offset: 0x8AF9884 VA: 0x8AF9884
	internal static string ToString(int Number) { }

	// RVA: 0x8AF75F0 Offset: 0x8AF75F0 VA: 0x8AF75F0
	internal static HebrewNumberParsingState ParseByChar(char ch, ref HebrewNumberParsingContext context) { }

	// RVA: 0x8AF7500 Offset: 0x8AF7500 VA: 0x8AF7500
	internal static bool IsDigit(char ch) { }

	// RVA: 0x8AF9B70 Offset: 0x8AF9B70 VA: 0x8AF9B70
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private enum HebrewToken // TypeDefIndex: 41228
{

	// Fields
	public short value__; // 0x0
	public const HebrewNumber.HebrewToken Invalid = -1;
	public const HebrewNumber.HebrewToken Digit400 = 0;
	public const HebrewNumber.HebrewToken Digit200_300 = 1;
	public const HebrewNumber.HebrewToken Digit100 = 2;
	public const HebrewNumber.HebrewToken Digit10 = 3;
	public const HebrewNumber.HebrewToken Digit1 = 4;
	public const HebrewNumber.HebrewToken Digit6_7 = 5;
	public const HebrewNumber.HebrewToken Digit7 = 6;
	public const HebrewNumber.HebrewToken Digit9 = 7;
	public const HebrewNumber.HebrewToken SingleQuote = 8;
	public const HebrewNumber.HebrewToken DoubleQuote = 9;
}

// Dll : mscorlib.dll
// Namespace: 
private struct HebrewValue // TypeDefIndex: 41229
{

	// Fields
	internal HebrewNumber.HebrewToken token; // 0x0
	internal short value; // 0x2

	// Methods

	// RVA: 0x8AF9E38 Offset: 0x8AF9E38 VA: 0x8AF9E38
	internal void .ctor(HebrewNumber.HebrewToken token, short value) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum HS // TypeDefIndex: 41230
{

	// Fields
	public sbyte value__; // 0x0
	public const HebrewNumber.HS _err = -1;
	public const HebrewNumber.HS Start = 0;
	public const HebrewNumber.HS S400 = 1;
	public const HebrewNumber.HS S400_400 = 2;
	public const HebrewNumber.HS S400_X00 = 3;
	public const HebrewNumber.HS S400_X0 = 4;
	public const HebrewNumber.HS X00_DQ = 5;
	public const HebrewNumber.HS S400_X00_X0 = 6;
	public const HebrewNumber.HS X0_DQ = 7;
	public const HebrewNumber.HS X = 8;
	public const HebrewNumber.HS X0 = 9;
	public const HebrewNumber.HS X00 = 10;
	public const HebrewNumber.HS S400_DQ = 11;
	public const HebrewNumber.HS S400_400_DQ = 12;
	public const HebrewNumber.HS S400_400_100 = 13;
	public const HebrewNumber.HS S9 = 14;
	public const HebrewNumber.HS X00_S9 = 15;
	public const HebrewNumber.HS S9_DQ = 16;
	public const HebrewNumber.HS END = 100;
}
