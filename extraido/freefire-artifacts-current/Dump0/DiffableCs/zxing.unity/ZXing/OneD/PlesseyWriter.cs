// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class PlesseyWriter : OneDimensionalCodeWriter // TypeDefIndex: 42985
{

	// Fields
	private static readonly int[] startWidths; // 0x0
	private static readonly int[] terminationWidths; // 0x8
	private static readonly int[] endWidths; // 0x10
	private static readonly int[][] numberWidths; // 0x18
	private static readonly byte[] crcGrid; // 0x20
	private static readonly int[] crc0Widths; // 0x28
	private static readonly int[] crc1Widths; // 0x30
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x38

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8EA7600 Offset: 0x8EA7600 VA: 0x8EA7600 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8EA767C Offset: 0x8EA767C VA: 0x8EA767C Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8EA8460 Offset: 0x8EA8460 VA: 0x8EA8460
	public void .ctor() { }

	// RVA: 0x8EA84CC Offset: 0x8EA84CC VA: 0x8EA84CC
	private static void .cctor() { }
}
