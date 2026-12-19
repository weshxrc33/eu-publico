// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCEntityExportDataCache // TypeDefIndex: 38370
{

	// Fields
	private Dictionary<string, HDDHALKMFOB> m_EntityDataCache; // 0x10
	private Dictionary<string, List<HDDHALKMFOB>> m_EntityDataCacheByArchType; // 0x18
	private Dictionary<string, CHEIBHNDLNB> m_PrefabDataCache; // 0x20
	private Dictionary<string, GGGDEMFCMBD> m_PrefabEntityData; // 0x28
	private UGCRuntime ugcRuntime; // 0x30

	// Methods

	// RVA: 0x6F8FCE4 Offset: 0x6F8FCE4 VA: 0x6F8FCE4
	public void .ctor(UGCRuntime runtime) { }

	// RVA: 0x6F8FE80 Offset: 0x6F8FE80 VA: 0x6F8FE80
	public bool LoadRuntimeData(KLKGABNDALD gameData) { }

	// RVA: 0x6F900E8 Offset: 0x6F900E8 VA: 0x6F900E8
	public void UpdateEntityDataCache(List<HDDHALKMFOB> allLogicEntityData) { }

	// RVA: 0x6F90570 Offset: 0x6F90570 VA: 0x6F90570
	public bool UnloadRuntimeData() { }

	// RVA: 0x6F90610 Offset: 0x6F90610 VA: 0x6F90610
	public CHEIBHNDLNB GetPrefabDataByID(string prefabID) { }

	// RVA: 0x6F906FC Offset: 0x6F906FC VA: 0x6F906FC
	public HDDHALKMFOB GetEntityExportDataByEntityID(string entityID) { }

	// RVA: 0x6F907E8 Offset: 0x6F907E8 VA: 0x6F907E8
	public List<HDDHALKMFOB> FindEntityDataIncludeBaseByTypeFromCache(string archTypeID) { }

	// RVA: 0x6F90BC4 Offset: 0x6F90BC4 VA: 0x6F90BC4
	public UGCVarValueDataV2 GetEntityExportRepItemByEntityID(IUGCTypeMap typeMapper, string entityID, long propID) { }
}
