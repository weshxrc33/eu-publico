// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Encoder
public class SymbolInfo // TypeDefIndex: 43048
{

	// Fields
	internal static readonly SymbolInfo[] PROD_SYMBOLS; // 0x0
	private static SymbolInfo[] symbols; // 0x8
	private readonly bool rectangular; // 0x10
	internal readonly int dataCapacity; // 0x14
	internal readonly int errorCodewords; // 0x18
	public readonly int matrixWidth; // 0x1C
	public readonly int matrixHeight; // 0x20
	private readonly int dataRegions; // 0x24
	private readonly int rsBlockData; // 0x28
	private readonly int rsBlockError; // 0x2C

	// Methods

	// RVA: 0x8ED2A1C Offset: 0x8ED2A1C VA: 0x8ED2A1C
	public void .ctor(bool rectangular, int dataCapacity, int errorCodewords, int matrixWidth, int matrixHeight, int dataRegions) { }

	// RVA: 0x8ED2A84 Offset: 0x8ED2A84 VA: 0x8ED2A84
	internal void .ctor(bool rectangular, int dataCapacity, int errorCodewords, int matrixWidth, int matrixHeight, int dataRegions, int rsBlockData, int rsBlockError) { }

	// RVA: 0x8ED2AFC Offset: 0x8ED2AFC VA: 0x8ED2AFC
	public static SymbolInfo lookup(int dataCodewords, SymbolShapeHint shape, Dimension minSize, Dimension maxSize, bool fail) { }

	// RVA: 0x8ED2FB0 Offset: 0x8ED2FB0 VA: 0x8ED2FB0
	private int getHorizontalDataRegions() { }

	// RVA: 0x8ED3050 Offset: 0x8ED3050 VA: 0x8ED3050
	private int getVerticalDataRegions() { }

	// RVA: 0x8ED30F4 Offset: 0x8ED30F4 VA: 0x8ED30F4
	public int getSymbolDataWidth() { }

	// RVA: 0x8ED311C Offset: 0x8ED311C VA: 0x8ED311C
	public int getSymbolDataHeight() { }

	// RVA: 0x8ED2F48 Offset: 0x8ED2F48 VA: 0x8ED2F48
	public int getSymbolWidth() { }

	// RVA: 0x8ED2F7C Offset: 0x8ED2F7C VA: 0x8ED2F7C
	public int getSymbolHeight() { }

	// RVA: 0x8ED3144 Offset: 0x8ED3144 VA: 0x8ED3144 Slot: 4
	public virtual int getInterleavedBlockCount() { }

	// RVA: 0x8ED3154 Offset: 0x8ED3154 VA: 0x8ED3154 Slot: 5
	public virtual int getDataLengthForInterleavedBlock(int index) { }

	// RVA: 0x8ED315C Offset: 0x8ED315C VA: 0x8ED315C
	public int getErrorLengthForInterleavedBlock(int index) { }

	// RVA: 0x8ED3164 Offset: 0x8ED3164 VA: 0x8ED3164 Slot: 3
	public override string ToString() { }

	// RVA: 0x8ED33F4 Offset: 0x8ED33F4 VA: 0x8ED33F4
	private static void .cctor() { }
}
