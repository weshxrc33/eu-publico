// Dll : zxing.unity.dll
// Namespace: ZXing.OneD.RSS.Expanded.Decoders
internal static class FieldParser // TypeDefIndex: 43023
{

	// Fields
	private static readonly object VARIABLE_LENGTH; // 0x0
	private static readonly IDictionary<string, DataLength> TWO_DIGIT_DATA_LENGTH; // 0x8
	private static readonly IDictionary<string, DataLength> THREE_DIGIT_DATA_LENGTH; // 0x10
	private static readonly IDictionary<string, DataLength> THREE_DIGIT_PLUS_DIGIT_DATA_LENGTH; // 0x18
	private static readonly IDictionary<string, DataLength> FOUR_DIGIT_DATA_LENGTH; // 0x20

	// Methods

	// RVA: 0x8EB87A8 Offset: 0x8EB87A8 VA: 0x8EB87A8
	private static void .cctor() { }

	// RVA: 0x8EBD310 Offset: 0x8EBD310 VA: 0x8EBD310
	internal static string parseFieldsInGeneralPurpose(string rawInformation) { }

	// RVA: 0x8EBD86C Offset: 0x8EBD86C VA: 0x8EBD86C
	private static string processFixedAI(int aiSize, int fieldSize, string rawInformation) { }

	// RVA: 0x8EBD6E0 Offset: 0x8EBD6E0 VA: 0x8EBD6E0
	private static string processVariableAI(int aiSize, int variableFieldSize, string rawInformation) { }
}
