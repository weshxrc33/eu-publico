// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public abstract class UPCEANReader : OneDReader // TypeDefIndex: 42991
{

	// Fields
	private static readonly int MAX_AVG_VARIANCE; // 0x0
	private static readonly int MAX_INDIVIDUAL_VARIANCE; // 0x4
	internal static int[] START_END_PATTERN; // 0x8
	internal static int[] MIDDLE_PATTERN; // 0x10
	internal static int[] END_PATTERN; // 0x18
	internal static int[][] L_PATTERNS; // 0x20
	internal static int[][] L_AND_G_PATTERNS; // 0x28
	private readonly StringBuilder decodeRowStringBuffer; // 0x10
	private readonly UPCEANExtensionSupport extensionReader; // 0x18
	private readonly EANManufacturerOrgSupport eanManSupport; // 0x20

	// Properties
	internal abstract BarcodeFormat BarcodeFormat { get; }

	// Methods

	// RVA: 0x8EAAB1C Offset: 0x8EAAB1C VA: 0x8EAAB1C
	private static void .cctor() { }

	// RVA: 0x8E96244 Offset: 0x8E96244 VA: 0x8E96244
	protected void .ctor() { }

	// RVA: 0x8EA4E4C Offset: 0x8EA4E4C VA: 0x8EA4E4C
	internal static int[] findStartGuardPattern(BitArray row) { }

	// RVA: 0x8EAB474 Offset: 0x8EAB474 VA: 0x8EAB474 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EAB514 Offset: 0x8EAB514 VA: 0x8EAB514 Slot: 10
	public virtual Result decodeRow(int rowNumber, BitArray row, int[] startGuardRange, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EABBB8 Offset: 0x8EABBB8 VA: 0x8EABBB8 Slot: 11
	protected virtual bool checkChecksum(string s) { }

	// RVA: 0x8E97C88 Offset: 0x8E97C88 VA: 0x8E97C88
	internal static bool checkStandardUPCEANChecksum(string s) { }

	// RVA: 0x8E97AA0 Offset: 0x8E97AA0 VA: 0x8E97AA0
	internal static Nullable<int> getStandardUPCEANChecksum(string s) { }

	// RVA: 0x8EABC38 Offset: 0x8EABC38 VA: 0x8EABC38 Slot: 12
	protected virtual int[] decodeEnd(BitArray row, int endStart) { }

	// RVA: 0x8E96DE0 Offset: 0x8E96DE0 VA: 0x8E96DE0
	internal static int[] findGuardPattern(BitArray row, int rowOffset, bool whiteFirst, int[] pattern) { }

	// RVA: 0x8EAB1C8 Offset: 0x8EAB1C8 VA: 0x8EAB1C8
	internal static int[] findGuardPattern(BitArray row, int rowOffset, bool whiteFirst, int[] pattern, int[] counters) { }

	// RVA: 0x8E967FC Offset: 0x8E967FC VA: 0x8E967FC
	internal static bool decodeDigit(BitArray row, int[] counters, int rowOffset, int[][] patterns, out int digit) { }

	//  Slot: 13
	internal abstract BarcodeFormat get_BarcodeFormat();

	//  Slot: 14
	protected internal abstract int decodeMiddle(BitArray row, int[] startRange, StringBuilder resultString);
}
