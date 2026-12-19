// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLogicEntity // TypeDefIndex: 38319
{

	// Fields
	public UGCLogicEntityInternal internalEntity; // 0x10
	private UGCLogicEntityLinkInfo linkInfo; // 0x18
	private bool isLink; // 0x20
	private bool isRemote; // 0x21
	private uint attribute; // 0x24

	// Properties
	public bool IsRemote { get; set; }
	public uint Attribute { get; }

	// Methods

	// RVA: 0x6F69B80 Offset: 0x6F69B80 VA: 0x6F69B80
	public bool get_IsRemote() { }

	// RVA: 0x6F69BD8 Offset: 0x6F69BD8 VA: 0x6F69BD8
	public void set_IsRemote(bool value) { }

	// RVA: 0x6F69C38 Offset: 0x6F69C38 VA: 0x6F69C38
	public uint get_Attribute() { }

	// RVA: 0x6F69C90 Offset: 0x6F69C90 VA: 0x6F69C90
	public UGCLogicEntity Create(UGCRuntime ugcRuntime, uint entityIndex, string entityID, string archerTypeID) { }

	// RVA: 0x6F69DD4 Offset: 0x6F69DD4 VA: 0x6F69DD4
	public UGCLogicEntity CreateForLink(UGCRuntime ugcRuntime, string entityRefID, long[] componentsRefID) { }

	// RVA: 0x6F69EDC Offset: 0x6F69EDC VA: 0x6F69EDC
	public UGCLogicEntity CreateLinkForTarget(UGCRuntime ugcRuntime, string targetEntityID, UGCLogicEntity prefabEntity) { }

	// RVA: 0x6F69FE4 Offset: 0x6F69FE4 VA: 0x6F69FE4
	public bool HasLinked() { }

	// RVA: 0x6F6A0D0 Offset: 0x6F6A0D0 VA: 0x6F6A0D0 Slot: 3
	public override string ToString() { }

	// RVA: 0x6F6A1BC Offset: 0x6F6A1BC VA: 0x6F6A1BC
	public void Awake() { }

	// RVA: 0x6F6A23C Offset: 0x6F6A23C VA: 0x6F6A23C
	public void Destroy() { }

	// RVA: 0x6F6A2BC Offset: 0x6F6A2BC VA: 0x6F6A2BC
	public bool IsEnable() { }

	// RVA: 0x6F6A33C Offset: 0x6F6A33C VA: 0x6F6A33C
	public bool IsAwoken() { }

	// RVA: 0x6F6A3C8 Offset: 0x6F6A3C8 VA: 0x6F6A3C8
	public bool IsDestroyed() { }

	// RVA: 0x6F6A454 Offset: 0x6F6A454 VA: 0x6F6A454
	public void OnTickEventHandle() { }

	// RVA: 0x6F6A4DC Offset: 0x6F6A4DC VA: 0x6F6A4DC
	public void OnFixedTickEventHandle() { }

	// RVA: 0x6F6A564 Offset: 0x6F6A564 VA: 0x6F6A564
	public UGCEventBus EventBus() { }

	// RVA: 0x6F6A5E8 Offset: 0x6F6A5E8 VA: 0x6F6A5E8
	public EntityIndex EntityIndex() { }

	// RVA: 0x6F6A6C4 Offset: 0x6F6A6C4 VA: 0x6F6A6C4
	public string UGCEntityID() { }

	// RVA: 0x6F69924 Offset: 0x6F69924 VA: 0x6F69924
	public string ArchTypeID() { }

	// RVA: 0x6F6A788 Offset: 0x6F6A788 VA: 0x6F6A788
	public void ChangeArchTypeID(string newArchTypeID) { }

	// RVA: 0x6F6A830 Offset: 0x6F6A830 VA: 0x6F6A830
	public bool HasComponent(long[] typeIDs) { }

	// RVA: 0x6F6A9E0 Offset: 0x6F6A9E0 VA: 0x6F6A9E0
	private bool AddComponentCheck(long typeID, List<long> results, bool customOnly) { }

	// RVA: 0x6F6AE3C Offset: 0x6F6AE3C VA: 0x6F6AE3C
	public Tuple2<List<long>, bool> AddComponent(long typeID, bool customOnly = true) { }

	// RVA: 0x6F6B11C Offset: 0x6F6B11C VA: 0x6F6B11C
	public bool RemoveComponent(long typeID, bool customOnly = true) { }

	[IDTag(1)]
	// RVA: 0x6F6B30C Offset: 0x6F6B30C VA: 0x6F6B30C
	public void SetRepItem(long propID, bool value) { }

	[IDTag(2)]
	// RVA: 0x6F6B53C Offset: 0x6F6B53C VA: 0x6F6B53C
	public void SetRepItem(long propID, int value) { }

	[IDTag(7)]
	// RVA: 0x6F6B60C Offset: 0x6F6B60C VA: 0x6F6B60C
	public void SetRepItem(long propID, float value) { }

	[IDTag(8)]
	// RVA: 0x6F6B6F4 Offset: 0x6F6B6F4 VA: 0x6F6B6F4
	public void SetRepItem(long propID, long value) { }

	[IDTag(9)]
	// RVA: 0x6F6B7CC Offset: 0x6F6B7CC VA: 0x6F6B7CC
	public void SetRepItem(long propID, Vector2 value) { }

	[IDTag(0)]
	// RVA: 0x6F6B8C0 Offset: 0x6F6B8C0 VA: 0x6F6B8C0
	public void SetRepItem(long propID, Vector3 value) { }

	[IDTag(4)]
	// RVA: 0x6F6B9C8 Offset: 0x6F6B9C8 VA: 0x6F6B9C8
	public void SetRepItem(long propID, Quaternion value) { }

	[IDTag(3)]
	// RVA: 0x6F6BADC Offset: 0x6F6BADC VA: 0x6F6BADC
	public void SetRepItem(long propID, List<float> value) { }

	[IDTag(10)]
	// RVA: 0x6F6BBD4 Offset: 0x6F6BBD4 VA: 0x6F6BBD4
	public void SetRepItem(long propID, List<object> value) { }

	[IDTag(6)]
	// RVA: 0x6F6BCD4 Offset: 0x6F6BCD4 VA: 0x6F6BCD4
	public void SetRepItem(long propID, UGCLogicEntity value) { }

	[IDTag(5)]
	// RVA: 0x6F6BDD4 Offset: 0x6F6BDD4 VA: 0x6F6BDD4
	public void SetRepItem(long propID, string value) { }

	// RVA: 0x6F6BECC Offset: 0x6F6BECC VA: 0x6F6BECC
	public UGCSimpleValue GetRepItemNoGC(long propID, bool forceDataDriven = false) { }

	// RVA: 0x6F69888 Offset: 0x6F69888 VA: 0x6F69888
	public long EntityBridgingType() { }

	// RVA: 0x6F6BFF4 Offset: 0x6F6BFF4 VA: 0x6F6BFF4
	public void SetEntityBridgingType(long bridgingType) { }

	// RVA: 0x6F6C084 Offset: 0x6F6C084 VA: 0x6F6C084
	public void SetBridgingEntity(IBridgingEntity bridgingEntity) { }

	// RVA: 0x6F6C1B4 Offset: 0x6F6C1B4 VA: 0x6F6C1B4
	public IBridgingEntity ToBridgingEntity() { }

	// RVA: 0x6F6C304 Offset: 0x6F6C304 VA: 0x6F6C304
	public void AddGraph(BKLCNOOFKHN graphData) { }

	// RVA: 0x6F6C3AC Offset: 0x6F6C3AC VA: 0x6F6C3AC
	public bool ExistGraph(string graphID) { }

	// RVA: 0x6F6C438 Offset: 0x6F6C438 VA: 0x6F6C438
	public IUGCGraph GetGraph(string graphID) { }

	// RVA: 0x6F6C4D0 Offset: 0x6F6C4D0 VA: 0x6F6C4D0
	public void RemoveGraph(string graphID) { }

	// RVA: 0x6F6C55C Offset: 0x6F6C55C VA: 0x6F6C55C
	public void RemoveAllGraph() { }

	// RVA: 0x6F6C5E4 Offset: 0x6F6C5E4 VA: 0x6F6C5E4
	public List<BKLCNOOFKHN> GetAllGraphData() { }

	// RVA: 0x6F6C668 Offset: 0x6F6C668 VA: 0x6F6C668
	public bool HasGraphs() { }

	// RVA: 0x6F6C6E8 Offset: 0x6F6C6E8 VA: 0x6F6C6E8
	public bool GetGraphPropertyType(string graphID, string propertyID, out DCJIINBALOC pType) { }

	// RVA: 0x6F6C7AC Offset: 0x6F6C7AC VA: 0x6F6C7AC
	public bool GetGraphPropertyBool(string graphID, string propertyID) { }

	// RVA: 0x6F6C85C Offset: 0x6F6C85C VA: 0x6F6C85C
	public int GetGraphPropertyInt(string graphID, string propertyID) { }

	// RVA: 0x6F6C90C Offset: 0x6F6C90C VA: 0x6F6C90C
	public long GetGraphPropertyInt64(string graphID, string propertyID) { }

	// RVA: 0x6F6C9C0 Offset: 0x6F6C9C0 VA: 0x6F6C9C0
	public float GetGraphPropertyFloat(string graphID, string propertyID) { }

	// RVA: 0x6F6CA74 Offset: 0x6F6CA74 VA: 0x6F6CA74
	public Vector2 GetGraphPropertyVec2(string graphID, string propertyID) { }

	// RVA: 0x6F6CB58 Offset: 0x6F6CB58 VA: 0x6F6CB58
	public Vector3 GetGraphPropertyVec3(string graphID, string propertyID) { }

	[IDTag(0)]
	// RVA: 0x6F6CC40 Offset: 0x6F6CC40 VA: 0x6F6CC40
	public void SetGraphProperty(string graphID, string propertyID, object value) { }

	[IDTag(1)]
	// RVA: 0x6F6CCFC Offset: 0x6F6CCFC VA: 0x6F6CCFC
	public void SetGraphProperty(string graphID, string propertyID, bool value) { }

	[IDTag(2)]
	// RVA: 0x6F6CDB8 Offset: 0x6F6CDB8 VA: 0x6F6CDB8
	public void SetGraphProperty(string graphID, string propertyID, int value) { }

	[IDTag(3)]
	// RVA: 0x6F6CE74 Offset: 0x6F6CE74 VA: 0x6F6CE74
	public void SetGraphProperty(string graphID, string propertyID, long value) { }

	[IDTag(4)]
	// RVA: 0x6F6CF30 Offset: 0x6F6CF30 VA: 0x6F6CF30
	public void SetGraphProperty(string graphID, string propertyID, float value) { }

	[IDTag(5)]
	// RVA: 0x6F6CFFC Offset: 0x6F6CFFC VA: 0x6F6CFFC
	public void SetGraphProperty(string graphID, string propertyID, Vector2 value) { }

	[IDTag(6)]
	// RVA: 0x6F6D0D4 Offset: 0x6F6D0D4 VA: 0x6F6D0D4
	public void SetGraphProperty(string graphID, string propertyID, Vector3 value) { }

	// RVA: 0x6F6D1C8 Offset: 0x6F6D1C8 VA: 0x6F6D1C8
	public void SetActive(bool activeSelf) { }

	// RVA: 0x6F6D4F0 Offset: 0x6F6D4F0 VA: 0x6F6D4F0
	private void _SetActiveParent(bool activeParent, UGCRuntime ugcRuntime, IUGCModuleTransform transformMgr) { }

	// RVA: 0x6F6D718 Offset: 0x6F6D718 VA: 0x6F6D718
	public void SetAttribute(uint attr) { }

	// RVA: 0x6F6D778 Offset: 0x6F6D778 VA: 0x6F6D778
	public bool HasAttribute(HINNLBGCGLN keyword) { }

	// RVA: 0x6F6D7E0 Offset: 0x6F6D7E0 VA: 0x6F6D7E0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x6F6D948 Offset: 0x6F6D948 VA: 0x6F6D948 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x6F6D9CC Offset: 0x6F6D9CC VA: 0x6F6D9CC
	public void UnRegisterHandler(long eventType, UGCEventVariadicHandle handle) { }

	// RVA: 0x6F6DA78 Offset: 0x6F6DA78 VA: 0x6F6DA78
	public void RegisterHandler(long eventType, UGCEventVariadicHandle handle) { }

	// RVA: 0x6F6DB1C Offset: 0x6F6DB1C VA: 0x6F6DB1C
	public ScriptScope GetScope(string graphID) { }

	// RVA: 0x6F6DC2C Offset: 0x6F6DC2C VA: 0x6F6DC2C
	public HJOMBGEIKCP GetFunction(string graphID, string funcID) { }

	// RVA: 0x6F6DCC4 Offset: 0x6F6DCC4 VA: 0x6F6DCC4
	public void .ctor() { }

	// RVA: 0x6F6DCCC Offset: 0x6F6DCCC VA: 0x6F6DCCC
	public string <>iFixBaseProxy_ToString() { }

	// RVA: 0x6F6DCD4 Offset: 0x6F6DCD4 VA: 0x6F6DCD4
	public bool <>iFixBaseProxy_Equals(object P0) { }

	// RVA: 0x6F6DCDC Offset: 0x6F6DCDC VA: 0x6F6DCDC
	public int <>iFixBaseProxy_GetHashCode() { }
}
