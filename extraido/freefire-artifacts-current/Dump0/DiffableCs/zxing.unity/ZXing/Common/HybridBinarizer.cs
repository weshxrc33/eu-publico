// Dll : zxing.unity.dll
// Namespace: ZXing.Common
public sealed class HybridBinarizer : GlobalHistogramBinarizer // TypeDefIndex: 43077
{

	// Fields
	private BitMatrix matrix; // 0x28

	// Properties
	public override BitMatrix BlackMatrix { get; }

	// Methods

	// RVA: 0x8EE66F8 Offset: 0x8EE66F8 VA: 0x8EE66F8 Slot: 6
	public override BitMatrix get_BlackMatrix() { }

	// RVA: 0x8EE68A8 Offset: 0x8EE68A8 VA: 0x8EE68A8
	public void .ctor(LuminanceSource source) { }

	// RVA: 0x8EE6934 Offset: 0x8EE6934 VA: 0x8EE6934 Slot: 7
	public override Binarizer createBinarizer(LuminanceSource source) { }

	// RVA: 0x8EE671C Offset: 0x8EE671C VA: 0x8EE671C
	private void binarizeEntireImage() { }

	// RVA: 0x8EE6E6C Offset: 0x8EE6E6C VA: 0x8EE6E6C
	private static void calculateThresholdForBlock(byte[] luminances, int subWidth, int subHeight, int width, int height, int[][] blackPoints, BitMatrix matrix) { }

	// RVA: 0x8EE7578 Offset: 0x8EE7578 VA: 0x8EE7578
	private static int cap(int value, int max) { }

	// RVA: 0x8EE7590 Offset: 0x8EE7590 VA: 0x8EE7590
	private static void thresholdBlock(byte[] luminances, int xoffset, int yoffset, int threshold, int stride, BitMatrix matrix) { }

	// RVA: 0x8EE69D4 Offset: 0x8EE69D4 VA: 0x8EE69D4
	private static int[][] calculateBlackPoints(byte[] luminances, int subWidth, int subHeight, int width, int height) { }
}
