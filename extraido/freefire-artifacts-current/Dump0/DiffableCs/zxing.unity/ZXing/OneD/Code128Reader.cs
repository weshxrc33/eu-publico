// Dll : zxing.unity.dll
// Namespace: ZXing.OneD
public sealed class Code128Reader : OneDReader // TypeDefIndex: 42960
{

	// Fields
	internal static int[][] CODE_PATTERNS; // 0x0
	private static readonly int MAX_AVG_VARIANCE; // 0x8
	private static readonly int MAX_INDIVIDUAL_VARIANCE; // 0xC

	// Methods

	// RVA: 0x8E8CA14 Offset: 0x8E8CA14 VA: 0x8E8CA14
	private static int[] findStartPattern(BitArray row) { }

	// RVA: 0x8E8CE48 Offset: 0x8E8CE48 VA: 0x8E8CE48
	private static bool decodeCode(BitArray row, int[] counters, int rowOffset, out int code) { }

	// RVA: 0x8E8D02C Offset: 0x8E8D02C VA: 0x8E8D02C Slot: 9
	public override Result decodeRow(int rowNumber, BitArray row, IDictionary<DecodeHintType, object> hints) { }

	// RVA: 0x8E8DD7C Offset: 0x8E8DD7C VA: 0x8E8DD7C
	public void .ctor() { }

	// RVA: 0x8E8DE04 Offset: 0x8E8DE04 VA: 0x8E8DE04
	private static void .cctor() { }
}
