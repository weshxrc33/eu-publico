// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix
public sealed class DataMatrixReader : Reader // TypeDefIndex: 43031
{

	// Fields
	private static readonly ResultPoint[] NO_POINTS; // 0x0
	private readonly Decoder decoder; // 0x10

	// Methods

	// RVA: 0x8EC5B2C Offset: 0x8EC5B2C VA: 0x8EC5B2C Slot: 4
	public Result decode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EC6078 Offset: 0x8EC6078 VA: 0x8EC6078 Slot: 5
	public void reset() { }

	// RVA: 0x8EC5E3C Offset: 0x8EC5E3C VA: 0x8EC5E3C
	private static BitMatrix extractPureBits(BitMatrix image) { }

	// RVA: 0x8EC607C Offset: 0x8EC607C VA: 0x8EC607C
	private static bool moduleSize(int[] leftTopBlack, BitMatrix image, out int modulesize) { }

	// RVA: 0x8EC6148 Offset: 0x8EC6148 VA: 0x8EC6148
	public void .ctor() { }

	// RVA: 0x8EC61C0 Offset: 0x8EC61C0 VA: 0x8EC61C0
	private static void .cctor() { }
}
