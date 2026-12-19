// Dll : Assembly-CSharp.dll
// Namespace: DecalAtlas
public static class DecalUtility // TypeDefIndex: 967
{

	// Fields
	public static int maxDecalsInCell; // 0x0
	private static int _arraySize; // 0x4
	private static object[] _array2D; // 0x8
	private static byte _fillInNum; // 0x10
	public static readonly Dictionary<int, GranularityDatum> DefaultGranularityData; // 0x18
	public static readonly Dictionary<int, string> GranumlaritySuffix; // 0x20

	// Methods

	// RVA: 0x16C30A4 Offset: 0x16C30A4 VA: 0x16C30A4
	private static void SetSize(int size) { }

	// RVA: 0x16C0B4C Offset: 0x16C0B4C VA: 0x16C0B4C
	public static void Init(int size) { }

	// RVA: 0x16C31D0 Offset: 0x16C31D0 VA: 0x16C31D0
	private static void CalculateLineCells(Vector2 p0, Vector2 p1, int step) { }

	// RVA: 0x16C2334 Offset: 0x16C2334 VA: 0x16C2334
	public static object[] CalculateCellVisiblity(List<Vector2> points, Vector2Int Offset, int gridSize, int xSize, int zSize) { }

	// RVA: 0x16C3730 Offset: 0x16C3730 VA: 0x16C3730
	private static void FillInside(int xSize, int zSize) { }

	// RVA: 0x16C3A44 Offset: 0x16C3A44 VA: 0x16C3A44
	private static void .cctor() { }
}
