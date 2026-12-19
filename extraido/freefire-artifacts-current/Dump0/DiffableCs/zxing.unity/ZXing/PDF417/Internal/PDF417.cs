// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
internal sealed class PDF417 // TypeDefIndex: 42949
{

	// Fields
	private static readonly int[][] CODEWORD_TABLE; // 0x0
	private BarcodeMatrix barcodeMatrix; // 0x10
	private bool compact; // 0x18
	private Compaction compaction; // 0x1C
	private Encoding encoding; // 0x20
	private PDF417MacroMetadata metadata; // 0x28
	private bool disableEci; // 0x30
	private int minCols; // 0x34
	private int maxCols; // 0x38
	private int maxRows; // 0x3C
	private int minRows; // 0x40
	private float preferredRatio; // 0x44

	// Properties
	internal BarcodeMatrix BarcodeMatrix { get; }

	// Methods

	// RVA: 0x8E82630 Offset: 0x8E82630 VA: 0x8E82630
	internal void .ctor() { }

	// RVA: 0x8E82684 Offset: 0x8E82684 VA: 0x8E82684
	internal void .ctor(bool compact) { }

	// RVA: 0x8E826DC Offset: 0x8E826DC VA: 0x8E826DC
	internal BarcodeMatrix get_BarcodeMatrix() { }

	// RVA: 0x8E826E4 Offset: 0x8E826E4 VA: 0x8E826E4
	private static int calculateNumberOfRows(int m, int k, int c) { }

	// RVA: 0x8E82708 Offset: 0x8E82708 VA: 0x8E82708
	private static int getNumberOfPadCodewords(int m, int k, int c, int r) { }

	// RVA: 0x8E82728 Offset: 0x8E82728 VA: 0x8E82728
	private static void encodeChar(int pattern, int len, BarcodeRow logic) { }

	// RVA: 0x8E8285C Offset: 0x8E8285C VA: 0x8E8285C
	private void encodeLowLevel(string fullCodewords, int c, int r, int errorCorrectionLevel, BarcodeMatrix logic) { }

	// RVA: 0x8E82DB8 Offset: 0x8E82DB8 VA: 0x8E82DB8
	internal void generateBarcodeLogic(string msg, int errorCorrectionLevel, int longDimension, int shortDimension, ref int aspectRatio, bool autoECI) { }

	// RVA: 0x8E83C18 Offset: 0x8E83C18 VA: 0x8E83C18
	private string getMacroBlock(ref int sourceCodeWords) { }

	// RVA: 0x8E84E9C Offset: 0x8E84E9C VA: 0x8E84E9C
	private void appendMacroOptionalField(PDF417OptionalMacroFields field, string value, ref int sourceCodeWords, StringBuilder macroCodewords) { }

	// RVA: 0x8E84500 Offset: 0x8E84500 VA: 0x8E84500
	internal int[] determineDimensions(int sourceCodeWords, int errorCorrectionCodeWords, int longDimension, int shortDimension, ref int aspectRatio) { }

	// RVA: 0x8E850A8 Offset: 0x8E850A8 VA: 0x8E850A8
	internal void setDesiredAspectRatio(float ratio) { }

	// RVA: 0x8E850B0 Offset: 0x8E850B0 VA: 0x8E850B0
	internal void setDimensions(int maxCols, int minCols, int maxRows, int minRows) { }

	// RVA: 0x8E850BC Offset: 0x8E850BC VA: 0x8E850BC
	internal void setCompaction(Compaction compaction) { }

	// RVA: 0x8E850C4 Offset: 0x8E850C4 VA: 0x8E850C4
	internal void setCompact(bool compact) { }

	// RVA: 0x8E850CC Offset: 0x8E850CC VA: 0x8E850CC
	internal void setEncoding(Encoding encoding) { }

	// RVA: 0x8E850D4 Offset: 0x8E850D4 VA: 0x8E850D4
	internal void setDisableEci(bool disabled) { }

	// RVA: 0x8E850DC Offset: 0x8E850DC VA: 0x8E850DC
	internal void setMetaData(PDF417MacroMetadata metadata) { }

	// RVA: 0x8E850E4 Offset: 0x8E850E4 VA: 0x8E850E4
	private static void .cctor() { }
}
