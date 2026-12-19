// Dll : zxing.unity.dll
// Namespace: ZXing
public sealed class MultiFormatReader : Reader // TypeDefIndex: 42875
{

	// Fields
	private IDictionary<DecodeHintType, object> hints; // 0x10
	private IList<Reader> readers; // 0x18
	private int startWithReaderAt; // 0x20

	// Properties
	public IDictionary<DecodeHintType, object> Hints { set; }

	// Methods

	// RVA: 0x8E4F36C Offset: 0x8E4F36C VA: 0x8E4F36C Slot: 4
	public Result decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E4D1DC Offset: 0x8E4D1DC VA: 0x8E4D1DC
	public Result decodeWithState(BinaryBitmap image) { }

	// RVA: 0x8E4F39C Offset: 0x8E4F39C VA: 0x8E4F39C
	public void set_Hints(IDictionary<DecodeHintType, object> value) { }

	// RVA: 0x8E50BFC Offset: 0x8E50BFC VA: 0x8E50BFC Slot: 5
	public void reset() { }

	// RVA: 0x8E50800 Offset: 0x8E50800 VA: 0x8E50800
	private Result decodeInternal(BinaryBitmap image) { }

	// RVA: 0x8E50F5C Offset: 0x8E50F5C VA: 0x8E50F5C
	private Result decodeInternal(BinaryBitmap image, ResultPointCallback rpCallback) { }

	// RVA: 0x8E4C088 Offset: 0x8E4C088 VA: 0x8E4C088
	public void .ctor() { }
}
