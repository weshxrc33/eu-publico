// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTCondUGCCustom : GSTBTActionLeaf, IAttachUGCBTreeNode // TypeDefIndex: 2546
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x30
	private ScriptScope m_ScriptScope; // 0x38
	private HJOMBGEIKCP m_CheckFunc; // 0x40
	private StackContext m_StackContext; // 0x48
	private List<UGCSimpleValue> m_ParamList; // 0x50
	private bool m_Debug; // 0x58

	// Methods

	// RVA: 0x24187C0 Offset: 0x24187C0 VA: 0x24187C0 Slot: 5
	protected override bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x241894C Offset: 0x241894C VA: 0x241894C Slot: 15
	public void InitUGC(UGCRuntime ugcRuntime, UGCBtNodeData nodeData, UGCBTreeBlackboard blackboard, string entityID) { }

	// RVA: 0x2418EAC Offset: 0x2418EAC VA: 0x2418EAC Slot: 16
	public void OnNodeDestroy() { }

	// RVA: 0x2418F0C Offset: 0x2418F0C VA: 0x2418F0C
	public void .ctor() { }
}
