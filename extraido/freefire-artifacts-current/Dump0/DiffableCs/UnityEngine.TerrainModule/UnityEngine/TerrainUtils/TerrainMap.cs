// Dll : UnityEngine.TerrainModule.dll
// Namespace: UnityEngine.TerrainUtils
public class TerrainMap // TypeDefIndex: 44451
{

	// Fields
	private Vector3 m_patchSize; // 0x10
	private TerrainMapStatusCode m_errorCode; // 0x1C
	private Dictionary<TerrainTileCoord, Terrain> m_terrainTiles; // 0x20

	// Properties
	public Dictionary<TerrainTileCoord, Terrain> terrainTiles { get; }

	// Methods

	// RVA: 0x8E2FD44 Offset: 0x8E2FD44 VA: 0x8E2FD44
	public Terrain GetTerrain(int tileX, int tileZ) { }

	// RVA: 0x8E2FDC8 Offset: 0x8E2FDC8 VA: 0x8E2FDC8
	public static TerrainMap CreateFromPlacement(Terrain originTerrain, Predicate<Terrain> filter, bool fullValidation = true) { }

	// RVA: 0x8E3014C Offset: 0x8E3014C VA: 0x8E3014C
	public static TerrainMap CreateFromPlacement(Vector2 gridOrigin, Vector2 gridSize, Predicate<Terrain> filter, bool fullValidation = true) { }

	// RVA: 0x8E30970 Offset: 0x8E30970 VA: 0x8E30970
	public Dictionary<TerrainTileCoord, Terrain> get_terrainTiles() { }

	// RVA: 0x8E305DC Offset: 0x8E305DC VA: 0x8E305DC
	public void .ctor() { }

	// RVA: 0x8E30978 Offset: 0x8E30978 VA: 0x8E30978
	private void AddTerrainInternal(int x, int z, Terrain terrain) { }

	// RVA: 0x8E3066C Offset: 0x8E3066C VA: 0x8E3066C
	private bool TryToAddTerrain(int tileX, int tileZ, Terrain terrain) { }

	// RVA: 0x8E30B5C Offset: 0x8E30B5C VA: 0x8E30B5C
	private void ValidateTerrain(int tileX, int tileZ) { }

	// RVA: 0x8E3081C Offset: 0x8E3081C VA: 0x8E3081C
	private TerrainMapStatusCode Validate() { }
}

// Dll : UnityEngine.TerrainModule.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 44450
{

	// Fields
	public int groupID; // 0x10

	// Methods

	// RVA: 0x8E30144 Offset: 0x8E30144 VA: 0x8E30144
	public void .ctor() { }

	// RVA: 0x8E315C0 Offset: 0x8E315C0 VA: 0x8E315C0
	internal bool <CreateFromPlacement>b__0(Terrain x) { }
}
