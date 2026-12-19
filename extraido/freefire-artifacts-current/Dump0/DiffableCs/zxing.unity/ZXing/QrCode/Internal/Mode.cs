// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public sealed class Mode // TypeDefIndex: 42903
{

	// Fields
	[CompilerGenerated]
	private Mode.Names <Name>k__BackingField; // 0x10
	public static readonly Mode TERMINATOR; // 0x0
	public static readonly Mode NUMERIC; // 0x8
	public static readonly Mode ALPHANUMERIC; // 0x10
	public static readonly Mode STRUCTURED_APPEND; // 0x18
	public static readonly Mode BYTE; // 0x20
	public static readonly Mode ECI; // 0x28
	public static readonly Mode KANJI; // 0x30
	public static readonly Mode FNC1_FIRST_POSITION; // 0x38
	public static readonly Mode FNC1_SECOND_POSITION; // 0x40
	public static readonly Mode HANZI; // 0x48
	private readonly int[] characterCountBitsForVersions; // 0x18
	[CompilerGenerated]
	private int <Bits>k__BackingField; // 0x20

	// Properties
	public Mode.Names Name { get; set; }
	public int Bits { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E5B3AC Offset: 0x8E5B3AC VA: 0x8E5B3AC
	public Mode.Names get_Name() { }

	[CompilerGenerated]
	// RVA: 0x8E5B3B4 Offset: 0x8E5B3B4 VA: 0x8E5B3B4
	private void set_Name(Mode.Names value) { }

	// RVA: 0x8E5B3BC Offset: 0x8E5B3BC VA: 0x8E5B3BC
	private void .ctor(int[] characterCountBitsForVersions, int bits, Mode.Names name) { }

	// RVA: 0x8E588F4 Offset: 0x8E588F4 VA: 0x8E588F4
	public static Mode forBits(int bits) { }

	// RVA: 0x8E58D64 Offset: 0x8E58D64 VA: 0x8E58D64
	public int getCharacterCountBits(Version version) { }

	[CompilerGenerated]
	// RVA: 0x8E5B40C Offset: 0x8E5B40C VA: 0x8E5B40C
	public int get_Bits() { }

	[CompilerGenerated]
	// RVA: 0x8E5B414 Offset: 0x8E5B414 VA: 0x8E5B414
	private void set_Bits(int value) { }

	// RVA: 0x8E5B41C Offset: 0x8E5B41C VA: 0x8E5B41C Slot: 3
	public override string ToString() { }

	// RVA: 0x8E5B490 Offset: 0x8E5B490 VA: 0x8E5B490
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
public enum Names // TypeDefIndex: 42902
{

	// Fields
	public int value__; // 0x0
	public const Mode.Names TERMINATOR = 0;
	public const Mode.Names NUMERIC = 1;
	public const Mode.Names ALPHANUMERIC = 2;
	public const Mode.Names STRUCTURED_APPEND = 3;
	public const Mode.Names BYTE = 4;
	public const Mode.Names ECI = 5;
	public const Mode.Names KANJI = 6;
	public const Mode.Names FNC1_FIRST_POSITION = 7;
	public const Mode.Names FNC1_SECOND_POSITION = 8;
	public const Mode.Names HANZI = 9;
}
