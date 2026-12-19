// Dll : Assembly-CSharp.dll
// Namespace: COW.CustomPVS
public class PVSIndexer // TypeDefIndex: 32175
{

	// Fields
	private Bounds m_MapBounds; // 0x10
	private Vector3Int m_TileCount; // 0x28
	private Vector3Int m_PortalCount; // 0x34
	private Vector3 m_TileSize; // 0x40
	private Vector3 m_PortalSize; // 0x4C
	private Vector3 m_InverseTileSize; // 0x58
	private Vector3 m_InversePortalSize; // 0x64
	private int m_TotalTileCount; // 0x70
	private int m_TotalPortalCount; // 0x74
	private int m_PortalHeightY; // 0x78
	private List<short> m_PortalGroundHeights; // 0x80
	private Dictionary<int, Bounds> m_CustomTileBounds; // 0x88
	private List<KeyValuePair<Bounds, List<int>>> m_CustomTileGroups; // 0x90
	private bool m_UseCustomTile; // 0x98

	// Methods

	// RVA: 0x5542274 Offset: 0x5542274 VA: 0x5542274
	public void Clear() { }

	// RVA: 0x55422D0 Offset: 0x55422D0 VA: 0x55422D0
	public void InitMap(Bounds mapBounds, Vector3Int tileCount) { }

	// RVA: 0x55423D0 Offset: 0x55423D0 VA: 0x55423D0
	public void InitTile(int tileIndex, Vector3Int portalCount, int portalHeightY, List<short> portalGroundHeights) { }

	// RVA: 0x55425AC Offset: 0x55425AC VA: 0x55425AC
	public void InitCustomTileConfig(List<KeyValuePair<Bounds, List<int>>> tileGroups, Dictionary<int, Bounds> tileBounds) { }

	// RVA: 0x5542950 Offset: 0x5542950 VA: 0x5542950
	private int InternalIndex1D(Vector3Int count, Vector3Int index3D) { }

	// RVA: 0x55429F4 Offset: 0x55429F4 VA: 0x55429F4
	private Vector3Int InternalIndex3D(Vector3 position, Vector3 min, Vector3 inverseSize) { }

	// RVA: 0x5542BCC Offset: 0x5542BCC VA: 0x5542BCC
	public bool IsInMap(Vector3 position) { }

	// RVA: 0x5542C6C Offset: 0x5542C6C VA: 0x5542C6C
	public bool GetTileIndex(Vector3 position, out int tileIndex) { }

	// RVA: 0x5543134 Offset: 0x5543134 VA: 0x5543134
	public bool GetPortalAndOffsetIndex(Vector3 position, int tileIndex, out int portalIndex) { }

	// RVA: 0x55434CC Offset: 0x55434CC VA: 0x55434CC
	public void .ctor() { }
}
