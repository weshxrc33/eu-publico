// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionRepeater : GSTBTAction, IAttachUGCBTreeNode // TypeDefIndex: 2540
{

	// Fields
	private int _maxLoop; // 0x2C

	// Methods

	// RVA: 0x24173B0 Offset: 0x24173B0 VA: 0x24173B0
	public void .ctor() { }

	// RVA: 0x24173DC Offset: 0x24173DC VA: 0x24173DC Slot: 5
	protected override bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x24174E4 Offset: 0x24174E4 VA: 0x24174E4 Slot: 6
	protected override int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x2417644 Offset: 0x2417644 VA: 0x2417644 Slot: 12
	public void InitUGC(UGCRuntime ugcRuntime, UGCBtNodeData nodeData, UGCBTreeBlackboard blackboard, string entityID) { }

	// RVA: 0x24176C8 Offset: 0x24176C8 VA: 0x24176C8 Slot: 13
	public void OnNodeDestroy() { }

	// RVA: 0x24176CC Offset: 0x24176CC VA: 0x24176CC Slot: 11
	protected override void OnClose(TBTWorkingData wData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TBTActionRepeaterContext : TBTActionContext // TypeDefIndex: 2539
{

	// Fields
	internal int curLoop; // 0x10

	// Methods

	// RVA: 0x2417810 Offset: 0x2417810 VA: 0x2417810
	public void .ctor() { }
}
