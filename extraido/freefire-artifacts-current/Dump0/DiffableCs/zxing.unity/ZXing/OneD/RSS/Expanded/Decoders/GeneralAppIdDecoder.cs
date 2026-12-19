// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded.Decoders
internal sealed class GeneralAppIdDecoder // TypeDefIndex: 43025
{

	// Fields
	private BitArray information; // 0x10
	private CurrentParsingState current; // 0x18
	private StringBuilder buffer; // 0x20

	// Methods

	// RVA: 0x8EB566C Offset: 0x8EB566C VA: 0x8EB566C
	internal void .ctor(BitArray information) { }

	// RVA: 0x8EB7D9C Offset: 0x8EB7D9C VA: 0x8EB7D9C
	internal string decodeAllCodes(StringBuilder buff, int initialPosition) { }

	// RVA: 0x8EBDA2C Offset: 0x8EBDA2C VA: 0x8EBDA2C
	private bool isStillNumeric(int pos) { }

	// RVA: 0x8EBDB14 Offset: 0x8EBDB14 VA: 0x8EBDB14
	private DecodedNumeric decodeNumeric(int pos) { }

	// RVA: 0x8EB67E0 Offset: 0x8EB67E0 VA: 0x8EB67E0
	internal int extractNumericValueFromBitArray(int pos, int bits) { }

	// RVA: 0x8EB5FAC Offset: 0x8EB5FAC VA: 0x8EB5FAC
	internal static int extractNumericValueFromBitArray(BitArray information, int pos, int bits) { }

	// RVA: 0x8EB6878 Offset: 0x8EB6878 VA: 0x8EB6878
	internal DecodedInformation decodeGeneralPurposeField(int pos, string remaining) { }

	// RVA: 0x8EBDDF4 Offset: 0x8EBDDF4 VA: 0x8EBDDF4
	private DecodedInformation parseBlocks() { }

	// RVA: 0x8EBE33C Offset: 0x8EBE33C VA: 0x8EBE33C
	private BlockParsedResult parseNumericBlock() { }

	// RVA: 0x8EBE0DC Offset: 0x8EBE0DC VA: 0x8EBE0DC
	private BlockParsedResult parseIsoIec646Block() { }

	// RVA: 0x8EBDE7C Offset: 0x8EBDE7C VA: 0x8EBDE7C
	private BlockParsedResult parseAlphaBlock() { }

	// RVA: 0x8EBEC98 Offset: 0x8EBEC98 VA: 0x8EBEC98
	private bool isStillIsoIec646(int pos) { }

	// RVA: 0x8EBE87C Offset: 0x8EBE87C VA: 0x8EBE87C
	private DecodedChar decodeIsoIec646(int pos) { }

	// RVA: 0x8EBF4AC Offset: 0x8EBF4AC VA: 0x8EBF4AC
	private bool isStillAlpha(int pos) { }

	// RVA: 0x8EBF1D0 Offset: 0x8EBF1D0 VA: 0x8EBF1D0
	private DecodedChar decodeAlphanumeric(int pos) { }

	// RVA: 0x8EBF080 Offset: 0x8EBF080 VA: 0x8EBF080
	private bool isAlphaTo646ToAlphaLatch(int pos) { }

	// RVA: 0x8EBEFB4 Offset: 0x8EBEFB4 VA: 0x8EBEFB4
	private bool isAlphaOr646ToNumericLatch(int pos) { }

	// RVA: 0x8EBE750 Offset: 0x8EBE750 VA: 0x8EBE750
	private bool isNumericToAlphaNumericLatch(int pos) { }
}
