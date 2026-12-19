// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
public sealed class Codeword // TypeDefIndex: 42934
{

	// Fields
	private static readonly int BARCODE_ROW_UNKNOWN; // 0x0
	[CompilerGenerated]
	private int <StartX>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <EndX>k__BackingField; // 0x14
	[CompilerGenerated]
	private int <Bucket>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <Value>k__BackingField; // 0x1C
	[CompilerGenerated]
	private int <RowNumber>k__BackingField; // 0x20

	// Properties
	public int StartX { get; set; }
	public int EndX { get; set; }
	public int Bucket { get; set; }
	public int Value { get; set; }
	public int RowNumber { get; set; }
	public int Width { get; }
	public bool HasValidRowNumber { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E77694 Offset: 0x8E77694 VA: 0x8E77694
	public int get_StartX() { }

	[CompilerGenerated]
	// RVA: 0x8E7769C Offset: 0x8E7769C VA: 0x8E7769C
	private void set_StartX(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E776A4 Offset: 0x8E776A4 VA: 0x8E776A4
	public int get_EndX() { }

	[CompilerGenerated]
	// RVA: 0x8E776AC Offset: 0x8E776AC VA: 0x8E776AC
	private void set_EndX(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E776B4 Offset: 0x8E776B4 VA: 0x8E776B4
	public int get_Bucket() { }

	[CompilerGenerated]
	// RVA: 0x8E776BC Offset: 0x8E776BC VA: 0x8E776BC
	private void set_Bucket(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E776C4 Offset: 0x8E776C4 VA: 0x8E776C4
	public int get_Value() { }

	[CompilerGenerated]
	// RVA: 0x8E776CC Offset: 0x8E776CC VA: 0x8E776CC
	private void set_Value(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E776D4 Offset: 0x8E776D4 VA: 0x8E776D4
	public int get_RowNumber() { }

	[CompilerGenerated]
	// RVA: 0x8E776DC Offset: 0x8E776DC VA: 0x8E776DC
	public void set_RowNumber(int value) { }

	// RVA: 0x8E776E4 Offset: 0x8E776E4 VA: 0x8E776E4
	public void .ctor(int startX, int endX, int bucket, int value) { }

	// RVA: 0x8E77784 Offset: 0x8E77784 VA: 0x8E77784
	public int get_Width() { }

	// RVA: 0x8E77790 Offset: 0x8E77790 VA: 0x8E77790
	public bool get_HasValidRowNumber() { }

	// RVA: 0x8E77864 Offset: 0x8E77864 VA: 0x8E77864
	public bool IsValidRowNumber(int rowNumber) { }

	// RVA: 0x8E77938 Offset: 0x8E77938 VA: 0x8E77938
	public void setRowNumberAsRowIndicatorColumn() { }

	// RVA: 0x8E77980 Offset: 0x8E77980 VA: 0x8E77980 Slot: 3
	public override string ToString() { }

	// RVA: 0x8E77A14 Offset: 0x8E77A14 VA: 0x8E77A14
	private static void .cctor() { }
}
