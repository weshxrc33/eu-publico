// Dll : System.Xml.dll
// Namespace: System.Xml.Schema
internal struct XsdDateTime // TypeDefIndex: 44428
{

	// Fields
	private DateTime dt; // 0x0
	private uint extra; // 0x8
	private static readonly int Lzyyyy; // 0x0
	private static readonly int Lzyyyy_; // 0x4
	private static readonly int Lzyyyy_MM; // 0x8
	private static readonly int Lzyyyy_MM_; // 0xC
	private static readonly int Lzyyyy_MM_dd; // 0x10
	private static readonly int Lzyyyy_MM_ddT; // 0x14
	private static readonly int LzHH; // 0x18
	private static readonly int LzHH_; // 0x1C
	private static readonly int LzHH_mm; // 0x20
	private static readonly int LzHH_mm_; // 0x24
	private static readonly int LzHH_mm_ss; // 0x28
	private static readonly int Lz_; // 0x2C
	private static readonly int Lz_zz; // 0x30
	private static readonly int Lz_zz_; // 0x34
	private static readonly int Lz_zz_zz; // 0x38
	private static readonly int Lz__; // 0x3C
	private static readonly int Lz__mm; // 0x40
	private static readonly int Lz__mm_; // 0x44
	private static readonly int Lz__mm__; // 0x48
	private static readonly int Lz__mm_dd; // 0x4C
	private static readonly int Lz___; // 0x50
	private static readonly int Lz___dd; // 0x54
	private static readonly XmlTypeCode[] typeCodes; // 0x58

	// Properties
	private XsdDateTime.DateTimeTypeCode InternalTypeCode { get; }
	private XsdDateTime.XsdDateTimeKind InternalKind { get; }
	public int Year { get; }
	public int Month { get; }
	public int Day { get; }
	public int Hour { get; }
	public int Minute { get; }
	public int Second { get; }
	public int Fraction { get; }
	public int ZoneHour { get; }
	public int ZoneMinute { get; }

	// Methods

	// RVA: 0x8C7E218 Offset: 0x8C7E218 VA: 0x8C7E218
	public void .ctor(DateTime dateTime, XsdDateTimeFlags kinds) { }

	// RVA: 0x8C7EFBC Offset: 0x8C7EFBC VA: 0x8C7EFBC
	private XsdDateTime.DateTimeTypeCode get_InternalTypeCode() { }

	// RVA: 0x8C7EFCC Offset: 0x8C7EFCC VA: 0x8C7EFCC
	private XsdDateTime.XsdDateTimeKind get_InternalKind() { }

	// RVA: 0x8C7EFDC Offset: 0x8C7EFDC VA: 0x8C7EFDC
	public int get_Year() { }

	// RVA: 0x8C7F0EC Offset: 0x8C7F0EC VA: 0x8C7F0EC
	public int get_Month() { }

	// RVA: 0x8C7F1FC Offset: 0x8C7F1FC VA: 0x8C7F1FC
	public int get_Day() { }

	// RVA: 0x8C7F30C Offset: 0x8C7F30C VA: 0x8C7F30C
	public int get_Hour() { }

	// RVA: 0x8C7F41C Offset: 0x8C7F41C VA: 0x8C7F41C
	public int get_Minute() { }

	// RVA: 0x8C7F52C Offset: 0x8C7F52C VA: 0x8C7F52C
	public int get_Second() { }

	// RVA: 0x8C7F63C Offset: 0x8C7F63C VA: 0x8C7F63C
	public int get_Fraction() { }

	// RVA: 0x8C7F764 Offset: 0x8C7F764 VA: 0x8C7F764
	public int get_ZoneHour() { }

	// RVA: 0x8C7F774 Offset: 0x8C7F774 VA: 0x8C7F774
	public int get_ZoneMinute() { }

	// RVA: 0x8C7E440 Offset: 0x8C7E440 VA: 0x8C7E440 Slot: 3
	public override string ToString() { }

	// RVA: 0x8C7F784 Offset: 0x8C7F784 VA: 0x8C7F784
	private void PrintDate(StringBuilder sb) { }

	// RVA: 0x8C7FAF4 Offset: 0x8C7FAF4 VA: 0x8C7FAF4
	private void PrintTime(StringBuilder sb) { }

	// RVA: 0x8C7FFE8 Offset: 0x8C7FFE8 VA: 0x8C7FFE8
	private void PrintZone(StringBuilder sb) { }

	// RVA: 0x8C7FF0C Offset: 0x8C7FF0C VA: 0x8C7FF0C
	private void IntToCharArray(char[] text, int start, int value, int digits) { }

	// RVA: 0x8C7FF80 Offset: 0x8C7FF80 VA: 0x8C7FF80
	private void ShortToCharArray(char[] text, int start, int value) { }

	// RVA: 0x8C80300 Offset: 0x8C80300 VA: 0x8C80300
	private static void .cctor() { }
}

// Dll : System.Xml.dll
// Namespace: 
private enum DateTimeTypeCode // TypeDefIndex: 44426
{

	// Fields
	public int value__; // 0x0
	public const XsdDateTime.DateTimeTypeCode DateTime = 0;
	public const XsdDateTime.DateTimeTypeCode Time = 1;
	public const XsdDateTime.DateTimeTypeCode Date = 2;
	public const XsdDateTime.DateTimeTypeCode GYearMonth = 3;
	public const XsdDateTime.DateTimeTypeCode GYear = 4;
	public const XsdDateTime.DateTimeTypeCode GMonthDay = 5;
	public const XsdDateTime.DateTimeTypeCode GDay = 6;
	public const XsdDateTime.DateTimeTypeCode GMonth = 7;
	public const XsdDateTime.DateTimeTypeCode XdrDateTime = 8;
}

// Dll : System.Xml.dll
// Namespace: 
private enum XsdDateTimeKind // TypeDefIndex: 44427
{

	// Fields
	public int value__; // 0x0
	public const XsdDateTime.XsdDateTimeKind Unspecified = 0;
	public const XsdDateTime.XsdDateTimeKind Zulu = 1;
	public const XsdDateTime.XsdDateTimeKind LocalWestOfZulu = 2;
	public const XsdDateTime.XsdDateTimeKind LocalEastOfZulu = 3;
}
