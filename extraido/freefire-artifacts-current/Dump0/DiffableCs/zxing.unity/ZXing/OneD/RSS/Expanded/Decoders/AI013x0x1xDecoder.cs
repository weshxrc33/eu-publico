// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded.Decoders
internal sealed class AI013x0x1xDecoder : AI01weightDecoder // TypeDefIndex: 43010
{

	// Fields
	private static int HEADER_SIZE; // 0x0
	private static int WEIGHT_SIZE; // 0x4
	private static int DATE_SIZE; // 0x8
	private string dateCode; // 0x20
	private string firstAIdigits; // 0x28

	// Methods

	// RVA: 0x8EB632C Offset: 0x8EB632C VA: 0x8EB632C
	internal void .ctor(BitArray information, string firstAIdigits, string dateCode) { }

	// RVA: 0x8EB6F84 Offset: 0x8EB6F84 VA: 0x8EB6F84 Slot: 4
	public override string parseInformation() { }

	// RVA: 0x8EB7384 Offset: 0x8EB7384 VA: 0x8EB7384
	private void encodeCompressedDate(StringBuilder buf, int currentPos) { }

	// RVA: 0x8EB7598 Offset: 0x8EB7598 VA: 0x8EB7598 Slot: 5
	protected override void addWeightCode(StringBuilder buf, int weight) { }

	// RVA: 0x8EB7618 Offset: 0x8EB7618 VA: 0x8EB7618 Slot: 6
	protected override int checkWeight(int weight) { }

	// RVA: 0x8EB7640 Offset: 0x8EB7640 VA: 0x8EB7640
	private static void .cctor() { }
}
