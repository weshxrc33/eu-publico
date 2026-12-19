// Dll : zxing.unity.dll
// Namespace: ZXing.Datamatrix.Internal
internal sealed class BitMatrixParser // TypeDefIndex: 43052
{

	// Fields
	private readonly BitMatrix mappingBitMatrix; // 0x10
	private readonly BitMatrix readMappingMatrix; // 0x18
	private readonly Version version; // 0x20

	// Properties
	public Version Version { get; }

	// Methods

	// RVA: 0x8ED46E8 Offset: 0x8ED46E8 VA: 0x8ED46E8
	internal void .ctor(BitMatrix bitMatrix) { }

	// RVA: 0x8ED4C6C Offset: 0x8ED4C6C VA: 0x8ED4C6C
	public Version get_Version() { }

	// RVA: 0x8ED47E8 Offset: 0x8ED47E8 VA: 0x8ED47E8
	internal static Version readVersion(BitMatrix bitMatrix) { }

	// RVA: 0x8ED4D44 Offset: 0x8ED4D44 VA: 0x8ED4D44
	internal byte[] readCodewords() { }

	// RVA: 0x8ED57B8 Offset: 0x8ED57B8 VA: 0x8ED57B8
	private bool readModule(int row, int column, int numRows, int numColumns) { }

	// RVA: 0x8ED5668 Offset: 0x8ED5668 VA: 0x8ED5668
	private int readUtah(int row, int column, int numRows, int numColumns) { }

	// RVA: 0x8ED5138 Offset: 0x8ED5138 VA: 0x8ED5138
	private int readCorner1(int numRows, int numColumns) { }

	// RVA: 0x8ED5270 Offset: 0x8ED5270 VA: 0x8ED5270
	private int readCorner2(int numRows, int numColumns) { }

	// RVA: 0x8ED53A4 Offset: 0x8ED53A4 VA: 0x8ED53A4
	private int readCorner3(int numRows, int numColumns) { }

	// RVA: 0x8ED54EC Offset: 0x8ED54EC VA: 0x8ED54EC
	private int readCorner4(int numRows, int numColumns) { }

	// RVA: 0x8ED4908 Offset: 0x8ED4908 VA: 0x8ED4908
	private BitMatrix extractDataRegion(BitMatrix bitMatrix) { }
}
