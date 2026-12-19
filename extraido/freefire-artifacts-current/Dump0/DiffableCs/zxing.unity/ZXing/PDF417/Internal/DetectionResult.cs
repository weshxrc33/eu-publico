// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
public class DetectionResult // TypeDefIndex: 42937
{

	// Fields
	[CompilerGenerated]
	private BarcodeMetadata <Metadata>k__BackingField; // 0x10
	[CompilerGenerated]
	private DetectionResultColumn[] <DetectionResultColumns>k__BackingField; // 0x18
	[CompilerGenerated]
	private BoundingBox <Box>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <ColumnCount>k__BackingField; // 0x28

	// Properties
	public BarcodeMetadata Metadata { get; set; }
	public DetectionResultColumn[] DetectionResultColumns { get; set; }
	public BoundingBox Box { get; set; }
	public int ColumnCount { get; set; }
	public int RowCount { get; }
	public int ErrorCorrectionLevel { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E79968 Offset: 0x8E79968 VA: 0x8E79968
	public BarcodeMetadata get_Metadata() { }

	[CompilerGenerated]
	// RVA: 0x8E79970 Offset: 0x8E79970 VA: 0x8E79970
	private void set_Metadata(BarcodeMetadata value) { }

	[CompilerGenerated]
	// RVA: 0x8E79978 Offset: 0x8E79978 VA: 0x8E79978
	public DetectionResultColumn[] get_DetectionResultColumns() { }

	[CompilerGenerated]
	// RVA: 0x8E79980 Offset: 0x8E79980 VA: 0x8E79980
	public void set_DetectionResultColumns(DetectionResultColumn[] value) { }

	[CompilerGenerated]
	// RVA: 0x8E79988 Offset: 0x8E79988 VA: 0x8E79988
	public BoundingBox get_Box() { }

	[CompilerGenerated]
	// RVA: 0x8E79990 Offset: 0x8E79990 VA: 0x8E79990
	internal void set_Box(BoundingBox value) { }

	[CompilerGenerated]
	// RVA: 0x8E79998 Offset: 0x8E79998 VA: 0x8E79998
	public int get_ColumnCount() { }

	[CompilerGenerated]
	// RVA: 0x8E799A0 Offset: 0x8E799A0 VA: 0x8E799A0
	private void set_ColumnCount(int value) { }

	// RVA: 0x8E799A8 Offset: 0x8E799A8 VA: 0x8E799A8
	public int get_RowCount() { }

	// RVA: 0x8E799C4 Offset: 0x8E799C4 VA: 0x8E799C4
	public int get_ErrorCorrectionLevel() { }

	// RVA: 0x8E799E0 Offset: 0x8E799E0 VA: 0x8E799E0
	public void .ctor(BarcodeMetadata metadata, BoundingBox box) { }

	// RVA: 0x8E79A88 Offset: 0x8E79A88 VA: 0x8E79A88
	public DetectionResultColumn[] getDetectionResultColumns() { }

	// RVA: 0x8E79BDC Offset: 0x8E79BDC VA: 0x8E79BDC
	private void adjustIndicatorColumnRowNumbers(DetectionResultColumn detectionResultColumn) { }

	// RVA: 0x8E79C60 Offset: 0x8E79C60 VA: 0x8E79C60
	private int adjustRowNumbers() { }

	// RVA: 0x8E7A18C Offset: 0x8E7A18C VA: 0x8E7A18C
	private int adjustRowNumbersByRow() { }

	// RVA: 0x8E7A6D0 Offset: 0x8E7A6D0 VA: 0x8E7A6D0
	private void adjustRowNumbersFromBothRI() { }

	// RVA: 0x8E7AC4C Offset: 0x8E7AC4C VA: 0x8E7AC4C
	private int adjustRowNumbersFromRRI() { }

	// RVA: 0x8E7A930 Offset: 0x8E7A930 VA: 0x8E7A930
	private int adjustRowNumbersFromLRI() { }

	// RVA: 0x8E7AF6C Offset: 0x8E7AF6C VA: 0x8E7AF6C
	private static int adjustRowNumberIfValid(int rowIndicatorRowNumber, int invalidRowCounts, Codeword codeword) { }

	// RVA: 0x8E7A1C4 Offset: 0x8E7A1C4 VA: 0x8E7A1C4
	private void adjustRowNumbers(int barcodeColumn, int codewordsRow, Codeword[] codewords) { }

	// RVA: 0x8E7B0F4 Offset: 0x8E7B0F4 VA: 0x8E7B0F4
	private static bool adjustRowNumber(Codeword codeword, Codeword otherCodeword) { }

	// RVA: 0x8E7B200 Offset: 0x8E7B200 VA: 0x8E7B200 Slot: 3
	public override string ToString() { }
}
