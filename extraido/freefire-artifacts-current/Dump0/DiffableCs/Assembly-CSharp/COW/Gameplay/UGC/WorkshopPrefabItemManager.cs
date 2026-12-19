// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class WorkshopPrefabItemManager // TypeDefIndex: 32853
{

	// Fields
	private const uint Shop_Resource_Option_ID = 10000;
	public static string IsPrefabNewKeyPrefix; // 0x0
	public static uint SearchMainTab; // 0x8
	private Dictionary<uint, WorkShopResourceTypeData> m_ResourceTypeDataList; // 0x10
	public List<uint> m_ItemTabList; // 0x18
	public Dictionary<uint, List<uint>> m_ItemSubTabDic; // 0x20
	public Dictionary<uint, List<uint>> m_ItemPrefabDic; // 0x28
	public Dictionary<ModeTemplate, List<uint>> m_MustModePrefabDic; // 0x30
	public Dictionary<uint, uint> Prefab2rdTabDic; // 0x38
	public Dictionary<uint, uint> Prefab1stTabDic; // 0x40
	public Dictionary<uint, int> ItemTabIsNewDic; // 0x48
	public Dictionary<uint, bool> ItemPrefabIsNewDic; // 0x50
	public HashSet<uint> CollaborateInvalidResSet; // 0x58
	private HashSet<uint> m_CustomLevelObjectPrefabIds; // 0x60
	private Dictionary<uint, string> m_PrefabIdToStoreUUIDWithVersion; // 0x68
	private uint m_MustModeOptionID; // 0x70
	private UIModelSceneEdit editModel; // 0x78
	private ModeTemplate curModeTemplate; // 0x80

	// Methods

	// RVA: 0x576A4D0 Offset: 0x576A4D0 VA: 0x576A4D0
	public void OnInit() { }

	// RVA: 0x5768BBC Offset: 0x5768BBC VA: 0x5768BBC
	public void AddSimulationDataToItemPrefabDic(uint optionId, uint prefabId, bool checkRepeated = false) { }

	// RVA: 0x576921C Offset: 0x576921C VA: 0x576921C
	public void RemoveSimulateData(uint prefabId) { }

	// RVA: 0x576CB04 Offset: 0x576CB04 VA: 0x576CB04
	public bool TryGetStoreUUIDWithVersion(uint prefabId, out string uuidWithVersion) { }

	// RVA: 0x576CBD0 Offset: 0x576CBD0 VA: 0x576CBD0
	public void RemoveStorePrefabItemIdFromExplorer(uint prefabId) { }

	// RVA: 0x576C8B0 Offset: 0x576C8B0 VA: 0x576C8B0
	public void SortItemPrefabs() { }

	// RVA: 0x576CC78 Offset: 0x576CC78 VA: 0x576CC78
	public void OnChangeModeOrTemplate(uint modeType, uint templateID) { }

	// RVA: 0x576DA20 Offset: 0x576DA20 VA: 0x576DA20
	public void OnDestroy() { }

	// RVA: 0x576DBA4 Offset: 0x576DBA4 VA: 0x576DBA4
	public bool CheckOptionIdValid(uint id) { }

	// RVA: 0x576DCBC Offset: 0x576DCBC VA: 0x576DCBC
	public WorkShopResourceTypeData GetTabDataByOptionID(uint id) { }

	// RVA: 0x576DD80 Offset: 0x576DD80 VA: 0x576DD80
	public bool IsNewItemPrefab(uint prefabId) { }

	// RVA: 0x576DE64 Offset: 0x576DE64 VA: 0x576DE64
	public bool ShouldShowNewForTab(uint optionId) { }

	// RVA: 0x576DF44 Offset: 0x576DF44 VA: 0x576DF44
	public void RemoveNewItemPrefab(uint prefabId) { }

	// RVA: 0x576C524 Offset: 0x576C524 VA: 0x576C524
	public void RefreshTabNew(uint optionID, bool isAdd = true) { }

	// RVA: 0x576D888 Offset: 0x576D888 VA: 0x576D888
	public WorkShopPrefabResourceContentConfigData GetWorkShopPrefabResourceContentConfigData(uint prefabId) { }

	// RVA: 0x576E0D8 Offset: 0x576E0D8 VA: 0x576E0D8
	public List<uint> GetValidPrefabIds(uint optionId) { }

	// RVA: 0x576C7B0 Offset: 0x576C7B0 VA: 0x576C7B0
	private void LoadAssetsFromExplorer() { }

	// RVA: 0x576E698 Offset: 0x576E698 VA: 0x576E698
	private void LoadCreatedTemplatesFromExplorer(UGCAssetExplorer explorer) { }

	// RVA: 0x576E970 Offset: 0x576E970 VA: 0x576E970
	private void LoadStoreGameObjectsFromExplorer(UGCAssetExplorer explorer) { }

	// RVA: 0x576ED24 Offset: 0x576ED24 VA: 0x576ED24
	public void RegisterStoreTemplate(UGCStoreMetadata storeMeta, uint optionId) { }

	// RVA: 0x576EEA4 Offset: 0x576EEA4 VA: 0x576EEA4
	public void RegisterStorePrefabPackage(UGCStoreMetadata storeMeta, uint optionId) { }

	// RVA: 0x576E3DC Offset: 0x576E3DC VA: 0x576E3DC
	private void ClearAssetsSimulationData() { }

	// RVA: 0x576F05C Offset: 0x576F05C VA: 0x576F05C
	public void .ctor() { }

	// RVA: 0x576F3CC Offset: 0x576F3CC VA: 0x576F3CC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x576F44C Offset: 0x576F44C VA: 0x576F44C
	private bool <OnInit>b__18_1(int mt) { }

	[CompilerGenerated]
	// RVA: 0x576F470 Offset: 0x576F470 VA: 0x576F470
	private bool <OnInit>b__18_2(int mt) { }

	[CompilerGenerated]
	// RVA: 0x576F494 Offset: 0x576F494 VA: 0x576F494
	private bool <OnInit>b__18_3(int mt) { }

	[CompilerGenerated]
	// RVA: 0x576F4B8 Offset: 0x576F4B8 VA: 0x576F4B8
	private int <OnInit>b__18_0(uint aId, uint bId) { }

	[CompilerGenerated]
	// RVA: 0x576F52C Offset: 0x576F52C VA: 0x576F52C
	private int <OnInit>b__18_4(uint aId, uint bId) { }

	[CompilerGenerated]
	// RVA: 0x576F5A0 Offset: 0x576F5A0 VA: 0x576F5A0
	private int <SortItemPrefabs>b__23_0(uint a, uint b) { }
}
