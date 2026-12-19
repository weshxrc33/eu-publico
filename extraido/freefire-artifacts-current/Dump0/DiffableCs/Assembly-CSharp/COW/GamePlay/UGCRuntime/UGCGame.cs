// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCGame // TypeDefIndex: 38316
{

	// Fields
	public GGEGLGMBFEH internalLibraryData; // 0x10
	public KLKGABNDALD gameData; // 0x18
	internal Dictionary<string, BKLCNOOFKHN> graphDataCacheByGraphID; // 0x20
	internal Dictionary<string, BKLCNOOFKHN> staticGraphDataCacheByGraphID; // 0x28
	private Dictionary<string, string> graphNameToGraphID; // 0x30
	private UGCRuntime ugcRuntime; // 0x38
	private UGCEntityExportDataCache entityExportDataCache; // 0x40
	private UGCLogicEntity globalEntity; // 0x48
	private Dictionary<int, IUGCModule> moduleMap; // 0x50
	private IndexRecyclePool indexRecyclePool; // 0x58
	public LogicEntitiesMemory allEntities; // 0x60
	private Dictionary<string, List<UGCLogicEntity>> archTypeChunks; // 0x68
	private Dictionary<string, UGCLogicEntity> hasGraphEntities; // 0x70
	private Dictionary<string, string> pendingCreateRemoteEntities; // 0x78
	private List<UGCEventNoParamsHandle> OnPreTickEvent; // 0x80
	private List<UGCEventNoParamsHandle> removedPreTickEvent; // 0x88
	private List<UGCEventNoParamsHandle> OnVisualTickEvent; // 0x90
	private List<UGCEventNoParamsHandle> removedVisualTickEvent; // 0x98
	private List<UGCEventNoParamsHandle> OnLateVisualTickEvent; // 0xA0
	private List<UGCEventNoParamsHandle> removedLateVisualTickEvent; // 0xA8
	private List<UGCEventNoParamsHandle> OnTickEvent; // 0xB0
	private List<UGCEventNoParamsHandle> removedTickEvent; // 0xB8
	private List<UGCEventNoParamsHandle> OnPostTickEvent; // 0xC0
	private List<UGCEventNoParamsHandle> removedPostTickEvent; // 0xC8
	private List<UGCEventNoParamsHandle> OnFrameworkPostTickEvent; // 0xD0
	private List<UGCEventNoParamsHandle> removedFrameworkPostTickEvent; // 0xD8
	private List<UGCEventNoParamsHandle> OnFixedTickEvent; // 0xE0
	private List<UGCEventNoParamsHandle> removedFixedTickEvent; // 0xE8
	private Dictionary<long, UGCGame.CreateEntityBridgingHandle> onCreateEntityNeedBridging; // 0xF0
	private int entitiesCreatedInPerFrame; // 0xF8
	private int entitiesCreatedPerFrameMax; // 0xFC
	private int entitiesCreateBeRejectedInPerFrame; // 0x100
	private int dynamicCreatedEntityCountInMatch; // 0x104
	private int dynamicCreatedEntityCountInMatchMax; // 0x108
	private int entitiesCreateBeRejectedInMatch; // 0x10C
	private int entitiesCountWarningRecord; // 0x110
	private uint entitiesCountWarningCDRecord; // 0x114
	private uint entitiesCountWarningCDInterval; // 0x118
	private int entitiesCountWarningThreshold; // 0x11C
	private int entitiesCountWarningSegmentInterval; // 0x120
	private List<UGCLogicEntity> filterEntitiesResult; // 0x128
	public string AsyncLoadEntity; // 0x130
	private bool isTicking; // 0x138

	// Methods

	// RVA: 0x6F569BC Offset: 0x6F569BC VA: 0x6F569BC
	public UGCGame Init(UGCRuntime ugcRuntime) { }

	// RVA: 0x6F57334 Offset: 0x6F57334 VA: 0x6F57334
	public void Destroy() { }

	// RVA: 0x6F57838 Offset: 0x6F57838 VA: 0x6F57838
	public void OnPreTickEventHandle() { }

	// RVA: 0x6F57C7C Offset: 0x6F57C7C VA: 0x6F57C7C
	public void OnVisualTickEventHandle() { }

	// RVA: 0x6F57D74 Offset: 0x6F57D74 VA: 0x6F57D74
	public void OnLateVisualTickEventHandle() { }

	// RVA: 0x6F585E8 Offset: 0x6F585E8 VA: 0x6F585E8
	public void OnTickEventHandle() { }

	// RVA: 0x6F586D4 Offset: 0x6F586D4 VA: 0x6F586D4
	public void OnPostTickEventHandle() { }

	// RVA: 0x6F57E80 Offset: 0x6F57E80 VA: 0x6F57E80
	private void CleanupRemovedEvent() { }

	// RVA: 0x6F58850 Offset: 0x6F58850 VA: 0x6F58850
	public void OnFixedTickEventHandle() { }

	// RVA: 0x6F58A88 Offset: 0x6F58A88 VA: 0x6F58A88
	public UGCEventBus GlobalEventBus() { }

	[IDTag(1)]
	// RVA: 0x6F58AF4 Offset: 0x6F58AF4 VA: 0x6F58AF4
	public void DispatchToAllEventBus(long eventType, object[] args) { }

	[IDTag(2)]
	// RVA: 0x6F5926C Offset: 0x6F5926C VA: 0x6F5926C
	internal void DispatchToAllEventBus(long eventType, List<FGKOEGNKFBE> paramsList) { }

	[IDTag(0)]
	// RVA: 0x6F58C6C Offset: 0x6F58C6C VA: 0x6F58C6C
	private void DispatchToAllEventBus(long eventType, List<UGCSimpleValue> args, bool back2Pool) { }

	// RVA: 0x6F594A4 Offset: 0x6F594A4 VA: 0x6F594A4
	public void AddPreTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F595B4 Offset: 0x6F595B4 VA: 0x6F595B4
	public void RemovePreTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F59758 Offset: 0x6F59758 VA: 0x6F59758
	public void AddVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F59860 Offset: 0x6F59860 VA: 0x6F59860
	public void RemoveVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F599FC Offset: 0x6F599FC VA: 0x6F599FC
	public void AddLateVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F59B04 Offset: 0x6F59B04 VA: 0x6F59B04
	public void RemoveLateVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F59CA0 Offset: 0x6F59CA0 VA: 0x6F59CA0
	public void AddTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F59DA8 Offset: 0x6F59DA8 VA: 0x6F59DA8
	public void RemoveTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F59F44 Offset: 0x6F59F44 VA: 0x6F59F44
	public void AddPostTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F5A04C Offset: 0x6F5A04C VA: 0x6F5A04C
	public void RemovePostTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F5A1E8 Offset: 0x6F5A1E8 VA: 0x6F5A1E8
	public void AddFixedTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F5A2F0 Offset: 0x6F5A2F0 VA: 0x6F5A2F0
	public void RemoveFixedTickEventHandler(UGCEventNoParamsHandle handle) { }

	// RVA: 0x6F5A44C Offset: 0x6F5A44C VA: 0x6F5A44C
	public void AddModule(int moduleType, IUGCModule module) { }

	// RVA: 0x6F5A5DC Offset: 0x6F5A5DC VA: 0x6F5A5DC
	public IUGCModule GetModule(int moduleType) { }

	// RVA: 0x6F5A6A0 Offset: 0x6F5A6A0 VA: 0x6F5A6A0
	public void RemoveModule(int moduleType) { }

	// RVA: 0x6F575F4 Offset: 0x6F575F4 VA: 0x6F575F4
	public void ClearAllModule() { }

	// RVA: 0x6F5A850 Offset: 0x6F5A850 VA: 0x6F5A850
	internal void _UpdateGraphDataCache(List<BKLCNOOFKHN> allGraphData) { }

	// RVA: 0x6F5AA94 Offset: 0x6F5AA94 VA: 0x6F5AA94
	public void LoadInternalLibrary(GGEGLGMBFEH libraryData) { }

	// RVA: 0x6F5AB44 Offset: 0x6F5AB44 VA: 0x6F5AB44
	public void MatchModuleInit() { }

	// RVA: 0x6F5ADB8 Offset: 0x6F5ADB8 VA: 0x6F5ADB8
	private void OnPostModuleInit() { }

	// RVA: 0x6F5AFB4 Offset: 0x6F5AFB4 VA: 0x6F5AFB4
	private void OnPlayerEntityCreated(string ugcEntity) { }

	// RVA: 0x6F5B144 Offset: 0x6F5B144 VA: 0x6F5B144
	private void OnObserverEntityCreated(string ugcEntity) { }

	// RVA: 0x6F5B24C Offset: 0x6F5B24C VA: 0x6F5B24C
	private void OnPlayerBehaviorCreated(string ugcEntity) { }

	// RVA: 0x6F5B4A4 Offset: 0x6F5B4A4 VA: 0x6F5B4A4
	private void OnTeamCreated(string ugcEntity) { }

	// RVA: 0x6F5B5E4 Offset: 0x6F5B5E4 VA: 0x6F5B5E4
	public void LoadGameData(KLKGABNDALD gameData) { }

	// RVA: 0x6F5C5E8 Offset: 0x6F5C5E8 VA: 0x6F5C5E8
	public void UnSerializeEntityInSceneChunk(string sceneId, KLKGABNDALD tempData) { }

	// RVA: 0x6F5C698 Offset: 0x6F5C698 VA: 0x6F5C698
	public void UnSerializeEntityInPrefabChunk(string prefabId) { }

	// RVA: 0x6F5BBBC Offset: 0x6F5BBBC VA: 0x6F5BBBC
	private void OptionalModuleInit(KLKGABNDALD gameData) { }

	// RVA: 0x6F5C3EC Offset: 0x6F5C3EC VA: 0x6F5C3EC
	private void CompatibleModuleInit(KLKGABNDALD gameData) { }

	// RVA: 0x6F5C768 Offset: 0x6F5C768 VA: 0x6F5C768
	public void UnloadLevelData() { }

	// RVA: 0x6F5C8E0 Offset: 0x6F5C8E0 VA: 0x6F5C8E0
	public UGCLogicEntity GetGlobalEntity() { }

	// RVA: 0x6F5C938 Offset: 0x6F5C938 VA: 0x6F5C938
	public void InitGlobalEntity() { }

	// RVA: 0x6F5CA00 Offset: 0x6F5CA00 VA: 0x6F5CA00
	private void LoadCustomOptions() { }

	// RVA: 0x6F5CD28 Offset: 0x6F5CD28 VA: 0x6F5CD28
	public void GlobalEntityAddGraphs() { }

	// RVA: 0x6F5D3A8 Offset: 0x6F5D3A8 VA: 0x6F5D3A8
	internal BKLCNOOFKHN _FindGraphDataFromCache(string graphID) { }

	// RVA: 0x6F5D548 Offset: 0x6F5D548 VA: 0x6F5D548
	internal BKLCNOOFKHN _FindGraphDataFromCacheByName(string graphName) { }

	// RVA: 0x6F5D628 Offset: 0x6F5D628 VA: 0x6F5D628
	internal UGCVarValueDataV2 _FindGraphVaribleValue(string graphName, string varName) { }

	// RVA: 0x6F5D46C Offset: 0x6F5D46C VA: 0x6F5D46C
	internal HDDHALKMFOB FindEntityDataByIDFromCache(string prefabID) { }

	// RVA: 0x6F5D780 Offset: 0x6F5D780 VA: 0x6F5D780
	public UGCLogicEntity GlobalEntity() { }

	// RVA: 0x6F5D7E0 Offset: 0x6F5D7E0 VA: 0x6F5D7E0
	private void TryCreatePendingRemoteEntity(string entityID) { }

	// RVA: 0x6F5DF18 Offset: 0x6F5DF18 VA: 0x6F5DF18
	public Tuple2<UGCLogicEntity, bool> TryGetEntity(EntityIndex entityIndex) { }

	// RVA: 0x6F5E024 Offset: 0x6F5E024 VA: 0x6F5E024
	public bool TryGetByEntityID(string entityID, out UGCLogicEntity entity) { }

	// RVA: 0x6F5E0DC Offset: 0x6F5E0DC VA: 0x6F5E0DC
	public UGCLogicEntity FindEntity(EntityIndex entityIndex) { }

	// RVA: 0x6F5E2AC Offset: 0x6F5E2AC VA: 0x6F5E2AC
	public List<UGCLogicEntity> FilterEntities(UGCArchTypeFilter filter) { }

	// RVA: 0x6F5E4DC Offset: 0x6F5E4DC VA: 0x6F5E4DC
	public UGCLogicEntity CreateEntity(long[] componentIDs, string sourceID, string targetID, bool immediatelyAwake, bool addGraph = true) { }

	// RVA: 0x6F60588 Offset: 0x6F60588 VA: 0x6F60588
	public void CreateGlobalEntity(bool isRemote) { }

	// RVA: 0x6F609DC Offset: 0x6F609DC VA: 0x6F609DC
	public UGCLogicEntity CreateLocalPlayerEntity(string entityID, UGCEntityDataStore ds) { }

	// RVA: 0x6F60AB8 Offset: 0x6F60AB8 VA: 0x6F60AB8
	public void AddPendingRemoteEntity(string entityID, string archTypeID) { }

	// RVA: 0x6F60B84 Offset: 0x6F60B84 VA: 0x6F60B84
	public void RemovePendingRemoteEntity(string entityID) { }

	// RVA: 0x6F5D8DC Offset: 0x6F5D8DC VA: 0x6F5D8DC
	public UGCLogicEntity CreateRemoteEntity(string[] scriptIDs, string archTypeID, string entityID, bool immediatelyAwake = true) { }

	// RVA: 0x6F61054 Offset: 0x6F61054 VA: 0x6F61054
	public void RemoveEntity(UGCEntityDataStore ds, IUGCModuleTransform trs, string entityID) { }

	// RVA: 0x6F61314 Offset: 0x6F61314 VA: 0x6F61314
	private void removeEntityInternal(UGCEntityDataStore ds, IUGCModuleTransform trs, UGCLogicEntity entity) { }

	// RVA: 0x6F61A54 Offset: 0x6F61A54 VA: 0x6F61A54
	public bool TryAddDynamicCreatedEntitiesInPerFrame() { }

	// RVA: 0x6F61ADC Offset: 0x6F61ADC VA: 0x6F61ADC
	public bool TryAddDynamicCreatedEntityCountInMatch() { }

	// RVA: 0x6F61B68 Offset: 0x6F61B68 VA: 0x6F61B68
	public void TryMinusDynamicCreatedEntityCountInMatch() { }

	// RVA: 0x6F61BCC Offset: 0x6F61BCC VA: 0x6F61BCC
	public void AddEntityGraph(UGCLogicEntity entity, string graphId) { }

	// RVA: 0x6F61CE4 Offset: 0x6F61CE4 VA: 0x6F61CE4
	public void RemoveEntityGraph(UGCLogicEntity entity, string graphId) { }

	// RVA: 0x6F61DE4 Offset: 0x6F61DE4 VA: 0x6F61DE4
	public bool ExistEntityGraph(UGCLogicEntity entity, string graphId) { }

	// RVA: 0x6F61E78 Offset: 0x6F61E78 VA: 0x6F61E78
	public long[] GetEntityDefineComponentIDs(string entityID) { }

	// RVA: 0x6F61EE8 Offset: 0x6F61EE8 VA: 0x6F61EE8
	public void DispatchEventToEntity(EntityIndex entityIndex, long eventType, object[] args) { }

	// RVA: 0x6F61FE8 Offset: 0x6F61FE8 VA: 0x6F61FE8
	private uint _PopEntityIndex() { }

	// RVA: 0x6F61770 Offset: 0x6F61770 VA: 0x6F61770
	public void _PushEntityIndex(uint value) { }

	// RVA: 0x6F60724 Offset: 0x6F60724 VA: 0x6F60724
	private UGCLogicEntity _CreateEntityInternal(UGCEntityDataStore ds, uint attribute, string entityID, string archTypeID, bool isRemote = false) { }

	// RVA: 0x6F5EEDC Offset: 0x6F5EEDC VA: 0x6F5EEDC
	private UGCLogicEntity CreateEntityFromMetaConfig(long[] componentIDs, uint entityAttribute, string entityID, bool addGraph = true) { }

	// RVA: 0x6F62220 Offset: 0x6F62220 VA: 0x6F62220
	private UGCLogicEntity CreateEntityFromEntityDataBase(HDDHALKMFOB entityData, string entityID, bool addGraph = true) { }

	// RVA: 0x6F62658 Offset: 0x6F62658 VA: 0x6F62658
	public List<GGGDEMFCMBD> GenPrefabRefHierarchy(HDDHALKMFOB entityData, string rootEntityID, int depth, Dictionary<string, string> prefab2instanceMapping, List<GGGDEMFCMBD> prefabHierarchy) { }

	// RVA: 0x6F5F254 Offset: 0x6F5F254 VA: 0x6F5F254
	private UGCLogicEntity CreateEntityFromEntityData(HDDHALKMFOB entityData, string rootEntityID, bool addGraph = true) { }

	// RVA: 0x6F5E7D8 Offset: 0x6F5E7D8 VA: 0x6F5E7D8
	private UGCLogicEntity CreateEntityFromInstance(UGCLogicEntity prefabEntity, string entityID, bool addGraph = true) { }

	// RVA: 0x6F617DC Offset: 0x6F617DC VA: 0x6F617DC
	private void _EntitiesCountWarningCheck() { }

	// RVA: 0x6F62048 Offset: 0x6F62048 VA: 0x6F62048
	private void _Add2ArchTypeChunk(UGCLogicEntity logicEntity) { }

	// RVA: 0x6F6163C Offset: 0x6F6163C VA: 0x6F6163C
	private void _Remove4ArchTypeChunk(UGCLogicEntity logicEntity) { }

	// RVA: 0x6F615E0 Offset: 0x6F615E0 VA: 0x6F615E0
	private void _DestroyBindTheUserEntities(UGCLogicEntity logicEntity) { }

	// RVA: 0x6F60C44 Offset: 0x6F60C44 VA: 0x6F60C44
	private List<BKLCNOOFKHN> _LoadForTypeGraphs(string archTypeID, List<BKLCNOOFKHN> bindGraphs) { }

	// RVA: 0x6F60DE8 Offset: 0x6F60DE8 VA: 0x6F60DE8
	private List<BKLCNOOFKHN> _LoadForInstanceGraphs(HDDHALKMFOB entityData, List<BKLCNOOFKHN> bindGraphs) { }

	// RVA: 0x6F5EAB4 Offset: 0x6F5EAB4 VA: 0x6F5EAB4
	public HDDHALKMFOB _LoadEntityData(int refDepth, string prefabID, HDDHALKMFOB instanceEntityData) { }

	// RVA: 0x6F62ECC Offset: 0x6F62ECC VA: 0x6F62ECC
	public void FixEntityRefRedirection(List<UGCEntityRepDataItem> refRedirectionRepItems, Dictionary<string, string> prefab2instanceMapping, UGCRuntime ugcRuntime) { }

	// RVA: 0x6F637AC Offset: 0x6F637AC VA: 0x6F637AC
	public void ManualAwakeWithoutRoot(List<UGCLogicEntity> instances) { }

	// RVA: 0x6F638CC Offset: 0x6F638CC VA: 0x6F638CC
	public CHEIBHNDLNB GetPrefabDataByID(string prefabID) { }

	// RVA: 0x6F63940 Offset: 0x6F63940 VA: 0x6F63940
	public UGCVarValueDataV2 GetEntityExportRepItemByEntityID(IUGCTypeMap typeMapper, string entityID, long propID) { }

	// RVA: 0x6F639D0 Offset: 0x6F639D0 VA: 0x6F639D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CreateEntityBridgingHandle : MulticastDelegate // TypeDefIndex: 38314
{

	// Methods

	// RVA: 0x6F63C40 Offset: 0x6F63C40 VA: 0x6F63C40
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6F63CE4 Offset: 0x6F63CE4 VA: 0x6F63CE4 Slot: 13
	public virtual void Invoke(EntityIndex index);

	// RVA: 0x6F63CF8 Offset: 0x6F63CF8 VA: 0x6F63CF8 Slot: 14
	public virtual IAsyncResult BeginInvoke(EntityIndex index, AsyncCallback callback, object object);

	// RVA: 0x6F63DB4 Offset: 0x6F63DB4 VA: 0x6F63DB4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 38315
{

	// Fields
	public string varName; // 0x10

	// Methods

	// RVA: 0x6F5D778 Offset: 0x6F5D778 VA: 0x6F5D778
	public void .ctor() { }

	// RVA: 0x6F63DC0 Offset: 0x6F63DC0 VA: 0x6F63DC0
	internal bool <_FindGraphVaribleValue>b__0(ICPIFDBPAEJ v) { }
}
