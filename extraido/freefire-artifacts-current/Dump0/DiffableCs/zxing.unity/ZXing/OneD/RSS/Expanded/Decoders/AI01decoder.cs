// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded.Decoders
internal abstract class AI01decoder : AbstractExpandedDecoder // TypeDefIndex: 43013
{

	// Fields
	protected static int GTIN_SIZE; // 0x0

	// Methods

	// RVA: 0x8EB6480 Offset: 0x8EB6480 VA: 0x8EB6480
	internal void .ctor(BitArray information) { }

	// RVA: 0x8EB6744 Offset: 0x8EB6744 VA: 0x8EB6744
	protected void encodeCompressedGtin(StringBuilder buf, int currentPos) { }

	// RVA: 0x8EB7AB4 Offset: 0x8EB7AB4 VA: 0x8EB7AB4
	protected void encodeCompressedGtinWithoutAI(StringBuilder buf, int currentPos, int initialBufferPosition) { }

	// RVA: 0x8EB7F9C Offset: 0x8EB7F9C VA: 0x8EB7F9C
	private static void appendCheckDigit(StringBuilder buf, int currentPos) { }

	// RVA: 0x8EB8174 Offset: 0x8EB8174 VA: 0x8EB8174
	private static void .cctor() { }
}
