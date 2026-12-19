// Dll : zxing.unity.dll
// Namespace: ZXing.QrCode.Internal
public sealed class Decoder // TypeDefIndex: 42899
{

	// Fields
	private readonly ReedSolomonDecoder rsDecoder; // 0x10

	// Methods

	// RVA: 0x8E55420 Offset: 0x8E55420 VA: 0x8E55420
	public void .ctor() { }

	// RVA: 0x8E54FE0 Offset: 0x8E54FE0 VA: 0x8E54FE0
	public DecoderResult decode(BitMatrix bits, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E59BD4 Offset: 0x8E59BD4 VA: 0x8E59BD4
	private DecoderResult decode(BitMatrixParser parser, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E59E84 Offset: 0x8E59E84 VA: 0x8E59E84
	private bool correctErrors(byte[] codewordBytes, int numDataCodewords, out int errorsCorrected) { }
}
