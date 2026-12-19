// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class EAN13Reader : UPCEANReader // TypeDefIndex: 42970
{

	// Fields
	internal static int[] FIRST_DIGIT_ENCODINGS; // 0x0
	private readonly int[] decodeMiddleCounters; // 0x28

	// Properties
	internal override BarcodeFormat BarcodeFormat { get; }

	// Methods

	// RVA: 0x8E961B4 Offset: 0x8E961B4 VA: 0x8E961B4
	public void .ctor() { }

	// RVA: 0x8E96354 Offset: 0x8E96354 VA: 0x8E96354 Slot: 14
	protected internal override int decodeMiddle(BitArray row, int[] startRange, StringBuilder resultString) { }

	// RVA: 0x8E96E90 Offset: 0x8E96E90 VA: 0x8E96E90 Slot: 13
	internal override BarcodeFormat get_BarcodeFormat() { }

	// RVA: 0x8E96A00 Offset: 0x8E96A00 VA: 0x8E96A00
	private static bool determineFirstDigit(StringBuilder resultString, int lgPatternFound) { }

	// RVA: 0x8E96E98 Offset: 0x8E96E98 VA: 0x8E96E98
	private static void .cctor() { }
}
