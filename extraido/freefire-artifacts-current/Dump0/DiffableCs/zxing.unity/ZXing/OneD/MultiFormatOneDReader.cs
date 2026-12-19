// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class MultiFormatOneDReader : OneDReader // TypeDefIndex: 42979
{

	// Fields
	private readonly IList<OneDReader> readers; // 0x10

	// Methods

	// RVA: 0x8EA11E8 Offset: 0x8EA11E8 VA: 0x8EA11E8
	public void .ctor(IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EA417C Offset: 0x8EA417C VA: 0x8EA417C Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EA44C8 Offset: 0x8EA44C8 VA: 0x8EA44C8 Slot: 7
	public override void reset() { }
}
