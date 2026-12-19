// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class RegionMaskQuery // TypeDefIndex: 38965
{

	// Fields
	private RegionMaskData m_data; // 0x10
	private bool m_isLoaded; // 0x18
	private float m_mapStartX; // 0x1C
	private float m_mapStartZ; // 0x20
	private float m_mapWidth; // 0x24
	private float m_mapHeight; // 0x28
	private int m_resolution; // 0x2C
	private float m_invMapWidth; // 0x30
	private float m_invMapHeight; // 0x34
	private byte[] m_typemask; // 0x38
	private uint[] m_internalChildStart; // 0x40
	private uint[] m_leafChildStart; // 0x48
	private byte[] m_leafRegionID; // 0x50
	private bool m_rootIsLeaf; // 0x58
	private const int MAX_REGION_COUNT = 17;
	private Vector3[] m_regionCenters; // 0x60
	private bool[] m_regionExists; // 0x68
	private static readonly int[] s_popCount4; // 0x0

	// Properties
	public bool IsLoaded { get; }
	public RegionMaskData Data { get; }

	// Methods

	// RVA: 0x719C428 Offset: 0x719C428 VA: 0x719C428
	public bool get_IsLoaded() { }

	// RVA: 0x719C430 Offset: 0x719C430 VA: 0x719C430
	public RegionMaskData get_Data() { }

	// RVA: 0x719C438 Offset: 0x719C438 VA: 0x719C438
	public void .ctor() { }

	// RVA: 0x719C460 Offset: 0x719C460 VA: 0x719C460
	public bool Initialize(RegionMaskData data) { }

	// RVA: 0x719CB34 Offset: 0x719CB34 VA: 0x719CB34
	public bool LoadFromBytes(byte[] bytes) { }

	// RVA: 0x719CBC8 Offset: 0x719CBC8 VA: 0x719CBC8
	public bool LoadFromFile(string filePath) { }

	// RVA: 0x719CD50 Offset: 0x719CD50 VA: 0x719CD50
	public bool LoadFromTextAsset(TextAsset textAsset) { }

	// RVA: 0x719CEB0 Offset: 0x719CEB0 VA: 0x719CEB0
	public byte GetRegionID(float worldX, float worldZ) { }

	// RVA: 0x719D22C Offset: 0x719D22C VA: 0x719D22C
	public byte GetRegionID(Vector3 worldPos) { }

	// RVA: 0x719D2D8 Offset: 0x719D2D8 VA: 0x719D2D8
	public Vector3 GetNearestPosition(Vector3 pos, byte regionID) { }

	// RVA: 0x719D504 Offset: 0x719D504 VA: 0x719D504
	public bool IsInRegion(float worldX, float worldZ, byte regionID) { }

	// RVA: 0x719C5F4 Offset: 0x719C5F4 VA: 0x719C5F4
	private void ComputeRegionCenters() { }

	// RVA: 0x719DB74 Offset: 0x719DB74 VA: 0x719DB74
	private void CollectLeafAreas(bool isLeaf, int nodeIndex, int ox, int oz, int size, float[] sumX, float[] sumZ, float[] totalArea) { }

	// RVA: 0x719D5E4 Offset: 0x719D5E4 VA: 0x719D5E4
	private void FindNearestPosition(bool isLeaf, int nodeIndex, int ox, int oz, int size, int regionID, Vector3 pos, ref Vector3 nearestPosition, ref float nearestSqrDistance) { }

	// RVA: 0x719CF5C Offset: 0x719CF5C VA: 0x719CF5C
	private byte TraverseQuadTree(int x, int z) { }

	// RVA: 0x719E0D4 Offset: 0x719E0D4 VA: 0x719E0D4
	private static int PopCount4(byte nibble) { }

	// RVA: 0x719E178 Offset: 0x719E178 VA: 0x719E178
	public Color32 GetRegionColor(byte regionID) { }

	// RVA: 0x719E214 Offset: 0x719E214 VA: 0x719E214
	public void Clear() { }

	// RVA: 0x719E260 Offset: 0x719E260 VA: 0x719E260
	public string GetMemoryStats() { }

	// RVA: 0x719E5CC Offset: 0x719E5CC VA: 0x719E5CC
	private static void .cctor() { }
}
