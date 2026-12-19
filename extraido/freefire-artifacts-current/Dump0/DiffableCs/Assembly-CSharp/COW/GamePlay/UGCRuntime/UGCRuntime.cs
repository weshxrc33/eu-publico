// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCRuntime // TypeDefIndex: 38327
{

	// Fields
	private UGCEntityDataStore entityDataStore; // 0x10
	private IUGCModuleTransform m_trs; // 0x18
	private IUGCModuleAnimation aniModule; // 0x20
	private IGameBridge bridgingGame; // 0x28
	private UGCDebugLogger debugLogger; // 0x30
	private UGCVMDebugger vmDebugger; // 0x38
	public QuickObjectPoolMap objectPool; // 0x40
	private Func<int, UGCFunctionDelegate> getFuncDelegateByFuncType; // 0x48
	public UGCGame ugcGame; // 0x50
	private IUGCModuleArchTypeMgr archTypeMgr; // 0x58
	private UGCAssembly assembly; // 0x60
	private bool enableEnergySavingMode; // 0x68
	[CompilerGenerated]
	private bool <EnableByteCode>k__BackingField; // 0x69
	private List<DelayFrameTask> delayFrameTasks; // 0x70
	private int nextTaskId; // 0x78
	private Dictionary<int, UGCFunctionDelegate> delegateCache; // 0x80

	// Properties
	public bool EnableByteCode { get; set; }
	public uint TickInterval { get; }
	public float TickIntervalSecond { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6F6E170 Offset: 0x6F6E170 VA: 0x6F6E170
	public bool get_EnableByteCode() { }

	[CompilerGenerated]
	// RVA: 0x6F6E178 Offset: 0x6F6E178 VA: 0x6F6E178
	public void set_EnableByteCode(bool value) { }

	// RVA: 0x6F6E180 Offset: 0x6F6E180 VA: 0x6F6E180
	public UGCRuntime Create(IGameBridge bridgingGame) { }

	// RVA: 0x6F6E724 Offset: 0x6F6E724 VA: 0x6F6E724
	public void OnDestroy() { }

	// RVA: 0x6F6E798 Offset: 0x6F6E798 VA: 0x6F6E798
	public void OnVisualTick() { }

	// RVA: 0x6F6E808 Offset: 0x6F6E808 VA: 0x6F6E808
	public void OnLateVisualTick() { }

	// RVA: 0x6F6E870 Offset: 0x6F6E870 VA: 0x6F6E870
	public void OnLogicTickGroup() { }

	// RVA: 0x6F6E8E8 Offset: 0x6F6E8E8 VA: 0x6F6E8E8
	public void OnTick() { }

	// RVA: 0x6F6EC14 Offset: 0x6F6EC14 VA: 0x6F6EC14
	public void OnFixedTick() { }

	// RVA: 0x6F6E664 Offset: 0x6F6E664 VA: 0x6F6E664
	public void MatchModuleInit() { }

	// RVA: 0x6F6EC7C Offset: 0x6F6EC7C VA: 0x6F6EC7C
	public void EnableEnergySavingMode(bool enable) { }

	// RVA: 0x6F6ECE4 Offset: 0x6F6ECE4 VA: 0x6F6ECE4
	public bool IsEnergySavingModeEnabled() { }

	// RVA: 0x6F6ED3C Offset: 0x6F6ED3C VA: 0x6F6ED3C
	public bool ShouldSkipFrame() { }

	// RVA: 0x6F6EE70 Offset: 0x6F6EE70 VA: 0x6F6EE70
	public bool IsGamePaused() { }

	// RVA: 0x6F6EF4C Offset: 0x6F6EF4C VA: 0x6F6EF4C
	public void AddPreTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6EFC0 Offset: 0x6F6EFC0 VA: 0x6F6EFC0
	public void RemovePreTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F034 Offset: 0x6F6F034 VA: 0x6F6F034
	public void AddVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F0A0 Offset: 0x6F6F0A0 VA: 0x6F6F0A0
	public void RemoveVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F10C Offset: 0x6F6F10C VA: 0x6F6F10C
	public void AddLateVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F178 Offset: 0x6F6F178 VA: 0x6F6F178
	public void RemoveLateVisualTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F1E4 Offset: 0x6F6F1E4 VA: 0x6F6F1E4
	public void AddTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F250 Offset: 0x6F6F250 VA: 0x6F6F250
	public void RemoveTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F2BC Offset: 0x6F6F2BC VA: 0x6F6F2BC
	public void AddPostTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F328 Offset: 0x6F6F328 VA: 0x6F6F328
	public void RemovePostTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F394 Offset: 0x6F6F394 VA: 0x6F6F394
	public void AddFixedTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F400 Offset: 0x6F6F400 VA: 0x6F6F400
	public void RemoveFixedTickEventHandler(UGCEventNoParamsHandle handler) { }

	// RVA: 0x6F6F46C Offset: 0x6F6F46C VA: 0x6F6F46C
	public IGameBridge BridgingGame() { }

	// RVA: 0x6F6F4C4 Offset: 0x6F6F4C4 VA: 0x6F6F4C4
	public UGCVMDebugger GetVMDebugger() { }

	// RVA: 0x6F6F51C Offset: 0x6F6F51C VA: 0x6F6F51C
	public bool CanUseRuntimeBytecode() { }

	// RVA: 0x6F6F574 Offset: 0x6F6F574 VA: 0x6F6F574
	public KLKGABNDALD GetUGCGameData() { }

	// RVA: 0x6F6967C Offset: 0x6F6967C VA: 0x6F6967C
	public IUGCModuleArchTypeMgr ArchTypeMgr() { }

	// RVA: 0x6F6ADDC Offset: 0x6F6ADDC VA: 0x6F6ADDC
	public IUGCTypeMap TypeMap() { }

	// RVA: 0x6F6B3DC Offset: 0x6F6B3DC VA: 0x6F6B3DC
	public UGCEntityDataStore EntityDataStore() { }

	// RVA: 0x6F6D3F0 Offset: 0x6F6D3F0 VA: 0x6F6D3F0
	public IUGCModuleTransform TransformModule() { }

	// RVA: 0x6F6F5EC Offset: 0x6F6F5EC VA: 0x6F6F5EC
	internal IUGCModuleAnimation AnimationModule() { }

	// RVA: 0x6F6E6CC Offset: 0x6F6E6CC VA: 0x6F6E6CC
	public UGCDebugLogger DebugLogger() { }

	// RVA: 0x6F6F6EC Offset: 0x6F6F6EC VA: 0x6F6F6EC
	public UGCEventBus GlobalEventBus() { }

	// RVA: 0x6F6F754 Offset: 0x6F6F754 VA: 0x6F6F754
	public void DispatchToAllEventBus(int eventType, object[] args) { }

	// RVA: 0x6F6F7D8 Offset: 0x6F6F7D8 VA: 0x6F6F7D8
	public QuickObjectPoolMap ObjectPool() { }

	// RVA: 0x6F6E5F4 Offset: 0x6F6E5F4 VA: 0x6F6E5F4
	public void InitFuncTableHandler(Func<int, UGCFunctionDelegate> handler) { }

	// RVA: 0x6F6F830 Offset: 0x6F6F830 VA: 0x6F6F830
	public void InvokeAPI(HJOMBGEIKCP funcCallerData, StackContext stackContext) { }

	// RVA: 0x6F6FA6C Offset: 0x6F6FA6C VA: 0x6F6FA6C
	public void CreateGlobalEntity(IBridgingEntity entity, bool isRemote) { }

	// RVA: 0x6F6FCD8 Offset: 0x6F6FCD8 VA: 0x6F6FCD8
	public void CreateLocalPlayerEntity(string entityID, IBridgingEntity player, UGCEntityDataStore ds) { }

	// RVA: 0x6F6FD94 Offset: 0x6F6FD94 VA: 0x6F6FD94
	public void OnGamePreLoaded() { }

	// RVA: 0x6F6FDF4 Offset: 0x6F6FDF4 VA: 0x6F6FDF4
	public void LoadGameData(KLKGABNDALD gameData) { }

	// RVA: 0x6F6FEC0 Offset: 0x6F6FEC0 VA: 0x6F6FEC0
	public void UnLoadGameData() { }

	// RVA: 0x6F6FF34 Offset: 0x6F6FF34 VA: 0x6F6FF34
	public void LoadInternalLibrary(GGEGLGMBFEH libraryData) { }

	// RVA: 0x6F6FC64 Offset: 0x6F6FC64 VA: 0x6F6FC64
	public UGCLogicEntity GlobalEntity() { }

	// RVA: 0x6F6FFB4 Offset: 0x6F6FFB4 VA: 0x6F6FFB4
	public long[] GetEntityDefineComponentIDs(string entityID) { }

	// RVA: 0x6F7002C Offset: 0x6F7002C VA: 0x6F7002C
	public void AddEntityGraph(UGCLogicEntity entity, string graphId) { }

	// RVA: 0x6F700C0 Offset: 0x6F700C0 VA: 0x6F700C0
	public void RemoveEntityGraph(UGCLogicEntity entity, string graphId) { }

	// RVA: 0x6F70154 Offset: 0x6F70154 VA: 0x6F70154
	public bool ExistEntityGraph(UGCLogicEntity entity, string graphId) { }

	// RVA: 0x6F701E8 Offset: 0x6F701E8 VA: 0x6F701E8
	public Tuple2<UGCLogicEntity, bool> TryGetEntityV2(EntityIndex entityIndex) { }

	[IDTag(1)]
	// RVA: 0x6F69A8C Offset: 0x6F69A8C VA: 0x6F69A8C
	public Tuple2<UGCLogicEntity, bool> TryGetEntity(string entityID) { }

	[IDTag(0)]
	// RVA: 0x6F702AC Offset: 0x6F702AC VA: 0x6F702AC
	public bool TryGetEntity(string entityID, out UGCLogicEntity entity) { }

	// RVA: 0x6F70354 Offset: 0x6F70354 VA: 0x6F70354
	public UGCLogicEntity FindEntityV2(EntityIndex entityIndex) { }

	// RVA: 0x6F70478 Offset: 0x6F70478 VA: 0x6F70478
	public UGCLogicEntity FindEntity(string entityID) { }

	// RVA: 0x6F70538 Offset: 0x6F70538 VA: 0x6F70538
	public List<UGCLogicEntity> FilterEntities(UGCArchTypeFilter filter) { }

	// RVA: 0x6F705B0 Offset: 0x6F705B0 VA: 0x6F705B0
	public void RemoveEntity(string entityID) { }

	// RVA: 0x6F706AC Offset: 0x6F706AC VA: 0x6F706AC
	private void OnPreEntityRemoved(UGCLogicEntity entity) { }

	// RVA: 0x6F708D4 Offset: 0x6F708D4 VA: 0x6F708D4
	public void RemoveEntityV2(EntityIndex entityIndex) { }

	// RVA: 0x6F7094C Offset: 0x6F7094C VA: 0x6F7094C
	public void CreateRemoteEntityIfNeed(string entityID, string archTypeID, string[] scriptIDs) { }

	// RVA: 0x6F70A68 Offset: 0x6F70A68 VA: 0x6F70A68
	private UGCLogicEntity CreateRemoteEntity(string entityID, string archTypeID, bool immediatelyAwake, string[] scriptIDs) { }

	// RVA: 0x6F70B6C Offset: 0x6F70B6C VA: 0x6F70B6C
	public UGCLogicEntity CreateEntityRef(string entityRefID) { }

	// RVA: 0x6F70CF8 Offset: 0x6F70CF8 VA: 0x6F70CF8
	public UGCLogicEntity CreateEntityWithoutAwake(string entityID, long[] componentIDs) { }

	// RVA: 0x6F70D98 Offset: 0x6F70D98 VA: 0x6F70D98
	public UGCLogicEntity InstantiateEntityWithArchType(string prefabID, string entityID, bool immediatelyAwake, long[] componentIDs) { }

	// RVA: 0x6F70E58 Offset: 0x6F70E58 VA: 0x6F70E58
	public UGCLogicEntity InstantiateEntity(string prefabID, string entityID, bool immediatelyAwake, bool addGraph = true) { }

	// RVA: 0x6F70F18 Offset: 0x6F70F18 VA: 0x6F70F18
	public void DispatchEvent(EntityIndex entityIndex, int eventType, object[] args) { }

	// RVA: 0x6F70FDC Offset: 0x6F70FDC VA: 0x6F70FDC
	public void DispatchEventToEntity(string entityID, long eventType, object[] args) { }

	// RVA: 0x6F710A0 Offset: 0x6F710A0 VA: 0x6F710A0
	public bool TryAddDynamicCreatedEntitiesInPerFrame() { }

	// RVA: 0x6F71124 Offset: 0x6F71124 VA: 0x6F71124
	public HDDHALKMFOB GetEntityDataByEntityID(string entityID) { }

	// RVA: 0x6F71190 Offset: 0x6F71190 VA: 0x6F71190
	public bool GetEntityExportRepItemByEntityID(string entityID, int propID, ref IUGCValue outValue) { }

	// RVA: 0x6F71CA8 Offset: 0x6F71CA8 VA: 0x6F71CA8
	public string GetEntityIDFromRegisteredAsset(RegisteredAssetType assetType, string assetKey) { }

	// RVA: 0x6F71E68 Offset: 0x6F71E68 VA: 0x6F71E68
	public void AddModule(int moduleType, IUGCModule module) { }

	// RVA: 0x6F71F04 Offset: 0x6F71F04 VA: 0x6F71F04
	public IUGCModule GetModule(int moduleType) { }

	// RVA: 0x6F71F7C Offset: 0x6F71F7C VA: 0x6F71F7C
	public void RemoveModule(int moduleType) { }

	// RVA: 0x6F71FFC Offset: 0x6F71FFC VA: 0x6F71FFC
	internal void HandleServerEvent(BCNALGBPKGE msg) { }

	// RVA: 0x6F722AC Offset: 0x6F722AC VA: 0x6F722AC
	public bool IsClientEntity(string entityID) { }

	// RVA: 0x6F72360 Offset: 0x6F72360 VA: 0x6F72360
	public int RegisterDelayFrameExecution(int delayFrames, Action action) { }

	// RVA: 0x6F6E960 Offset: 0x6F6E960 VA: 0x6F6E960
	private void ProcessDelayFrameTasks() { }

	// RVA: 0x6F724E8 Offset: 0x6F724E8 VA: 0x6F724E8
	public void UnSerializeMainSceneEntity(KLKGABNDALD gameData, int delayFrames = 10) { }

	// RVA: 0x6F72644 Offset: 0x6F72644 VA: 0x6F72644
	public uint get_TickInterval() { }

	// RVA: 0x6F726B4 Offset: 0x6F726B4 VA: 0x6F726B4
	public float get_TickIntervalSecond() { }

	// RVA: 0x6F7276C Offset: 0x6F7276C VA: 0x6F7276C
	public IBEJAJFDEAF GetCustomEvent(long eventID) { }

	// RVA: 0x6F72858 Offset: 0x6F72858 VA: 0x6F72858
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 38326
{

	// Fields
	public KLKGABNDALD gameData; // 0x10
	public UGCRuntime <>4__this; // 0x18

	// Methods

	// RVA: 0x6F7263C Offset: 0x6F7263C VA: 0x6F7263C
	public void .ctor() { }

	// RVA: 0x6F728E4 Offset: 0x6F728E4 VA: 0x6F728E4
	internal void <UnSerializeMainSceneEntity>b__0() { }
}
