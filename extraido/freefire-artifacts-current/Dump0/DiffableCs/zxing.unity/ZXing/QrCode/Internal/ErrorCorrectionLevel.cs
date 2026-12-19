// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public sealed class ErrorCorrectionLevel // TypeDefIndex: 42900
{

	// Fields
	public static readonly ErrorCorrectionLevel L; // 0x0
	public static readonly ErrorCorrectionLevel M; // 0x8
	public static readonly ErrorCorrectionLevel Q; // 0x10
	public static readonly ErrorCorrectionLevel H; // 0x18
	private static readonly ErrorCorrectionLevel[] FOR_BITS; // 0x20
	private readonly int bits; // 0x10
	private readonly int ordinal_Renamed_Field; // 0x14
	private readonly string name; // 0x18

	// Properties
	public int Bits { get; }

	// Methods

	// RVA: 0x8E59FBC Offset: 0x8E59FBC VA: 0x8E59FBC
	private void .ctor(int ordinal, int bits, string name) { }

	// RVA: 0x8E5A004 Offset: 0x8E5A004 VA: 0x8E5A004
	public int get_Bits() { }

	// RVA: 0x8E5A00C Offset: 0x8E5A00C VA: 0x8E5A00C
	public int ordinal() { }

	// RVA: 0x8E5A014 Offset: 0x8E5A014 VA: 0x8E5A014 Slot: 3
	public override string ToString() { }

	// RVA: 0x8E5A01C Offset: 0x8E5A01C VA: 0x8E5A01C
	public static ErrorCorrectionLevel forBits(int bits) { }

	// RVA: 0x8E5A0FC Offset: 0x8E5A0FC VA: 0x8E5A0FC
	private static void .cctor() { }
}
