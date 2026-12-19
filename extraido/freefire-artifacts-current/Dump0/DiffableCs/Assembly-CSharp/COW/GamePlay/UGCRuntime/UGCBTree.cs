// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCBTree : IUGCBTree, IBridgingEntity // TypeDefIndex: 38433
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private string m_UGCEntityID; // 0x18
	private string m_AttachableEntityID; // 0x20
	private IUGCBTreeNode m_Root; // 0x28
	private UGCBTreeBlackboard m_Blackboard; // 0x30
	private Dictionary<string, IUGCBTreeNode> m_Nodes; // 0x38

	// Methods

	// RVA: 0x6FDD124 Offset: 0x6FDD124 VA: 0x6FDD124
	public UGCBTree Create(UGCRuntime ugcRuntime, UGCBtTreeData treeData, string attachableEntityID) { }

	// RVA: 0x6FDF630 Offset: 0x6FDF630 VA: 0x6FDF630 Slot: 11
	public int BridgingTypeID() { }

	// RVA: 0x6FDF794 Offset: 0x6FDF794 VA: 0x6FDF794 Slot: 12
	public string UGCEntityID() { }

	// RVA: 0x6FDF690 Offset: 0x6FDF690 VA: 0x6FDF690 Slot: 13
	public void OnLogicEntityCreated(string entityID) { }

	// RVA: 0x6FDF7F4 Offset: 0x6FDF7F4 VA: 0x6FDF7F4 Slot: 5
	public void OnLogicEntityDestroy() { }

	// RVA: 0x6FDFB8C Offset: 0x6FDFB8C VA: 0x6FDFB8C Slot: 14
	public IUGCValue BridgingPropGetter(long bridgingProp) { }

	// RVA: 0x6FDFBF4 Offset: 0x6FDFBF4 VA: 0x6FDFBF4 Slot: 15
	public bool BridgingPropSetter(long bridgingProp, UGCSimpleValue value) { }

	// RVA: 0x6FDFC6C Offset: 0x6FDFC6C VA: 0x6FDFC6C Slot: 8
	public void InterruptCurrent() { }

	// RVA: 0x6FDFD8C Offset: 0x6FDFD8C VA: 0x6FDFD8C Slot: 9
	public void SetBlackboardValue(string key, object value) { }

	// RVA: 0x6FDFFB8 Offset: 0x6FDFFB8 VA: 0x6FDFFB8 Slot: 10
	public IUGCValue GetBlackboardValue(string key) { }

	// RVA: 0x6FE0140 Offset: 0x6FE0140 VA: 0x6FE0140
	public void OnUGCPropertyChanged(long propID, IUGCValue value) { }

	// RVA: 0x6FE01B8 Offset: 0x6FE01B8 VA: 0x6FE01B8 Slot: 6
	public bool Check() { }

	// RVA: 0x6FE02DC Offset: 0x6FE02DC VA: 0x6FE02DC Slot: 4
	public bool IsEnabled() { }

	// RVA: 0x6FE03E0 Offset: 0x6FE03E0 VA: 0x6FE03E0 Slot: 7
	public void Tick() { }

	// RVA: 0x6FDEDCC Offset: 0x6FDEDCC VA: 0x6FDEDCC
	private void Initialize() { }

	// RVA: 0x6FDEEF0 Offset: 0x6FDEEF0 VA: 0x6FDEEF0
	private void LoadFromData(UGCBtTreeData data) { }

	// RVA: 0x6FDD11C Offset: 0x6FDD11C VA: 0x6FDD11C
	public void .ctor() { }
}
