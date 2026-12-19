// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public sealed class QRCode // TypeDefIndex: 42925
{

	// Fields
	public static int NUM_MASK_PATTERNS; // 0x0
	[CompilerGenerated]
	private Mode <Mode>k__BackingField; // 0x10
	[CompilerGenerated]
	private ErrorCorrectionLevel <ECLevel>k__BackingField; // 0x18
	[CompilerGenerated]
	private Version <Version>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <MaskPattern>k__BackingField; // 0x28
	[CompilerGenerated]
	private ByteMatrix <Matrix>k__BackingField; // 0x30

	// Properties
	public Mode Mode { get; set; }
	public ErrorCorrectionLevel ECLevel { get; set; }
	public Version Version { get; set; }
	public int MaskPattern { get; set; }
	public ByteMatrix Matrix { get; set; }

	// Methods

	// RVA: 0x8E6C4BC Offset: 0x8E6C4BC VA: 0x8E6C4BC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x8E7448C Offset: 0x8E7448C VA: 0x8E7448C
	public Mode get_Mode() { }

	[CompilerGenerated]
	// RVA: 0x8E74494 Offset: 0x8E74494 VA: 0x8E74494
	public void set_Mode(Mode value) { }

	[CompilerGenerated]
	// RVA: 0x8E7449C Offset: 0x8E7449C VA: 0x8E7449C
	public ErrorCorrectionLevel get_ECLevel() { }

	[CompilerGenerated]
	// RVA: 0x8E744A4 Offset: 0x8E744A4 VA: 0x8E744A4
	public void set_ECLevel(ErrorCorrectionLevel value) { }

	[CompilerGenerated]
	// RVA: 0x8E744AC Offset: 0x8E744AC VA: 0x8E744AC
	public Version get_Version() { }

	[CompilerGenerated]
	// RVA: 0x8E744B4 Offset: 0x8E744B4 VA: 0x8E744B4
	public void set_Version(Version value) { }

	[CompilerGenerated]
	// RVA: 0x8E744BC Offset: 0x8E744BC VA: 0x8E744BC
	public int get_MaskPattern() { }

	[CompilerGenerated]
	// RVA: 0x8E744C4 Offset: 0x8E744C4 VA: 0x8E744C4
	public void set_MaskPattern(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E744CC Offset: 0x8E744CC VA: 0x8E744CC
	public ByteMatrix get_Matrix() { }

	[CompilerGenerated]
	// RVA: 0x8E744D4 Offset: 0x8E744D4 VA: 0x8E744D4
	public void set_Matrix(ByteMatrix value) { }

	// RVA: 0x8E744DC Offset: 0x8E744DC VA: 0x8E744DC Slot: 3
	public override string ToString() { }

	// RVA: 0x8E6C4E8 Offset: 0x8E6C4E8 VA: 0x8E6C4E8
	public static bool isValidMaskPattern(int maskPattern) { }

	// RVA: 0x8E74720 Offset: 0x8E74720 VA: 0x8E74720
	private static void .cctor() { }
}
