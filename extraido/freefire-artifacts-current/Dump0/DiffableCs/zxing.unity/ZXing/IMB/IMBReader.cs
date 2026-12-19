// Dll : zxing.unity.dll
// Namespace: ZXing.IMB
public sealed class IMBReader : OneDReader // TypeDefIndex: 43030
{

	// Fields
	private static readonly int[] barPosA; // 0x0
	private static readonly int[] barPosB; // 0x8
	private static readonly int[] barPosC; // 0x10
	private static readonly int[] barPosD; // 0x18
	private static readonly int[] barPosE; // 0x20
	private static readonly int[] barPosF; // 0x28
	private static readonly int[] barPosG; // 0x30
	private static readonly int[] barPosH; // 0x38
	private static readonly int[] barPosI; // 0x40
	private static readonly int[] barPosJ; // 0x48
	private static readonly int[][] barPos; // 0x50
	private static readonly char[] barTypeA; // 0x58
	private static readonly char[] barTypeB; // 0x60
	private static readonly char[] barTypeC; // 0x68
	private static readonly char[] barTypeD; // 0x70
	private static readonly char[] barTypeE; // 0x78
	private static readonly char[] barTypeF; // 0x80
	private static readonly char[] barTypeG; // 0x88
	private static readonly char[] barTypeH; // 0x90
	private static readonly char[] barTypeI; // 0x98
	private static readonly char[] barTypeJ; // 0xA0
	private static readonly char[][] barType; // 0xA8
	private static readonly IDictionary<int, int> table1Check; // 0xB0
	private static readonly IDictionary<int, int> table2Check; // 0xB8
	private BinaryBitmap currentBitmap; // 0x10

	// Methods

	// RVA: 0x8EC24BC Offset: 0x8EC24BC VA: 0x8EC24BC
	private static void .cctor() { }

	// RVA: 0x8EC3094 Offset: 0x8EC3094 VA: 0x8EC3094 Slot: 8
	protected override Result doDecode(BinaryBitmap image, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EC30D8 Offset: 0x8EC30D8 VA: 0x8EC30D8 Slot: 7
	public override void reset() { }

	// RVA: 0x8EC3108 Offset: 0x8EC3108 VA: 0x8EC3108
	private ushort binaryStringToDec(string binary) { }

	// RVA: 0x8EC31F0 Offset: 0x8EC31F0 VA: 0x8EC31F0
	private string invertedBinaryString(string binary) { }

	// RVA: 0x8EC32C8 Offset: 0x8EC32C8 VA: 0x8EC32C8
	private bool getCodeWords(out int[] codeWord, string imb, IDictionary<int, int> table1Check, IDictionary<int, int> table2Check, int[][] barPos, char[][] barType) { }

	// RVA: 0x8EC4150 Offset: 0x8EC4150 VA: 0x8EC4150
	private string getTrackingNumber(string imb) { }

	// RVA: 0x8EC4B04 Offset: 0x8EC4B04 VA: 0x8EC4B04
	private void fillLists(BitArray row, BitArray topRow, BitArray botRow, ref List<int> listRow, ref List<int> listTop, ref List<int> listBot, int start, int stop) { }

	// RVA: 0x8EC4F90 Offset: 0x8EC4F90 VA: 0x8EC4F90
	private int isIMB(BitArray row, ref int pixelStartOffset, ref int pixelStopOffset, ref int pixelBarLength) { }

	// RVA: 0x8EC5104 Offset: 0x8EC5104 VA: 0x8EC5104
	private int getNumberBars(BitArray row, int start, int stop, int barWidth) { }

	// RVA: 0x8EC51B4 Offset: 0x8EC51B4 VA: 0x8EC51B4 Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8EC5AA4 Offset: 0x8EC5AA4 VA: 0x8EC5AA4
	public void .ctor() { }
}
