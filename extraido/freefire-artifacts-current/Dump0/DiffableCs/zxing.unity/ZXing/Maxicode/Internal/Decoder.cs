// Dll : zxing.unity.dll
// Namespace: ZXing.Maxicode.Internal
public sealed class Decoder // TypeDefIndex: 43029
{

	// Fields
	private readonly ReedSolomonDecoder rsDecoder; // 0x10

	// Methods

	// RVA: 0x8EBFDFC Offset: 0x8EBFDFC VA: 0x8EBFDFC
	public void .ctor() { }

	// RVA: 0x8EBFB24 Offset: 0x8EBFB24 VA: 0x8EBFB24
	public DecoderResult decode(BitMatrix bits, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EC21D0 Offset: 0x8EC21D0 VA: 0x8EC21D0
	private bool correctErrors(byte[] codewordBytes, int start, int dataCodewords, int ecCodewords, int mode, out int errorsCorrected) { }
}
