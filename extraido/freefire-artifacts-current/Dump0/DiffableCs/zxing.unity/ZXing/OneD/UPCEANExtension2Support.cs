// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
internal sealed class UPCEANExtension2Support // TypeDefIndex: 42988
{

	// Fields
	private readonly int[] decodeMiddleCounters; // 0x10
	private readonly StringBuilder decodeRowStringBuffer; // 0x18

	// Methods

	// RVA: 0x8EA9134 Offset: 0x8EA9134 VA: 0x8EA9134
	internal Result decodeRow(int rowNumber, BitArray row, int[] extensionStartRange) { }

	// RVA: 0x8EA9358 Offset: 0x8EA9358 VA: 0x8EA9358
	private int decodeMiddle(BitArray row, int[] startRange, StringBuilder resultString) { }

	// RVA: 0x8EA96D8 Offset: 0x8EA96D8 VA: 0x8EA96D8
	private static IDictionary<ResultMetadataType, object> parseExtensionString(string raw) { }

	// RVA: 0x8EA9868 Offset: 0x8EA9868 VA: 0x8EA9868
	public void .ctor() { }
}
