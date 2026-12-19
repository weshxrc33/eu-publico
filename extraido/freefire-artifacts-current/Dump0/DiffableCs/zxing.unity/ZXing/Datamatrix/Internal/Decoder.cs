// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Internal
public sealed class Decoder // TypeDefIndex: 43056
{

	// Fields
	private readonly ReedSolomonDecoder rsDecoder; // 0x10

	// Methods

	// RVA: 0x8ED84AC Offset: 0x8ED84AC VA: 0x8ED84AC
	public void .ctor() { }

	// RVA: 0x8ED8558 Offset: 0x8ED8558 VA: 0x8ED8558
	public DecoderResult decode(BitMatrix bits) { }

	// RVA: 0x8ED87D0 Offset: 0x8ED87D0 VA: 0x8ED87D0
	private bool correctErrors(byte[] codewordBytes, int numDataCodewords, out int errorsCorrected) { }
}
