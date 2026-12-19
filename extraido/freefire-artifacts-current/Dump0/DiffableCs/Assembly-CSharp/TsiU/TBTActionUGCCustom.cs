// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionUGCCustom : GSTBTActionLeaf, IAttachUGCBTreeNode // TypeDefIndex: 2541
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x30
	private ScriptScope m_ScriptScope; // 0x38
	private HJOMBGEIKCP m_TickFunc; // 0x40
	private IIterator m_LastWaitFuncState; // 0x48
	private StackContext m_StackContext; // 0x50
	private List<UGCSimpleValue> m_ParamList; // 0x58
	private object[] m_UGCEventArgs; // 0x60
	private string m_EntityID; // 0x68
	private bool m_Debug; // 0x70

	// Methods

	// RVA: 0x2417838 Offset: 0x2417838 VA: 0x2417838 Slot: 8
	protected override void onEnter(TBTWorkingData wData) { }

	// RVA: 0x241785C Offset: 0x241785C VA: 0x241785C Slot: 10
	protected override void onExit(TBTWorkingData wData, int runningStatus) { }

	// RVA: 0x2417880 Offset: 0x2417880 VA: 0x2417880 Slot: 9
	protected override int onExecute(TBTWorkingData wData) { }

	// RVA: 0x2417A04 Offset: 0x2417A04 VA: 0x2417A04 Slot: 15
	public void InitUGC(UGCRuntime ugcRuntime, UGCBtNodeData nodeData, UGCBTreeBlackboard blackboard, string entityID) { }

	// RVA: 0x2418068 Offset: 0x2418068 VA: 0x2418068 Slot: 16
	public void OnNodeDestroy() { }

	// RVA: 0x24180C8 Offset: 0x24180C8 VA: 0x24180C8
	public void .ctor() { }
}
