// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelObjectManager // TypeDefIndex: 33452
{

	// Fields
	private readonly OCFCHPGPLOO m_OwnerGame; // 0x10
	private readonly UGCEntityDataStore m_DS; // 0x18
	private readonly IUGCModuleArchTypeMgr m_ArchTypeManager; // 0x20
	private HashSet<uint> loadingRes; // 0x28
	private readonly UGCLevelObjectLoadRequests m_loadRequests; // 0x30
	private bool m_destroyed; // 0x38

	// Methods

	// RVA: 0x5958A60 Offset: 0x5958A60 VA: 0x5958A60
	public void .ctor(OCFCHPGPLOO game, UGCEntityDataStore ds) { }

	// RVA: 0x5958D08 Offset: 0x5958D08 VA: 0x5958D08
	private void RemoveUnloadedPendingEntity(string entityID) { }

	// RVA: 0x5958E88 Offset: 0x5958E88 VA: 0x5958E88
	public void OnDestroy() { }

	// RVA: 0x59591A0 Offset: 0x59591A0 VA: 0x59591A0
	public void AddLoadTicket(uint ticket) { }

	// RVA: 0x5959248 Offset: 0x5959248 VA: 0x5959248
	public void RemoveLoadTicket(uint ticket) { }

	// RVA: 0x5958FC0 Offset: 0x5958FC0 VA: 0x5958FC0
	private void CancelAllResLoad() { }

	// RVA: 0x59592F0 Offset: 0x59592F0 VA: 0x59592F0
	public void CreateUGCLevelObject(string ugcEntityID, string archTypeID, SceneEditPrefabConfigData csvConfig, EJFKEKKNFBP sublevel, bool canCombineMesh, GameObject obj) { }

	// RVA: 0x5959EF0 Offset: 0x5959EF0 VA: 0x5959EF0
	private BaseLevelObject AddExtraScript(GameObject obj, string archTypeID, uint itemID) { }

	// RVA: 0x5959DB8 Offset: 0x5959DB8 VA: 0x5959DB8
	private void AddAOShadow(GameObject obj, ResourceID ShadowResID, ResourceID AOFieldsResID) { }

	// RVA: 0x595AA38 Offset: 0x595AA38 VA: 0x595AA38
	private uint GetIDFromUGCEntityID(string typename, string entityID) { }

	// RVA: 0x595AB08 Offset: 0x595AB08 VA: 0x595AB08
	private void CreateLevelObjectFromUGCLogicEntity(string archTypeID, string ugcEntityID) { }

	// RVA: 0x595C068 Offset: 0x595C068 VA: 0x595C068
	private void RemoveLevelObjectFromUGCLogicEntity(string archTypeID, string ugcEntityID) { }

	// RVA: 0x595B680 Offset: 0x595B680 VA: 0x595B680
	private void HandleAddLevelMorphObject(string archTypeID, string ugcEntityID) { }

	// RVA: 0x595BC58 Offset: 0x595BC58 VA: 0x595BC58
	private GameObject CreateEmptyGameObject(string ugcEntityID) { }

	[CompilerGenerated]
	// RVA: 0x595C30C Offset: 0x595C30C VA: 0x595C30C
	private void <.ctor>b__6_0(uint ticket) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 33451
{

	// Fields
	public UGCLevelObjectManager <>4__this; // 0x10
	public string ugcEntityID; // 0x18
	public Transform parent; // 0x20
	public Vector3 pos; // 0x28
	public Quaternion rot; // 0x34
	public Vector3 scale; // 0x44
	public string archTypeID; // 0x50
	public SceneEditPrefabConfigData csvConfig; // 0x58
	public UGCLevelObjectLoadRequests.Request request; // 0x60
	public EJFKEKKNFBP subLevel; // 0x68
	public UGCRuntime runtime; // 0x70

	// Methods

	// RVA: 0x595B678 Offset: 0x595B678 VA: 0x595B678
	public void .ctor() { }

	// RVA: 0x595C384 Offset: 0x595C384 VA: 0x595C384
	internal void <CreateLevelObjectFromUGCLogicEntity>b__0(uint tid, bool ret, Object modelRes) { }
}
