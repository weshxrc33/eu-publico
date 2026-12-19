// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded.Decoders
internal abstract class AI01weightDecoder : AI01decoder // TypeDefIndex: 43014
{

	// Methods

	// RVA: 0x8EB6E9C Offset: 0x8EB6E9C VA: 0x8EB6E9C
	internal void .ctor(BitArray information) { }

	// RVA: 0x8EB71D4 Offset: 0x8EB71D4 VA: 0x8EB71D4
	protected void encodeCompressedWeight(StringBuilder buf, int currentPos, int weightSize) { }

	//  Slot: 5
	protected abstract void addWeightCode(StringBuilder buf, int weight);

	//  Slot: 6
	protected abstract int checkWeight(int weight);
}
