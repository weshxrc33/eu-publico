// Dll : UnityEngine.TerrainModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Runtime/Interfaces/ITerrainManager.h")]
[NativeHeader("TerrainScriptingClasses.h")]
[StaticAccessor("GetITerrainManager()")]
[NativeHeader(<HasExplicitThis>k__BackingField = , mDeIceWallInside = , )]
public sealed class Terrain : Behaviour // TypeDefIndex: 44442
{

	// Properties
	public TerrainData terrainData { get; }
	public bool allowAutoConnect { get; }
	public int groupingID { get; }
	[NativeProperty("ActiveTerrainsScriptingArray")]
	public static Terrain[] activeTerrains { get; }

	// Methods

	// RVA: 0x8E2F16C Offset: 0x8E2F16C VA: 0x8E2F16C
	public TerrainData get_terrainData() { }

	// RVA: 0x8E2F1BC Offset: 0x8E2F1BC VA: 0x8E2F1BC
	public bool get_allowAutoConnect() { }

	// RVA: 0x8E2F20C Offset: 0x8E2F20C VA: 0x8E2F20C
	public int get_groupingID() { }

	// RVA: 0x8E2F25C Offset: 0x8E2F25C VA: 0x8E2F25C
	public void SetNeighbors(Terrain left, Terrain top, Terrain right, Terrain bottom) { }

	// RVA: 0x8E2F2E4 Offset: 0x8E2F2E4 VA: 0x8E2F2E4
	public static Terrain[] get_activeTerrains() { }

	// RVA: 0x8E2F324 Offset: 0x8E2F324 VA: 0x8E2F324
	public void .ctor() { }
}
