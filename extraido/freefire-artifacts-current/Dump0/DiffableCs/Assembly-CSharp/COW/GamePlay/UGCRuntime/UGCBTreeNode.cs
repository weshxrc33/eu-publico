// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCBTreeNode : IUGCBTreeNode, IBridgingEntity // TypeDefIndex: 38435
{

	// Fields
	private readonly UGCRuntime m_UGCRuntime; // 0x10
	private readonly TBTAction m_Node; // 0x18
	private readonly UGCBtNodeData m_NodeData; // 0x20
	private readonly UGCBTreeBlackboard m_Blackboard; // 0x28
	private string m_UGCEntityID; // 0x30
	private UGCLogicEntity m_UGCEntity; // 0x38

	// Methods

	// RVA: 0x6FDEBC4 Offset: 0x6FDEBC4 VA: 0x6FDEBC4
	public void .ctor(UGCRuntime ugcRuntime, UGCBTreeBlackboard blackboard, TBTAction node, UGCBtNodeData nodeData) { }

	// RVA: 0x6FE08E4 Offset: 0x6FE08E4 VA: 0x6FE08E4 Slot: 4
	public TBTAction GetNode() { }

	// RVA: 0x6FE0944 Offset: 0x6FE0944 VA: 0x6FE0944 Slot: 5
	public void AddChild(IUGCBTreeNode child) { }

	// RVA: 0x6FE0A68 Offset: 0x6FE0A68 VA: 0x6FE0A68 Slot: 9
	public void OnLogicEntityDestroy() { }

	// RVA: 0x6FE0B9C Offset: 0x6FE0B9C VA: 0x6FE0B9C Slot: 10
	public object GetParam(string key) { }

	// RVA: 0x6FE0C0C Offset: 0x6FE0C0C VA: 0x6FE0C0C Slot: 7
	public int Tick() { }

	// RVA: 0x6FE0C9C Offset: 0x6FE0C9C VA: 0x6FE0C9C Slot: 8
	public void InterruptCurrent() { }

	// RVA: 0x6FE0D14 Offset: 0x6FE0D14 VA: 0x6FE0D14 Slot: 6
	public bool Check() { }

	// RVA: 0x6FE0D8C Offset: 0x6FE0D8C VA: 0x6FE0D8C Slot: 11
	public int BridgingTypeID() { }

	// RVA: 0x6FE0718 Offset: 0x6FE0718 VA: 0x6FE0718 Slot: 12
	public string UGCEntityID() { }

	// RVA: 0x6FE0DEC Offset: 0x6FE0DEC VA: 0x6FE0DEC Slot: 13
	public void OnLogicEntityCreated(string entityID) { }

	// RVA: 0x6FE0E50 Offset: 0x6FE0E50 VA: 0x6FE0E50 Slot: 14
	public IUGCValue BridgingPropGetter(long bridgingProp) { }

	// RVA: 0x6FE0EB8 Offset: 0x6FE0EB8 VA: 0x6FE0EB8 Slot: 15
	public bool BridgingPropSetter(long bridgingProp, UGCSimpleValue value) { }
}
