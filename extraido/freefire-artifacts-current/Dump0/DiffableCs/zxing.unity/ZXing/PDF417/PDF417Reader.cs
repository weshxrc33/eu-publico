// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417
public sealed class PDF417Reader : Reader // TypeDefIndex: 42928
{

	// Methods

	// RVA: 0x8E74A08 Offset: 0x8E74A08 VA: 0x8E74A08 Slot: 4
	public Result decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E74A50 Offset: 0x8E74A50 VA: 0x8E74A50
	private static Result[] decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints, bool multiple) { }

	// RVA: 0x8E75894 Offset: 0x8E75894 VA: 0x8E75894
	private static int getMaxWidth(ResultPoint p1, ResultPoint p2) { }

	// RVA: 0x8E7595C Offset: 0x8E7595C VA: 0x8E7595C
	private static int getMinWidth(ResultPoint p1, ResultPoint p2) { }

	// RVA: 0x8E754B4 Offset: 0x8E754B4 VA: 0x8E754B4
	private static int getMaxCodewordWidth(ResultPoint[] p) { }

	// RVA: 0x8E75114 Offset: 0x8E75114 VA: 0x8E75114
	private static int getMinCodewordWidth(ResultPoint[] p) { }

	// RVA: 0x8E75A24 Offset: 0x8E75A24 VA: 0x8E75A24 Slot: 5
	public void reset() { }

	// RVA: 0x8E75A28 Offset: 0x8E75A28 VA: 0x8E75A28
	public void .ctor() { }
}
