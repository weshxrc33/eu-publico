// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
public sealed class DetectionResultRowIndicatorColumn : DetectionResultColumn // TypeDefIndex: 42939
{

	// Fields
	[CompilerGenerated]
	private bool <IsLeft>k__BackingField; // 0x20

	// Properties
	public bool IsLeft { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E7BC10 Offset: 0x8E7BC10 VA: 0x8E7BC10
	public bool get_IsLeft() { }

	[CompilerGenerated]
	// RVA: 0x8E7BC18 Offset: 0x8E7BC18 VA: 0x8E7BC18
	public void set_IsLeft(bool value) { }

	// RVA: 0x8E7BC20 Offset: 0x8E7BC20 VA: 0x8E7BC20
	public void .ctor(BoundingBox box, bool isLeft) { }

	// RVA: 0x8E7BC48 Offset: 0x8E7BC48 VA: 0x8E7BC48
	private void setRowNumbers() { }

	// RVA: 0x8E79E0C Offset: 0x8E79E0C VA: 0x8E79E0C
	public void adjustCompleteIndicatorColumnRowNumbers(BarcodeMetadata metadata) { }

	// RVA: 0x8E7BE64 Offset: 0x8E7BE64 VA: 0x8E7BE64
	public int[] getRowHeights() { }

	// RVA: 0x8E7C460 Offset: 0x8E7C460 VA: 0x8E7C460
	private void adjustIncompleteIndicatorColumnRowNumbers(BarcodeMetadata metadata) { }

	// RVA: 0x8E7BF74 Offset: 0x8E7BF74 VA: 0x8E7BF74
	public BarcodeMetadata getBarcodeMetadata() { }

	// RVA: 0x8E7BCD8 Offset: 0x8E7BCD8 VA: 0x8E7BCD8
	private void removeIncorrectCodewords(Codeword[] codewords, BarcodeMetadata metadata) { }

	// RVA: 0x8E7C780 Offset: 0x8E7C780 VA: 0x8E7C780 Slot: 3
	public override string ToString() { }
}
