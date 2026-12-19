// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLogicEntityInternal // TypeDefIndex: 38317
{

	// Fields
	internal EntityIndex entityIndex; // 0x10
	private UGCLogicEntity container; // 0x20
	private long entityBridgingType; // 0x28
	private string archTypeID; // 0x30
	private UGCEventBus eventbus; // 0x38
	internal UGCRuntime ugcRuntime; // 0x40
	private Dictionary<string, IUGCGraph> graphMap; // 0x48
	public bool hasAwaken; // 0x50
	private bool isEnableDirtyCheckCache; // 0x51
	public bool isDestroyed; // 0x52
	internal IBridgingEntity bridgingEntityCache; // 0x58
	private List<IUGCGraph> tickGraph; // 0x60
	private bool tickGraphDirty; // 0x68

	// Methods

	// RVA: 0x6F63DE4 Offset: 0x6F63DE4 VA: 0x6F63DE4
	public UGCLogicEntityInternal Create(UGCLogicEntity container, UGCRuntime ugcRuntime, EntityIndex entityIndex, string archerTypeID) { }

	// RVA: 0x6F63F94 Offset: 0x6F63F94 VA: 0x6F63F94
	public void Awake() { }

	// RVA: 0x6F646D0 Offset: 0x6F646D0 VA: 0x6F646D0
	public void Destroy() { }

	// RVA: 0x6F64E3C Offset: 0x6F64E3C VA: 0x6F64E3C
	public bool IsEnable() { }

	// RVA: 0x6F64E94 Offset: 0x6F64E94 VA: 0x6F64E94
	public void OnTickEventHandle() { }

	// RVA: 0x6F65468 Offset: 0x6F65468 VA: 0x6F65468
	public void OnVisualTickEventHandle() { }

	// RVA: 0x6F65590 Offset: 0x6F65590 VA: 0x6F65590
	public void OnFixedEventHandle() { }

	// RVA: 0x6F656A4 Offset: 0x6F656A4 VA: 0x6F656A4
	public void OnLateTickEventHandle() { }

	// RVA: 0x6F657B8 Offset: 0x6F657B8 VA: 0x6F657B8
	public void OnLateVisualTickEventHandle() { }

	// RVA: 0x6F653D0 Offset: 0x6F653D0 VA: 0x6F653D0
	public UGCEventBus EventBus() { }

	// RVA: 0x6F658E0 Offset: 0x6F658E0 VA: 0x6F658E0
	public string UGCEntityID() { }

	// RVA: 0x6F65940 Offset: 0x6F65940 VA: 0x6F65940
	public string ArchTypeID() { }

	// RVA: 0x6F65998 Offset: 0x6F65998 VA: 0x6F65998
	public void ChangeArchTypeID(string newArchTypeID) { }

	// RVA: 0x6F65A00 Offset: 0x6F65A00 VA: 0x6F65A00
	public long EntityBridgingType() { }

	// RVA: 0x6F65A58 Offset: 0x6F65A58 VA: 0x6F65A58
	public void SetEntityBridgingType(long bridgingType) { }

	// RVA: 0x6F65AB8 Offset: 0x6F65AB8 VA: 0x6F65AB8
	public void SetBridgingEntity(IBridgingEntity bridgingEntity) { }

	// RVA: 0x6F65B20 Offset: 0x6F65B20 VA: 0x6F65B20
	public void AddGraph(BKLCNOOFKHN graphData) { }

	// RVA: 0x6F66120 Offset: 0x6F66120 VA: 0x6F66120
	public IUGCGraph GetGraph(string graphID) { }

	// RVA: 0x6F66200 Offset: 0x6F66200 VA: 0x6F66200
	public bool ExistGraph(string graphID) { }

	// RVA: 0x6F662A0 Offset: 0x6F662A0 VA: 0x6F662A0
	public bool HasGraph() { }

	// RVA: 0x6F66334 Offset: 0x6F66334 VA: 0x6F66334
	public void RemoveGraph(string graphID) { }

	// RVA: 0x6F64874 Offset: 0x6F64874 VA: 0x6F64874
	public void RemoveAllGraph() { }

	// RVA: 0x6F66860 Offset: 0x6F66860 VA: 0x6F66860
	public List<BKLCNOOFKHN> GetAllGraphData() { }

	// RVA: 0x6F66C00 Offset: 0x6F66C00 VA: 0x6F66C00
	public bool GetGraphPropertyType(string graphID, string propertyID, out DCJIINBALOC pType) { }

	// RVA: 0x6F66ED8 Offset: 0x6F66ED8 VA: 0x6F66ED8
	public bool GetGraphPropertyBool(string graphID, string propertyID) { }

	// RVA: 0x6F6719C Offset: 0x6F6719C VA: 0x6F6719C
	public int GetGraphPropertyInt(string graphID, string propertyID) { }

	// RVA: 0x6F67460 Offset: 0x6F67460 VA: 0x6F67460
	public long GetGraphPropertyInt64(string graphID, string propertyID) { }

	// RVA: 0x6F67724 Offset: 0x6F67724 VA: 0x6F67724
	public float GetGraphPropertyFloat(string graphID, string propertyID) { }

	// RVA: 0x6F679E8 Offset: 0x6F679E8 VA: 0x6F679E8
	public Vector2 GetGraphPropertyVec2(string graphID, string propertyID) { }

	// RVA: 0x6F67D0C Offset: 0x6F67D0C VA: 0x6F67D0C
	public Vector3 GetGraphPropertyVec3(string graphID, string propertyID) { }

	[IDTag(0)]
	// RVA: 0x6F68020 Offset: 0x6F68020 VA: 0x6F68020
	public void SetGraphProperty(string graphID, string propertyID, object value) { }

	[IDTag(1)]
	// RVA: 0x6F682DC Offset: 0x6F682DC VA: 0x6F682DC
	public void SetGraphProperty(string graphID, string propertyID, bool value) { }

	[IDTag(2)]
	// RVA: 0x6F68598 Offset: 0x6F68598 VA: 0x6F68598
	public void SetGraphProperty(string graphID, string propertyID, int value) { }

	[IDTag(3)]
	// RVA: 0x6F68854 Offset: 0x6F68854 VA: 0x6F68854
	public void SetGraphProperty(string graphID, string propertyID, long value) { }

	[IDTag(4)]
	// RVA: 0x6F68B10 Offset: 0x6F68B10 VA: 0x6F68B10
	public void SetGraphProperty(string graphID, string propertyID, float value) { }

	[IDTag(5)]
	// RVA: 0x6F68DE4 Offset: 0x6F68DE4 VA: 0x6F68DE4
	public void SetGraphProperty(string graphID, string propertyID, Vector2 value) { }

	[IDTag(6)]
	// RVA: 0x6F690C4 Offset: 0x6F690C4 VA: 0x6F690C4
	public void SetGraphProperty(string graphID, string propertyID, Vector3 value) { }

	// RVA: 0x6F693C4 Offset: 0x6F693C4 VA: 0x6F693C4
	public void OnRepDataChangeHandler(long propID, UGCSimpleValue value) { }

	// RVA: 0x6F6449C Offset: 0x6F6449C VA: 0x6F6449C
	public void OnEnableChange() { }

	// RVA: 0x6F694FC Offset: 0x6F694FC VA: 0x6F694FC
	public void .ctor() { }
}
