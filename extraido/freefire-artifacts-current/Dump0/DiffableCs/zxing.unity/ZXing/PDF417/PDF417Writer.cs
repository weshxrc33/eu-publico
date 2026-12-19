// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417
public sealed class PDF417Writer : Writer // TypeDefIndex: 42930
{

	// Methods

	// RVA: 0x8E75E9C Offset: 0x8E75E9C VA: 0x8E75E9C Slot: 4
	public BitMatrix encode(string contents, BarcodeFormat format, int width, int height, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8E761EC Offset: 0x8E761EC VA: 0x8E761EC
	private static BitMatrix bitMatrixFromEncoder(PDF417 encoder, string contents, int errorCorrectionLevel, int width, int height, int margin, int aspectRatio, bool autoECI) { }

	// RVA: 0x8E76504 Offset: 0x8E76504 VA: 0x8E76504
	private static BitMatrix bitMatrixFromBitArray(sbyte[][] input, int margin) { }

	// RVA: 0x8E7631C Offset: 0x8E7631C VA: 0x8E7631C
	private static sbyte[][] rotateArray(sbyte[][] bitarray) { }

	// RVA: 0x8E7666C Offset: 0x8E7666C VA: 0x8E7666C
	public void .ctor() { }
}
