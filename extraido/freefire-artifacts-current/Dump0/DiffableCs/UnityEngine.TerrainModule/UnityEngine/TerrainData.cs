// Dll : UnityEngine.TerrainModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/Terrain/Public/TerrainDataScriptingInterface.h")]
[NativeHeader("TerrainScriptingClasses.h")]
[UsedByNativeCode]
public sealed class TerrainData : Object // TypeDefIndex: 44447
{

	// Fields
	internal static readonly int k_MaximumResolution; // 0x0
	internal static readonly int k_MinimumDetailResolutionPerPatch; // 0x4
	internal static readonly int k_MaximumDetailResolutionPerPatch; // 0x8
	internal static readonly int k_MaximumDetailPatchCount; // 0xC
	internal static readonly int k_MinimumAlphamapResolution; // 0x10
	internal static readonly int k_MaximumAlphamapResolution; // 0x14
	internal static readonly int k_MinimumBaseMapResolution; // 0x18
	internal static readonly int k_MaximumBaseMapResolution; // 0x1C

	// Properties
	public Vector3 size { get; }
	internal Terrain[] users { get; }

	// Methods

	[ThreadSafe]
	[StaticAccessor("TerrainDataScriptingInterface")]
	// RVA: 0x8E2F8BC Offset: 0x8E2F8BC VA: 0x8E2F8BC
	private static int GetBoundaryValue(TerrainData.BoundaryValueType type) { }

	// RVA: 0x8E2F90C Offset: 0x8E2F90C VA: 0x8E2F90C
	public void .ctor() { }

	[FreeFunction("TerrainDataScriptingInterface::Create")]
	// RVA: 0x8E2FA08 Offset: 0x8E2FA08 VA: 0x8E2FA08
	private static void Internal_Create(TerrainData terrainData) { }

	[NativeName("GetHeightmap().GetSize")]
	// RVA: 0x8E2FA58 Offset: 0x8E2FA58 VA: 0x8E2FA58
	public Vector3 get_size() { }

	[NativeName("GetSplatDatabase().GetAlphamapResolution")]
	[RequiredByNativeCode]
	// RVA: 0x8E2FB20 Offset: 0x8E2FB20 VA: 0x8E2FB20
	internal float GetAlphamapResolutionInternal() { }

	// RVA: 0x8E2F430 Offset: 0x8E2F430 VA: 0x8E2F430
	internal Terrain[] get_users() { }

	// RVA: 0x8E2FB70 Offset: 0x8E2FB70 VA: 0x8E2FB70
	private static void .cctor() { }

	// RVA: 0x8E2FABC Offset: 0x8E2FABC VA: 0x8E2FABC
	private void get_size_Injected(out Vector3 ret) { }
}

// Dll : UnityEngine.TerrainModule.dll
// Namespace: 
private enum BoundaryValueType // TypeDefIndex: 44446
{

	// Fields
	public int value__; // 0x0
	public const TerrainData.BoundaryValueType MaxHeightmapRes = 0;
	public const TerrainData.BoundaryValueType MinDetailResPerPatch = 1;
	public const TerrainData.BoundaryValueType MaxDetailResPerPatch = 2;
	public const TerrainData.BoundaryValueType MaxDetailPatchCount = 3;
	public const TerrainData.BoundaryValueType MaxCoveragePerRes = 4;
	public const TerrainData.BoundaryValueType MinAlphamapRes = 5;
	public const TerrainData.BoundaryValueType MaxAlphamapRes = 6;
	public const TerrainData.BoundaryValueType MinBaseMapRes = 7;
	public const TerrainData.BoundaryValueType MaxBaseMapRes = 8;
}
