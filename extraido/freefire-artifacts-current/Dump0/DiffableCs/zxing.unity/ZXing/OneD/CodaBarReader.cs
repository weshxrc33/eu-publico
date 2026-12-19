// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class CodaBarReader : OneDReader // TypeDefIndex: 42958
{

	// Fields
	private static readonly int MAX_ACCEPTABLE; // 0x0
	private static readonly int PADDING; // 0x4
	internal static readonly char[] ALPHABET; // 0x8
	internal static int[] CHARACTER_ENCODINGS; // 0x10
	private static readonly char[] STARTEND_ENCODING; // 0x18
	private readonly StringBuilder decodeRowResult; // 0x10
	private int[] counters; // 0x18
	private int counterLength; // 0x20

	// Methods

	// RVA: 0x8E8A16C Offset: 0x8E8A16C VA: 0x8E8A16C
	public void .ctor() { }

	// RVA: 0x8E8A244 Offset: 0x8E8A244 VA: 0x8E8A244 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E8B06C Offset: 0x8E8B06C VA: 0x8E8B06C
	private bool validatePattern(int start) { }

	// RVA: 0x8E8AA78 Offset: 0x8E8AA78 VA: 0x8E8AA78
	private bool setCounters(BitArray row) { }

	// RVA: 0x8E8BB68 Offset: 0x8E8BB68 VA: 0x8E8BB68
	private void counterAppend(int e) { }

	// RVA: 0x8E8AB4C Offset: 0x8E8AB4C VA: 0x8E8AB4C
	private int findStartPattern() { }

	// RVA: 0x8E8B034 Offset: 0x8E8B034 VA: 0x8E8B034
	internal static bool arrayContains(char[] array, char key) { }

	// RVA: 0x8E8ADE4 Offset: 0x8E8ADE4 VA: 0x8E8ADE4
	private int toNarrowWidePattern(int position) { }

	// RVA: 0x8E8BC40 Offset: 0x8E8BC40 VA: 0x8E8BC40
	private static void .cctor() { }
}
