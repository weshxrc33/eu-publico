// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class PharmaCodeReader : OneDReader // TypeDefIndex: 42984
{

	// Fields
	private static bool isBlack; // 0x0
	private static bool isWhite; // 0x1

	// Methods

	// RVA: 0x8EA678C Offset: 0x8EA678C VA: 0x8EA678C
	public static double mean(double[] m) { }

	// RVA: 0x8EA6840 Offset: 0x8EA6840 VA: 0x8EA6840 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EA70EC Offset: 0x8EA70EC VA: 0x8EA70EC
	private Nullable<int> finalProcessing(List<PharmaCodeReader.PixelInterval> gaps) { }

	// RVA: 0x8EA40F4 Offset: 0x8EA40F4 VA: 0x8EA40F4
	public void .ctor() { }

	// RVA: 0x8EA7560 Offset: 0x8EA7560 VA: 0x8EA7560
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal class PixelInterval // TypeDefIndex: 42983
{

	// Fields
	[CompilerGenerated]
	private bool <Color>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <Length>k__BackingField; // 0x14
	[CompilerGenerated]
	private int <Similar>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <Small>k__BackingField; // 0x1C
	[CompilerGenerated]
	private int <Large>k__BackingField; // 0x20

	// Properties
	public bool Color { get; set; }
	public int Length { get; set; }
	public int Similar { get; set; }
	public int Small { get; set; }
	public int Large { get; set; }

	// Methods

	// RVA: 0x8EA7080 Offset: 0x8EA7080 VA: 0x8EA7080
	public void .ctor(bool c, int l) { }

	[CompilerGenerated]
	// RVA: 0x8EA75B0 Offset: 0x8EA75B0 VA: 0x8EA75B0
	public bool get_Color() { }

	[CompilerGenerated]
	// RVA: 0x8EA75B8 Offset: 0x8EA75B8 VA: 0x8EA75B8
	private void set_Color(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8EA75C0 Offset: 0x8EA75C0 VA: 0x8EA75C0
	public int get_Length() { }

	[CompilerGenerated]
	// RVA: 0x8EA75C8 Offset: 0x8EA75C8 VA: 0x8EA75C8
	private void set_Length(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EA75D0 Offset: 0x8EA75D0 VA: 0x8EA75D0
	public int get_Similar() { }

	[CompilerGenerated]
	// RVA: 0x8EA75D8 Offset: 0x8EA75D8 VA: 0x8EA75D8
	private void set_Similar(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EA75E0 Offset: 0x8EA75E0 VA: 0x8EA75E0
	public int get_Small() { }

	[CompilerGenerated]
	// RVA: 0x8EA75E8 Offset: 0x8EA75E8 VA: 0x8EA75E8
	private void set_Small(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EA75F0 Offset: 0x8EA75F0 VA: 0x8EA75F0
	public int get_Large() { }

	[CompilerGenerated]
	// RVA: 0x8EA75F8 Offset: 0x8EA75F8 VA: 0x8EA75F8
	private void set_Large(int value) { }

	// RVA: 0x8EA70BC Offset: 0x8EA70BC VA: 0x8EA70BC
	public void incSimilar() { }

	// RVA: 0x8EA70CC Offset: 0x8EA70CC VA: 0x8EA70CC
	public void incSmall() { }

	// RVA: 0x8EA70DC Offset: 0x8EA70DC VA: 0x8EA70DC
	public void incLarge() { }
}
