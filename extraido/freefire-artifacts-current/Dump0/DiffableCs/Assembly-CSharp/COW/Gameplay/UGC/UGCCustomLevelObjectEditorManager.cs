// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCCustomLevelObjectEditorManager : SingletonModule<UGCCustomLevelObjectEditorManager> // TypeDefIndex: 32919
{

	// Fields
	public static uint CUSTOMLEVELOBJECT_ITEMID; // 0x0
	private Dictionary<uint, SceneEditPrefabConfigDataForCustomLevelObject> m_CustomLevelObjectCompatibleConfigData; // 0x18
	private Dictionary<uint, WorkShopCustomLevelObjectResourceContentConfigData> m_CustomLevelObjectCompatibleResourceContentData; // 0x20
	private Dictionary<uint, UGCCustomLevelObjectConfigData> m_DynamicCustomLevelObjectConfigsByPrefabId; // 0x28
	private Dictionary<string, uint> m_DynamicPrefabUUIDToPrefabId; // 0x30
	private Dictionary<string, UGCCustomLevelObjectEditorPackageInfo> m_CustomLevelObjectPackageInfos; // 0x38
	private Dictionary<string, UGCCustomLevelObjectEditorPackageInfo> m_DynamicCustomLevelObjectPackageInfos; // 0x40
	private Dictionary<string, UGCCustomLevelObjectEditorInfo> m_CustomLevelObjectInfos; // 0x48
	private uint m_CustomLevelObjectIdCounter; // 0x50

	// Properties
	public Dictionary<uint, SceneEditPrefabConfigDataForCustomLevelObject> CustomLevelObjectCompatibleConfigData { get; }
	public Dictionary<string, uint> DynamicPrefabUUIDToPrefabId { get; }

	// Methods

	// RVA: 0x57A5E78 Offset: 0x57A5E78 VA: 0x57A5E78
	public Dictionary<uint, SceneEditPrefabConfigDataForCustomLevelObject> get_CustomLevelObjectCompatibleConfigData() { }

	// RVA: 0x57A5ED8 Offset: 0x57A5ED8 VA: 0x57A5ED8
	public Dictionary<string, uint> get_DynamicPrefabUUIDToPrefabId() { }

	// RVA: 0x57A5F38 Offset: 0x57A5F38 VA: 0x57A5F38 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x57A6414 Offset: 0x57A6414 VA: 0x57A6414 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x57A6474 Offset: 0x57A6474 VA: 0x57A6474
	public void Clear() { }

	// RVA: 0x57A66A4 Offset: 0x57A66A4 VA: 0x57A66A4
	public UGCCustomLevelObjectConfigData GetConfigByPrefabId(uint prefabId) { }

	// RVA: 0x57A6840 Offset: 0x57A6840 VA: 0x57A6840
	public bool BuildLevelObjectInfo(string prefabUUID, UGCCustomLevelObjectEditorPackageInfo packageInfo, out UGCCustomLevelObjectEditorInfo levelObjectInfo) { }

	// RVA: 0x57A6D68 Offset: 0x57A6D68 VA: 0x57A6D68
	public UGCCustomLevelObjectEditorInfo GetLevelObjectInfoByItemId(uint itemId) { }

	// RVA: 0x57A6FAC Offset: 0x57A6FAC VA: 0x57A6FAC
	public UGCCustomLevelObjectEditorInfo GetLevelObjectInfo(string bytesId) { }

	// RVA: 0x57A6118 Offset: 0x57A6118 VA: 0x57A6118
	public bool RegisterAllBuildInPackageInfo() { }

	// RVA: 0x57A7200 Offset: 0x57A7200 VA: 0x57A7200
	public bool LoadAllExistedPackageInfo() { }

	// RVA: 0x57A7574 Offset: 0x57A7574 VA: 0x57A7574
	public bool LoadBuildInCustomTypeMap() { }

	// RVA: 0x57A7844 Offset: 0x57A7844 VA: 0x57A7844
	public void LoadDescription() { }

	// RVA: 0x57A7A38 Offset: 0x57A7A38 VA: 0x57A7A38
	public void RegisterDynamicPackageInfo(UGCResourceShopMetaData metaData) { }

	// RVA: 0x57A7108 Offset: 0x57A7108 VA: 0x57A7108
	public void RegisterPackageInfo(string packageId, UGCCustomLevelObjectEditorPackageInfo packageInfo, bool isDynamic) { }

	// RVA: 0x57A7C84 Offset: 0x57A7C84 VA: 0x57A7C84
	public Dictionary<string, UGCCustomLevelObjectEditorPackageInfo> GetAllPackageInfo() { }

	// RVA: 0x57A7CDC Offset: 0x57A7CDC VA: 0x57A7CDC
	public UGCCustomLevelObjectEditorPackageInfo GetPackageInfo(string packageId) { }

	// RVA: 0x57A7DB8 Offset: 0x57A7DB8 VA: 0x57A7DB8
	public UGCCustomLevelObjectEditorPackageInfo GetPackageInfoByItemId(uint itemId) { }

	// RVA: 0x57A7F20 Offset: 0x57A7F20 VA: 0x57A7F20
	public void LoadExistedCustomResources() { }

	// RVA: 0x57A8494 Offset: 0x57A8494 VA: 0x57A8494
	public bool BuildResourceContentConfigData(UGCCustomLevelObjectConfigData configData, EUGCAssetProviderType type) { }

	// RVA: 0x57A8758 Offset: 0x57A8758 VA: 0x57A8758
	public UGCCustomLevelObjectConfigData BuildDynamicCustomLevelObjectConfigData(UGCCustomLevelObjectEditorPackageInfo packageInfo, UGCCustomLevelObjectEditorSetting.PrefabData settingPrefabData) { }

	// RVA: 0x57A8A9C Offset: 0x57A8A9C VA: 0x57A8A9C
	public WorkShopCustomLevelObjectResourceContentConfigData GetPrefabResourceContentConfigData(uint prefabId) { }

	// RVA: 0x57A8BE4 Offset: 0x57A8BE4 VA: 0x57A8BE4
	public bool BuildDynamicPrefabConfigData(string prefabUUID, uint customPrefabId, UGCResourceShopMetaData metaData) { }

	// RVA: 0x57A96C0 Offset: 0x57A96C0 VA: 0x57A96C0
	public bool BuildPrefabConfigData(string prefabUUID, uint customPrefabId, string packageId) { }

	// RVA: 0x57A8F64 Offset: 0x57A8F64 VA: 0x57A8F64
	private bool BuildPrefabConfigDataInternal(SceneEditPrefabConfigDataForCustomLevelObject configData, string prefabUUID, string packageId) { }

	// RVA: 0x57A6E6C Offset: 0x57A6E6C VA: 0x57A6E6C
	public SceneEditPrefabConfigDataForCustomLevelObject GetPrefabConfigData(uint prefabId) { }

	// RVA: 0x57A99BC Offset: 0x57A99BC VA: 0x57A99BC
	public SceneEditPrefabConfigDataForCustomLevelObject GetPrefabConfigDataByUUID(string prefabUUID, string shopResourceID = "", string shopResourceVersion = "") { }

	// RVA: 0x57A9D98 Offset: 0x57A9D98 VA: 0x57A9D98
	public bool GetPrefabConfigDataByEntityType(string entityType, ref List<uint> prefabIds) { }

	// RVA: 0x57AA118 Offset: 0x57AA118 VA: 0x57AA118
	public bool MergeGameDataWithCustomLevelObjectData(KLKGABNDALD sourceGameData, KDFKENAAPJP sourceResourceData) { }

	// RVA: 0x57AA9E8 Offset: 0x57AA9E8 VA: 0x57AA9E8
	public bool MergeEntityDataWithPrefab(HDDHALKMFOB source, OJHNAENLBIO sourceEditorData) { }

	// RVA: 0x57AAB9C Offset: 0x57AAB9C VA: 0x57AAB9C
	public bool InitAttributes() { }

	// RVA: 0x57AAF68 Offset: 0x57AAF68 VA: 0x57AAF68
	public bool ReloadPackageInfo(UGCCustomLevelObjectEditorPackageInfo packageInfo) { }

	// RVA: 0x57AB2D4 Offset: 0x57AB2D4 VA: 0x57AB2D4
	public bool LoadReferencedShopPackageData(UGCResInfo resInfo) { }

	// RVA: 0x57AB7C4 Offset: 0x57AB7C4 VA: 0x57AB7C4
	public bool LoadShopPackageData(UGCResourceShopMetaData metaData) { }

	// RVA: 0x57ABD18 Offset: 0x57ABD18 VA: 0x57ABD18
	public bool ReloadCustomObjPackageInfoIfNeeded(UGCCustomLevelObjectEditorPackageInfo packageInfo) { }

	// RVA: 0x57ABDB0 Offset: 0x57ABDB0 VA: 0x57ABDB0
	public string GetEntityTypeByItemId(uint itemId) { }

	// RVA: 0x57A8A2C Offset: 0x57A8A2C VA: 0x57A8A2C
	public uint GenerateCustomLevelObjectId() { }

	// RVA: 0x57ABED8 Offset: 0x57ABED8 VA: 0x57ABED8
	public void RemoveSimulationDataFromItemPrefabDic(UGCCustomLevelObjectEditorPackageInfo packageInfo) { }

	// RVA: 0x57AC06C Offset: 0x57AC06C VA: 0x57AC06C
	public UGCCustomLevelObjectEditorPackageInfo GetNewestPackageInfoByShopResourceID(string shopResourceID) { }

	// RVA: 0x57AC300 Offset: 0x57AC300 VA: 0x57AC300
	public void .ctor() { }

	// RVA: 0x57AC558 Offset: 0x57AC558 VA: 0x57AC558
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32918
{

	// Fields
	public static readonly UGCCustomLevelObjectEditorManager.<>c <>9; // 0x0
	public static Action<int> <>9__29_0; // 0x8
	public static Action<int> <>9__44_0; // 0x10

	// Methods

	// RVA: 0x57AC5A8 Offset: 0x57AC5A8 VA: 0x57AC5A8
	private static void .cctor() { }

	// RVA: 0x57AC60C Offset: 0x57AC60C VA: 0x57AC60C
	public void .ctor() { }

	// RVA: 0x57AC614 Offset: 0x57AC614 VA: 0x57AC614
	internal void <LoadExistedCustomResources>b__29_0(int codeOfLoadingCustomRes) { }

	// RVA: 0x57AC618 Offset: 0x57AC618 VA: 0x57AC618
	internal void <LoadShopPackageData>b__44_0(int codeOfLoadingCustomRes) { }
}
