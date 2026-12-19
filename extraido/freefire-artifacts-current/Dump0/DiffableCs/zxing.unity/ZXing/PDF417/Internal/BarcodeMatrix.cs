// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
internal sealed class BarcodeMatrix // TypeDefIndex: 42945
{

	// Fields
	private readonly BarcodeRow[] matrix; // 0x10
	private int currentRow; // 0x18
	private readonly int height; // 0x1C
	private readonly int width; // 0x20

	// Methods

	// RVA: 0x8E820C4 Offset: 0x8E820C4 VA: 0x8E820C4
	internal void .ctor(int height, int width, bool compact) { }

	// RVA: 0x8E822EC Offset: 0x8E822EC VA: 0x8E822EC
	internal void startRow() { }

	// RVA: 0x8E822FC Offset: 0x8E822FC VA: 0x8E822FC
	internal BarcodeRow getCurrentRow() { }

	// RVA: 0x8E82334 Offset: 0x8E82334 VA: 0x8E82334
	internal sbyte[][] getScaledMatrix(int xScale, int yScale) { }
}
