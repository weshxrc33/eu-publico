// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
internal sealed class UPCEANExtension5Support // TypeDefIndex: 42989
{

	// Fields
	private static readonly int[] CHECK_DIGIT_ENCODINGS; // 0x0
	private readonly int[] decodeMiddleCounters; // 0x10
	private readonly StringBuilder decodeRowStringBuffer; // 0x18

	// Methods

	// RVA: 0x8EA9910 Offset: 0x8EA9910 VA: 0x8EA9910
	internal Result decodeRow(int rowNumber, BitArray row, int[] extensionStartRange) { }

	// RVA: 0x8EA9B5C Offset: 0x8EA9B5C VA: 0x8EA9B5C
	private int decodeMiddle(BitArray row, int[] startRange, StringBuilder resultString) { }

	// RVA: 0x8EAA3B8 Offset: 0x8EAA3B8 VA: 0x8EAA3B8
	private static int extensionChecksum(string s) { }

	// RVA: 0x8EAA300 Offset: 0x8EAA300 VA: 0x8EAA300
	private static bool determineCheckDigit(int lgPatternFound, out int checkDigit) { }

	// RVA: 0x8EAA194 Offset: 0x8EAA194 VA: 0x8EAA194
	private static IDictionary<ResultMetadataType, object> parseExtensionString(string raw) { }

	// RVA: 0x8EAA484 Offset: 0x8EAA484 VA: 0x8EAA484
	private static string parseExtension5String(string raw) { }

	// RVA: 0x8EAA6EC Offset: 0x8EAA6EC VA: 0x8EAA6EC
	public void .ctor() { }

	// RVA: 0x8EAA794 Offset: 0x8EAA794 VA: 0x8EAA794
	private static void .cctor() { }
}
