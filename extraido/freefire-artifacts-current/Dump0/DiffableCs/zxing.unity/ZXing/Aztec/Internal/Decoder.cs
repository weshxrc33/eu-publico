// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec.Internal
public sealed class Decoder // TypeDefIndex: 43094
{

	// Fields
	private static readonly string[] UPPER_TABLE; // 0x0
	private static readonly string[] LOWER_TABLE; // 0x8
	private static readonly string[] MIXED_TABLE; // 0x10
	private static readonly string[] PUNCT_TABLE; // 0x18
	private static readonly string[] DIGIT_TABLE; // 0x20
	private static Encoding DEFAULT_ENCODING; // 0x28
	private static readonly IDictionary<Decoder.Table, string[]> codeTables; // 0x30
	private static readonly IDictionary<char, Decoder.Table> codeTableMap; // 0x38
	private AztecDetectorResult ddata; // 0x10

	// Methods

	// RVA: 0x8EEE21C Offset: 0x8EEE21C VA: 0x8EEE21C
	public DecoderResult decode(AztecDetectorResult detectorResult) { }

	// RVA: 0x8EF0B48 Offset: 0x8EF0B48 VA: 0x8EF0B48
	private static string getEncodedData(bool[] correctedBits) { }

	// RVA: 0x8EF1C10 Offset: 0x8EF1C10 VA: 0x8EF1C10
	private static Decoder.Table getTable(char t) { }

	// RVA: 0x8EF1BE0 Offset: 0x8EF1BE0 VA: 0x8EF1BE0
	private static string getCharacter(string[] table, int code) { }

	// RVA: 0x8EF0644 Offset: 0x8EF0644 VA: 0x8EF0644
	private Decoder.CorrectedBitsResult correctBits(bool[] rawbits) { }

	// RVA: 0x8EEFFA0 Offset: 0x8EEFFA0 VA: 0x8EEFFA0
	private bool[] extractBits(BitMatrix matrix) { }

	// RVA: 0x8EF1B68 Offset: 0x8EF1B68 VA: 0x8EF1B68
	private static int readCode(bool[] rawbits, int startIndex, int length) { }

	// RVA: 0x8EF1EA8 Offset: 0x8EF1EA8 VA: 0x8EF1EA8
	private static byte readByte(bool[] rawbits, int startIndex) { }

	// RVA: 0x8EF1A74 Offset: 0x8EF1A74 VA: 0x8EF1A74
	internal static byte[] convertBoolArrayToByteArray(bool[] boolArr) { }

	// RVA: 0x8EF1E8C Offset: 0x8EF1E8C VA: 0x8EF1E8C
	private static int totalBitsInLayer(int layers, bool compact) { }

	// RVA: 0x8EEE214 Offset: 0x8EEE214 VA: 0x8EEE214
	public void .ctor() { }

	// RVA: 0x8EF2094 Offset: 0x8EF2094 VA: 0x8EF2094
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
private enum Table // TypeDefIndex: 43092
{

	// Fields
	public int value__; // 0x0
	public const Decoder.Table UPPER = 0;
	public const Decoder.Table LOWER = 1;
	public const Decoder.Table MIXED = 2;
	public const Decoder.Table DIGIT = 3;
	public const Decoder.Table PUNCT = 4;
	public const Decoder.Table BINARY = 5;
}

// Dll : zxing.unity.dll
// Namespace: 
internal sealed class CorrectedBitsResult // TypeDefIndex: 43093
{

	// Fields
	public bool[] correctBits; // 0x10
	public int errorsCorrected; // 0x18
	public int ecLevel; // 0x1C

	// Methods

	// RVA: 0x8EF1E40 Offset: 0x8EF1E40 VA: 0x8EF1E40
	public void .ctor(bool[] correctBits, int errorsCorrected, int ecLevel) { }
}
