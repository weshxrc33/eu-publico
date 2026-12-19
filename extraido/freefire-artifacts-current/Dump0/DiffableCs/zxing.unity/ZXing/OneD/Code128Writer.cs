// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class Code128Writer : OneDimensionalCodeWriter // TypeDefIndex: 42962
{

	// Fields
	private bool forceCodesetB; // 0x14
	private static readonly IList<BarcodeFormat> supportedWriteFormats; // 0x0

	// Properties
	protected override IList<BarcodeFormat> SupportedWriteFormats { get; }

	// Methods

	// RVA: 0x8E8FF40 Offset: 0x8E8FF40 VA: 0x8E8FF40 Slot: 5
	protected override IList<BarcodeFormat> get_SupportedWriteFormats() { }

	// RVA: 0x8E8FFBC Offset: 0x8E8FFBC VA: 0x8E8FFBC Slot: 6
	public override bool[] encode(string contents) { }

	// RVA: 0x8E8FFF8 Offset: 0x8E8FFF8 VA: 0x8E8FFF8 Slot: 7
	public override bool[] encode(string contents, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8E9011C Offset: 0x8E9011C VA: 0x8E9011C
	private int check(string contents, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8E9056C Offset: 0x8E9056C VA: 0x8E9056C
	private bool[] encodeFast(string contents, int forcedCodeSet) { }

	// RVA: 0x8E91274 Offset: 0x8E91274 VA: 0x8E91274
	internal static bool[] produceResult(List<int[]> patterns, int checkSum) { }

	// RVA: 0x8E9175C Offset: 0x8E9175C VA: 0x8E9175C
	private static Code128Writer.CType findCType(string value, int start) { }

	// RVA: 0x8E90F20 Offset: 0x8E90F20 VA: 0x8E90F20
	private int chooseCode(string value, int start, int oldCode) { }

	// RVA: 0x8E9181C Offset: 0x8E9181C VA: 0x8E9181C
	public void .ctor() { }

	// RVA: 0x8E918A4 Offset: 0x8E918A4 VA: 0x8E918A4
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
private enum CType // TypeDefIndex: 42961
{

	// Fields
	public int value__; // 0x0
	public const Code128Writer.CType UNCODABLE = 0;
	public const Code128Writer.CType ONE_DIGIT = 1;
	public const Code128Writer.CType TWO_DIGITS = 2;
	public const Code128Writer.CType FNC_1 = 3;
}
