// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec
public sealed class AztecWriter : Writer // TypeDefIndex: 43090
{

	// Fields
	public static readonly Encoding DEFAULT_CHARSET; // 0x0

	// Methods

	// RVA: 0x8EEE560 Offset: 0x8EEE560 VA: 0x8EEE560
	private static void .cctor() { }

	// RVA: 0x8EEE5D8 Offset: 0x8EEE5D8 VA: 0x8EEE5D8 Slot: 4
	public BitMatrix encode(string contents, BarcodeFormat format, int width, int height, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8EEE6E8 Offset: 0x8EEE6E8 VA: 0x8EEE6E8
	public BitMatrix encode(byte[] contents, BarcodeFormat format, int width, int height, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8EEE748 Offset: 0x8EEE748 VA: 0x8EEE748
	private BitMatrix encode(byte[] contents, BarcodeFormat format, int width, int height, Encoding charset, IDictionary<EncodeHintType, object> hints) { }

	// RVA: 0x8EEEE80 Offset: 0x8EEEE80 VA: 0x8EEEE80
	private static BitMatrix encode(byte[] contents, BarcodeFormat format, int width, int height, Encoding charset, int eccPercent, int layers, bool disableEci, int margin) { }

	// RVA: 0x8EEFC9C Offset: 0x8EEFC9C VA: 0x8EEFC9C
	private static BitMatrix renderResult(AztecCode code, int width, int height, int margin) { }

	// RVA: 0x8EEFEC4 Offset: 0x8EEFEC4 VA: 0x8EEFEC4
	public void .ctor() { }
}
