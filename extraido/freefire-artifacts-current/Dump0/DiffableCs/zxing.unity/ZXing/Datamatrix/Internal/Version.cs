// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Internal
public sealed class Version // TypeDefIndex: 43059
{

	// Fields
	private static readonly Version[] VERSIONS; // 0x0
	private readonly int versionNumber; // 0x10
	private readonly int symbolSizeRows; // 0x14
	private readonly int symbolSizeColumns; // 0x18
	private readonly int dataRegionSizeRows; // 0x1C
	private readonly int dataRegionSizeColumns; // 0x20
	private readonly Version.ECBlocks ecBlocks; // 0x28
	private readonly int totalCodewords; // 0x30

	// Methods

	// RVA: 0x8ED8908 Offset: 0x8ED8908 VA: 0x8ED8908
	internal void .ctor(int versionNumber, int symbolSizeRows, int symbolSizeColumns, int dataRegionSizeRows, int dataRegionSizeColumns, Version.ECBlocks ecBlocks) { }

	// RVA: 0x8ED89CC Offset: 0x8ED89CC VA: 0x8ED89CC
	public int getVersionNumber() { }

	// RVA: 0x8ED89D4 Offset: 0x8ED89D4 VA: 0x8ED89D4
	public int getSymbolSizeRows() { }

	// RVA: 0x8ED89DC Offset: 0x8ED89DC VA: 0x8ED89DC
	public int getSymbolSizeColumns() { }

	// RVA: 0x8ED89E4 Offset: 0x8ED89E4 VA: 0x8ED89E4
	public int getDataRegionSizeRows() { }

	// RVA: 0x8ED89EC Offset: 0x8ED89EC VA: 0x8ED89EC
	public int getDataRegionSizeColumns() { }

	// RVA: 0x8ED89F4 Offset: 0x8ED89F4 VA: 0x8ED89F4
	public int getTotalCodewords() { }

	// RVA: 0x8ED89FC Offset: 0x8ED89FC VA: 0x8ED89FC
	internal Version.ECBlocks getECBlocks() { }

	// RVA: 0x8ED4C74 Offset: 0x8ED4C74 VA: 0x8ED4C74
	public static Version getVersionForDimensions(int numRows, int numColumns) { }

	// RVA: 0x8ED8A04 Offset: 0x8ED8A04 VA: 0x8ED8A04 Slot: 3
	public override string ToString() { }

	// RVA: 0x8ED8A30 Offset: 0x8ED8A30 VA: 0x8ED8A30
	private static Version[] buildVersions() { }

	// RVA: 0x8EDB98C Offset: 0x8EDB98C VA: 0x8EDB98C
	private static void .cctor() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal sealed class ECBlocks // TypeDefIndex: 43057
{

	// Fields
	private readonly int ecCodewords; // 0x10
	private readonly Version.ECB[] _ecBlocksValue; // 0x18

	// Properties
	internal int ECCodewords { get; }
	internal Version.ECB[] ECBlocksValue { get; }

	// Methods

	// RVA: 0x8EDB810 Offset: 0x8EDB810 VA: 0x8EDB810
	internal void .ctor(int ecCodewords, Version.ECB ecBlocks) { }

	// RVA: 0x8EDB8BC Offset: 0x8EDB8BC VA: 0x8EDB8BC
	internal void .ctor(int ecCodewords, Version.ECB ecBlocks1, Version.ECB ecBlocks2) { }

	// RVA: 0x8EDB9E0 Offset: 0x8EDB9E0 VA: 0x8EDB9E0
	internal int get_ECCodewords() { }

	// RVA: 0x8EDB9E8 Offset: 0x8EDB9E8 VA: 0x8EDB9E8
	internal Version.ECB[] get_ECBlocksValue() { }
}

// Dll : zxing.unity.dll
// Namespace: 
internal sealed class ECB // TypeDefIndex: 43058
{

	// Fields
	private readonly int count; // 0x10
	private readonly int dataCodewords; // 0x14

	// Properties
	internal int Count { get; }
	internal int DataCodewords { get; }

	// Methods

	// RVA: 0x8EDB7D8 Offset: 0x8EDB7D8 VA: 0x8EDB7D8
	internal void .ctor(int count, int dataCodewords) { }

	// RVA: 0x8EDB9F0 Offset: 0x8EDB9F0 VA: 0x8EDB9F0
	internal int get_Count() { }

	// RVA: 0x8EDB9F8 Offset: 0x8EDB9F8 VA: 0x8EDB9F8
	internal int get_DataCodewords() { }
}
