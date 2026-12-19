// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class EAN8Reader : UPCEANReader // TypeDefIndex: 42972
{

	// Fields
	private readonly int[] decodeMiddleCounters; // 0x28

	// Properties
	internal override BarcodeFormat BarcodeFormat { get; }

	// Methods

	// RVA: 0x8E9819C Offset: 0x8E9819C VA: 0x8E9819C
	public void .ctor() { }

	// RVA: 0x8E9822C Offset: 0x8E9822C VA: 0x8E9822C Slot: 14
	protected internal override int decodeMiddle(BitArray row, int[] startRange, StringBuilder result) { }

	// RVA: 0x8E98B10 Offset: 0x8E98B10 VA: 0x8E98B10 Slot: 13
	internal override BarcodeFormat get_BarcodeFormat() { }
}
