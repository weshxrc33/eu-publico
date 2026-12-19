// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public class GlobalHistogramBinarizer : Binarizer // TypeDefIndex: 43075
{

	// Fields
	private static readonly byte[] EMPTY; // 0x0
	private byte[] luminances; // 0x18
	private readonly int[] buckets; // 0x20

	// Properties
	public override BitMatrix BlackMatrix { get; }

	// Methods

	// RVA: 0x8EE56DC Offset: 0x8EE56DC VA: 0x8EE56DC
	public void .ctor(LuminanceSource source) { }

	// RVA: 0x8EE5790 Offset: 0x8EE5790 VA: 0x8EE5790 Slot: 5
	public override BitArray getBlackRow(int y, BitArray row) { }

	// RVA: 0x8EE5E64 Offset: 0x8EE5E64 VA: 0x8EE5E64 Slot: 6
	public override BitMatrix get_BlackMatrix() { }

	// RVA: 0x8EE64AC Offset: 0x8EE64AC VA: 0x8EE64AC Slot: 7
	public override Binarizer createBinarizer(LuminanceSource source) { }

	// RVA: 0x8EE5B14 Offset: 0x8EE5B14 VA: 0x8EE5B14
	private void initArrays(int luminanceSize) { }

	// RVA: 0x8EE5D28 Offset: 0x8EE5D28 VA: 0x8EE5D28
	private static bool estimateBlackPoint(int[] buckets, out int blackPoint) { }

	// RVA: 0x8EE6510 Offset: 0x8EE6510 VA: 0x8EE6510
	private static void .cctor() { }
}
