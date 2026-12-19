// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode
public class QRCodeReader : Reader // TypeDefIndex: 42892
{

	// Fields
	private static readonly ResultPoint[] NO_POINTS; // 0x0
	private readonly Decoder decoder; // 0x10

	// Methods

	// RVA: 0x8E5473C Offset: 0x8E5473C VA: 0x8E5473C Slot: 4
	public Result decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E5531C Offset: 0x8E5531C VA: 0x8E5531C Slot: 5
	public void reset() { }

	// RVA: 0x8E54C70 Offset: 0x8E54C70 VA: 0x8E54C70
	private static BitMatrix extractPureBits(BitMatrix image) { }

	// RVA: 0x8E55320 Offset: 0x8E55320 VA: 0x8E55320
	private static bool moduleSize(int[] leftTopBlack, BitMatrix image, out float msize) { }

	// RVA: 0x8E50B88 Offset: 0x8E50B88 VA: 0x8E50B88
	public void .ctor() { }

	// RVA: 0x8E554CC Offset: 0x8E554CC VA: 0x8E554CC
	private static void .cctor() { }
}
