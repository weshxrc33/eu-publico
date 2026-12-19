// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCEntityDataStore : IUGCModule // TypeDefIndex: 14251
{

	// Fields
	public UGCRuntime ugcRuntime; // 0x10
	private IUGCModuleTransform m_trs; // 0x18
	private Dictionary<string, UGCEntityRepData> allEntityRepData; // 0x20
	private UGCEntityRepDataItem recentlyUsedEntityRepItem; // 0x28
	private readonly Dictionary<object, DirtyNotify> m_listDirtyNotify; // 0x30
	private Dictionary<string, HashSet<long>> m_pendingListDirty; // 0x38
	private Dictionary<string, HashSet<long>> m_flushingListDirty; // 0x40
	private DirtyNotifyHandle m_onListDirtyNotifyHandler; // 0x48
	private Action<string, string> m_OnAddEntityEvent; // 0x50
	private Action<string, string> m_OnRemoveEntityEvent; // 0x58
	private Dictionary<long, Action<string>> m_OnTheCmptTypeAddEntityEvent; // 0x60
	private Dictionary<long, Action<string>> m_OnTheCmptTypeRemoveEntityEvent; // 0x68
	private Dictionary<string, Action<string>> m_OnEntityChangeEvent; // 0x70
	private Dictionary<string, Action<long, UGCSimpleValue>> m_OnEntityPropertyChangeHandlers; // 0x78
	private Dictionary<string, Action<bool>> m_OnEntityAOIVisibleChangeHandlers; // 0x80
	private DataLegalRule m_DataLegalityChecker; // 0x88
	public Dictionary<string, object> UserEntityID2Object; // 0x90
	private Dictionary<string, HashSet<long>> m_dirtyCustomProperty; // 0x98
	private List<FGKOEGNKFBE> m_pendingDispatch2ServerEvents; // 0xA0
	private Dictionary<string, List<long>> m_entityRemoveComponentsPerFrame; // 0xA8
	private int m_dispatch2ServerPacketBudgetBytes; // 0xB0
	private int m_dispatch2ServerMaxEventsPerFrame; // 0xB4
	private bool m_hasLoggedMaxEventsWarningThisFrame; // 0xB8
	public float MaxUGCRunSpeedUpScale; // 0xBC
	public float MaxUGCDashSpeedUpScale; // 0xC0

	// Properties
	public IUGCModuleTransform TRSModule { get; }

	// Methods

	// RVA: 0x77D1674 Offset: 0x77D1674 VA: 0x77D1674
	public IUGCModuleTransform get_TRSModule() { }

	// RVA: 0x77D1704 Offset: 0x77D1704 VA: 0x77D1704
	public void .ctor(UGCRuntime ugcRuntime) { }

	// RVA: 0x77D1D98 Offset: 0x77D1D98 VA: 0x77D1D98 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x77D1DF4 Offset: 0x77D1DF4 VA: 0x77D1DF4 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x77D1E50 Offset: 0x77D1E50 VA: 0x77D1E50 Slot: 6
	public void Destroy() { }

	// RVA: 0x77D1F84 Offset: 0x77D1F84 VA: 0x77D1F84
	internal void AddDataCheckerRule(DataLegalRule rule) { }

	// RVA: 0x77D2080 Offset: 0x77D2080 VA: 0x77D2080
	internal bool CheckUGCPropValueLegality(long expectType, object targetValue, PropValueChangeOriginType changeOrigin) { }

	// RVA: 0x77D212C Offset: 0x77D212C VA: 0x77D212C
	public void InitRepDataForEntity(string archTypeID, string entityID, bool isRemote = false) { }

	// RVA: 0x77D25F8 Offset: 0x77D25F8 VA: 0x77D25F8
	public void UnInitRepDataForEntity(string archTypeID, EntityIndex entityIndex) { }

	// RVA: 0x77D296C Offset: 0x77D296C VA: 0x77D296C
	public int TotalEntityCount() { }

	// RVA: 0x77D29F4 Offset: 0x77D29F4 VA: 0x77D29F4
	public Dictionary<string, UGCEntityRepData> AllEntityData() { }

	// RVA: 0x77D2A4C Offset: 0x77D2A4C VA: 0x77D2A4C
	public bool HasEntity(string entityID) { }

	// RVA: 0x77D2B54 Offset: 0x77D2B54 VA: 0x77D2B54
	public void OnPostAddEntity(string entityID, EntitySourceType sType, string archTypeID = "", string[] scriptIDs) { }

	// RVA: 0x77D26E8 Offset: 0x77D26E8 VA: 0x77D26E8
	public void RemoveEntity(string entityID) { }

	// RVA: 0x77D33DC Offset: 0x77D33DC VA: 0x77D33DC
	public void ArchTypeCheckAndApply(string entityID, string archTypeID) { }

	// RVA: 0x77D3EC8 Offset: 0x77D3EC8 VA: 0x77D3EC8
	public Dictionary<long, UGCEntityRepDataItem> GetOrAddEntityProperties(string entityID, string archTypeID) { }

	// RVA: 0x77D4024 Offset: 0x77D4024 VA: 0x77D4024
	public UGCEntityRepDataItem EntityAddNewProperty(string entityID, long propID) { }

	// RVA: 0x77D4218 Offset: 0x77D4218 VA: 0x77D4218
	public void EntityRemoveProperty(string entityID, long propID) { }

	// RVA: 0x77D4390 Offset: 0x77D4390 VA: 0x77D4390
	public void EntityAddComponents(string archTypeID, string entityID, List<long> typeIDs) { }

	// RVA: 0x77D4930 Offset: 0x77D4930 VA: 0x77D4930
	public bool EntityPasteComponent(EntityIndex sourceEntityIndex, EntityIndex targetEntityIndex, long typeID) { }

	// RVA: 0x77D52F0 Offset: 0x77D52F0 VA: 0x77D52F0
	public void EntityRemoveComponentsRequest(string entityID, long typeID) { }

	// RVA: 0x77D54BC Offset: 0x77D54BC VA: 0x77D54BC
	public void RemoveEntityComponents() { }

	// RVA: 0x77D5C04 Offset: 0x77D5C04 VA: 0x77D5C04
	public UGCVarValueDataV2 GetEntityRepItemDefaultValue(string entityID, long propID) { }

	// RVA: 0x77D2578 Offset: 0x77D2578 VA: 0x77D2578
	public uint GetEntityKeywordAttribute(string entityID) { }

	// RVA: 0x77D3B7C Offset: 0x77D3B7C VA: 0x77D3B7C
	public string GetArchTypeIDByEntityID(string entityID) { }

	[IDTag(0)]
	// RVA: 0x77D2DC8 Offset: 0x77D2DC8 VA: 0x77D2DC8
	public UGCEntityRepData FindEntityData(string entityId) { }

	[IDTag(1)]
	// RVA: 0x77D5D88 Offset: 0x77D5D88 VA: 0x77D5D88
	public UGCEntityRepData FindEntityData(EntityIndex entityIndex) { }

	// RVA: 0x77D5E00 Offset: 0x77D5E00 VA: 0x77D5E00
	public bool CloneEntityData(EntityIndex originEntityIndex, EntityIndex targetEntityIndex) { }

	[IDTag(1)]
	// RVA: 0x77D526C Offset: 0x77D526C VA: 0x77D526C
	public UGCEntityRepDataItem FindEntityRepItem(EntityIndex entityIndex, long propID) { }

	[IDTag(0)]
	// RVA: 0x77D6140 Offset: 0x77D6140 VA: 0x77D6140
	public UGCEntityRepDataItem FindEntityRepItem(string entityID, long propID) { }

	// RVA: 0x77D62A4 Offset: 0x77D62A4 VA: 0x77D62A4
	public Dictionary<long, UGCEntityRepDataItem> GetEntityRepData(EntityIndex entityIndex) { }

	[IDTag(7)]
	// RVA: 0x77D6364 Offset: 0x77D6364 VA: 0x77D6364
	public void SetRepItem(string entityID, long propID, bool itemValue, RepItemModifyType mType = 0) { }

	[IDTag(1)]
	// RVA: 0x77D6528 Offset: 0x77D6528 VA: 0x77D6528
	public void SetRepItem(string entityID, long propID, int itemValue, RepItemModifyType mType = 0) { }

	[IDTag(8)]
	// RVA: 0x77D6660 Offset: 0x77D6660 VA: 0x77D6660
	public void SetRepItem(string entityID, long propID, long itemValue, RepItemModifyType mType = 0) { }

	[IDTag(2)]
	// RVA: 0x77D6798 Offset: 0x77D6798 VA: 0x77D6798
	public void SetRepItem(string entityID, long propID, float itemValue, RepItemModifyType mType = 0) { }

	[IDTag(9)]
	// RVA: 0x77D68D0 Offset: 0x77D68D0 VA: 0x77D68D0
	public void SetRepItem(UGCEntityRepDataItem repItem, float itemValue, RepItemModifyType mType = 0, bool skipLegalityCheck = false) { }

	[IDTag(4)]
	// RVA: 0x77D6C04 Offset: 0x77D6C04 VA: 0x77D6C04
	public void SetRepItem(string entityID, long propID, Vector2 itemValue, RepItemModifyType mType = 0) { }

	[IDTag(0)]
	// RVA: 0x77D6D48 Offset: 0x77D6D48 VA: 0x77D6D48
	public void SetRepItem(string entityID, long propID, Vector3 itemValue, RepItemModifyType mType = 0) { }

	[IDTag(3)]
	// RVA: 0x77D6EA4 Offset: 0x77D6EA4 VA: 0x77D6EA4
	public void SetRepItem(string entityID, long propID, Quaternion itemValue, RepItemModifyType mType = 0) { }

	[IDTag(10)]
	// RVA: 0x77D700C Offset: 0x77D700C VA: 0x77D700C
	public void SetRepItem(string entityID, long propID, UGCVarValueDataV2 itemValue, RepItemModifyType mType = 0) { }

	// RVA: -1 Offset: -1
	public void SetRepItem<T>(string entityID, long propID, T itemValue, RepItemModifyType mType = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79C2594 Offset: 0x79C2594 VA: 0x79C2594
	|-UGCEntityDataStore.SetRepItem<object>
	*/

	[IDTag(6)]
	// RVA: 0x77D649C Offset: 0x77D649C VA: 0x77D649C
	private void SetRepItem(UGCEntityRepDataItem repItem, UGCSimpleValue itemValue, RepItemModifyType mType = 0) { }

	[IDTag(5)]
	// RVA: 0x77D69E0 Offset: 0x77D69E0 VA: 0x77D69E0
	private void SetRepItem(UGCEntityRepDataItem repItem, UGCSimpleValue itemValue, RepItemModifyType mType, bool skipLegalityCheck) { }

	// RVA: 0x77D72E8 Offset: 0x77D72E8 VA: 0x77D72E8
	private bool CanClientModifyRemoteRepItem(UGCEntityRepDataItem repItem) { }

	[IDTag(1)]
	// RVA: 0x77D79E8 Offset: 0x77D79E8 VA: 0x77D79E8
	public void SetRepItemSkipSyncState(EntityIndex entityIndex, long propID, bool skipSync) { }

	[IDTag(0)]
	// RVA: 0x77D7A84 Offset: 0x77D7A84 VA: 0x77D7A84
	public void SetRepItemSkipSyncState(string entityID, long propID, bool skipSync) { }

	// RVA: 0x77D74A8 Offset: 0x77D74A8 VA: 0x77D74A8
	private void SetRelatedTRSRepItemFlag(string entityID, long propID, bool syncState) { }

	[IDTag(1)]
	// RVA: 0x77D7B30 Offset: 0x77D7B30 VA: 0x77D7B30
	private void _SetRepItem(string entityID, long propID, UGCEntityRepDataItem repItem, UGCSimpleValue value) { }

	[IDTag(0)]
	// RVA: 0x77D75E0 Offset: 0x77D75E0 VA: 0x77D75E0
	private void _SetRepItem(string entityID, long propID, UGCEntityRepDataItem repItem, UGCSimpleValue value, bool skipLegalityCheck) { }

	// RVA: 0x77D7CA8 Offset: 0x77D7CA8 VA: 0x77D7CA8
	public bool HasRepItem(string entityID, int propID) { }

	// RVA: 0x77D4DA0 Offset: 0x77D4DA0 VA: 0x77D4DA0
	public UGCSimpleValue GetRepItemNoGC(string entityID, long propID, bool forceDataDriven = false) { }

	// RVA: 0x77D7DD8 Offset: 0x77D7DD8 VA: 0x77D7DD8
	public UGCSimpleValue GetValueFromRepItemNoGC(string entityID, long propID) { }

	// RVA: 0x77D7ECC Offset: 0x77D7ECC VA: 0x77D7ECC
	public bool ShouldSkipSyncTheRepItem(UGCEntityRepDataItem dirtyItem) { }

	// RVA: 0x77D806C Offset: 0x77D806C VA: 0x77D806C
	public void RegisterSyncDirtyItem(string ugcEntityID, UGCEntityRepDataItem dirtyItem) { }

	// RVA: 0x77D84AC Offset: 0x77D84AC VA: 0x77D84AC
	public void OnPostTickEventHandle() { }

	// RVA: 0x77D9444 Offset: 0x77D9444 VA: 0x77D9444
	public bool AddDispatch2ServerEvent(string entityID, long eventType, object[] args) { }

	// RVA: 0x77D8F94 Offset: 0x77D8F94 VA: 0x77D8F94
	private void FlushDispatch2ServerEvents() { }

	// RVA: 0x77D97E0 Offset: 0x77D97E0 VA: 0x77D97E0
	private void SendDispatch2ServerBatch(List<FGKOEGNKFBE> batchParams, int bytesCount, string codeID = "") { }

	// RVA: 0x77D9994 Offset: 0x77D9994 VA: 0x77D9994
	public void UpdateFromTRSVector3(string entityID, int propID, Vector3 newValue) { }

	// RVA: 0x77D9A70 Offset: 0x77D9A70 VA: 0x77D9A70
	public void UpdateFromTRSQuaternion(string entityID, int propID, Quaternion newValue) { }

	// RVA: 0x77D9B58 Offset: 0x77D9B58 VA: 0x77D9B58
	public void RegisterEntityChangeEvent(string entityID, Action<string> handler) { }

	// RVA: 0x77D9CC4 Offset: 0x77D9CC4 VA: 0x77D9CC4
	public void UnRegisterEntityChangeEvent(string entityID, Action<string> handler) { }

	// RVA: 0x77D9E10 Offset: 0x77D9E10 VA: 0x77D9E10
	public void RegisterAddEntityEvent(Action<string, string> handler) { }

	// RVA: 0x77D9F10 Offset: 0x77D9F10 VA: 0x77D9F10
	public void UnRegisterAddEntityEvent(Action<string, string> handler) { }

	// RVA: 0x77DA010 Offset: 0x77DA010 VA: 0x77DA010
	public void RegisterRemoveEntityEvent(Action<string, string> handler) { }

	// RVA: 0x77DA110 Offset: 0x77DA110 VA: 0x77DA110
	public void UnRegisterRemoveEntityEvent(Action<string, string> handler) { }

	// RVA: 0x77DA210 Offset: 0x77DA210 VA: 0x77DA210
	public void RegisterTheCmptAddEntityEvent(DCJIINBALOC cmptType, Action<string> handler) { }

	// RVA: 0x77DA35C Offset: 0x77DA35C VA: 0x77DA35C
	public void UnRegisterTheCmptAddEntityEvent(DCJIINBALOC cmptType, Action<string> handler) { }

	// RVA: 0x77DA4A8 Offset: 0x77DA4A8 VA: 0x77DA4A8
	public void RegisterTheCmptRemoveEntityEvent(DCJIINBALOC cmptType, Action<string> handler) { }

	// RVA: 0x77DA5F4 Offset: 0x77DA5F4 VA: 0x77DA5F4
	public void UnRegisterTheCmptRemoveEntityEvent(DCJIINBALOC cmptType, Action<string> handler) { }

	// RVA: 0x77DA740 Offset: 0x77DA740 VA: 0x77DA740
	public void RegisterTheCmptEntityEvent(DCJIINBALOC cmptType, Action<string> addHandler, Action<string> removeHandler) { }

	// RVA: 0x77DA7EC Offset: 0x77DA7EC VA: 0x77DA7EC
	public void UnRegisterTheCmptEntityEvent(DCJIINBALOC cmptType, Action<string> addHandler, Action<string> removeHandler) { }

	// RVA: 0x77DA898 Offset: 0x77DA898 VA: 0x77DA898
	public void RegisterRepItemChangeEvent(string entityID, Action<long, UGCSimpleValue> handler) { }

	// RVA: 0x77DA9F8 Offset: 0x77DA9F8 VA: 0x77DA9F8
	public void UnRegisterRepItemChangeEvent(string entityID, Action<long, UGCSimpleValue> handler) { }

	// RVA: 0x77DAB58 Offset: 0x77DAB58 VA: 0x77DAB58
	public void RegisterAOIVisibleChangeEvent(string entityID, Action<bool> handler) { }

	// RVA: 0x77DACB8 Offset: 0x77DACB8 VA: 0x77DACB8
	public void UnRegisterAOIVisibleChangeEvent(string entityID, Action<bool> handler) { }

	// RVA: 0x77DAE18 Offset: 0x77DAE18 VA: 0x77DAE18
	public void DispatchAOIVisibleChanged(string entityID, bool visiable) { }

	// RVA: 0x77D83D4 Offset: 0x77D83D4 VA: 0x77D83D4
	public void DispatchEntityChanged(string entityID) { }

	// RVA: 0x77D30AC Offset: 0x77D30AC VA: 0x77D30AC
	public void DispatchEntityPropertyChanged(string entityID, long propID, IUGCValue newVal) { }

	// RVA: 0x77DAF10 Offset: 0x77DAF10 VA: 0x77DAF10
	public void NotifyListChanged(object listValue) { }

	// RVA: 0x77DAFE4 Offset: 0x77DAFE4 VA: 0x77DAFE4
	public void RegisterListDirtyNotify(UGCEntityRepDataItem repItem, object listValue) { }

	// RVA: 0x77D3D60 Offset: 0x77D3D60 VA: 0x77D3D60
	public void UnregisterListDirtyNotify(UGCEntityRepDataItem repItem, object listValue) { }

	// RVA: 0x77DB1E0 Offset: 0x77DB1E0 VA: 0x77DB1E0
	private void OnListDirtyNotify(string entityID, long propID, object value) { }

	// RVA: 0x77D89C0 Offset: 0x77D89C0 VA: 0x77D89C0
	private void FlushListDirty() { }

	// RVA: 0x77D2EBC Offset: 0x77D2EBC VA: 0x77D2EBC
	private void DispatchEntityCreated(string archTypeID, string entityID) { }

	// RVA: 0x77D31EC Offset: 0x77D31EC VA: 0x77D31EC
	private void DispatchEntityRemoved(string archTypeID, string entityID) { }

	// RVA: 0x77DB35C Offset: 0x77DB35C VA: 0x77DB35C
	public bool NeedInitDSForOffline(string entityID) { }
}
