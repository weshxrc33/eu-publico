// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionMaxTime : GSTBTAction, IAttachUGCBTreeNode // TypeDefIndex: 2538
{

	// Fields
	private int _maxTime; // 0x2C

	// Methods

	// RVA: 0x2416E60 Offset: 0x2416E60 VA: 0x2416E60
	public void .ctor() { }

	// RVA: 0x2416E8C Offset: 0x2416E8C VA: 0x2416E8C Slot: 5
	protected override bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x2416F94 Offset: 0x2416F94 VA: 0x2416F94 Slot: 6
	protected override int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x24170F0 Offset: 0x24170F0 VA: 0x24170F0 Slot: 12
	public void InitUGC(UGCRuntime ugcRuntime, UGCBtNodeData nodeData, UGCBTreeBlackboard blackboard, string entityID) { }

	// RVA: 0x2417174 Offset: 0x2417174 VA: 0x2417174 Slot: 13
	public void OnNodeDestroy() { }

	// RVA: 0x2417178 Offset: 0x2417178 VA: 0x2417178 Slot: 10
	protected override void OnOpen(TBTWorkingData wData) { }

	// RVA: 0x2417244 Offset: 0x2417244 VA: 0x2417244 Slot: 11
	protected override void OnClose(TBTWorkingData wData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TBTActionMaxTimeContext : TBTActionContext // TypeDefIndex: 2537
{

	// Fields
	internal long startTime; // 0x10

	// Methods

	// RVA: 0x2417388 Offset: 0x2417388 VA: 0x2417388
	public void .ctor() { }
}
