// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class UPCEReader : UPCEANReader // TypeDefIndex: 42993
{

	// Fields
	private static readonly int[] MIDDLE_END_PATTERN; // 0x0
	internal static readonly int[][] NUMSYS_AND_CHECK_DIGIT_PATTERNS; // 0x8
	private readonly int[] decodeMiddleCounters; // 0x28

	// Properties
	internal override BarcodeFormat BarcodeFormat { get; }

	// Methods

	// RVA: 0x8EA4940 Offset: 0x8EA4940 VA: 0x8EA4940
	public void .ctor() { }

	// RVA: 0x8EABD40 Offset: 0x8EABD40 VA: 0x8EABD40 Slot: 14
	protected internal override int decodeMiddle(BitArray row, int[] startRange, StringBuilder result) { }

	// RVA: 0x8EAC788 Offset: 0x8EAC788 VA: 0x8EAC788 Slot: 12
	protected override int[] decodeEnd(BitArray row, int endStart) { }

	// RVA: 0x8EAC8C8 Offset: 0x8EAC8C8 VA: 0x8EAC8C8 Slot: 11
	protected override bool checkChecksum(string s) { }

	// RVA: 0x8EABFD4 Offset: 0x8EABFD4 VA: 0x8EABFD4
	private static bool determineNumSysAndCheckDigit(StringBuilder resultString, int lgPatternFound) { }

	// RVA: 0x8EACC00 Offset: 0x8EACC00 VA: 0x8EACC00 Slot: 13
	internal override BarcodeFormat get_BarcodeFormat() { }

	// RVA: 0x8EAC98C Offset: 0x8EAC98C VA: 0x8EAC98C
	public static string convertUPCEtoUPCA(string upce) { }

	// RVA: 0x8EACC08 Offset: 0x8EACC08 VA: 0x8EACC08
	private static void .cctor() { }
}
