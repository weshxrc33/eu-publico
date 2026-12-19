// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionWait : GSTBTActionLeaf, IAttachUGCBTreeNode // TypeDefIndex: 2545
{

	// Fields
	private int _waitTime; // 0x2C

	// Methods

	// RVA: 0x2418550 Offset: 0x2418550 VA: 0x2418550
	public void .ctor() { }

	// RVA: 0x2418578 Offset: 0x2418578 VA: 0x2418578 Slot: 9
	protected override int onExecute(TBTWorkingData wData) { }

	// RVA: 0x2418644 Offset: 0x2418644 VA: 0x2418644 Slot: 15
	public void InitUGC(UGCRuntime ugcRuntime, UGCBtNodeData nodeData, UGCBTreeBlackboard blackboard, string entityID) { }

	// RVA: 0x24186C8 Offset: 0x24186C8 VA: 0x24186C8 Slot: 16
	public void OnNodeDestroy() { }

	// RVA: 0x24186CC Offset: 0x24186CC VA: 0x24186CC Slot: 13
	protected override void OnOpen(TBTWorkingData wData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TBTActionWaitData // TypeDefIndex: 2544
{

	// Fields
	internal long startTime; // 0x10

	// Methods

	// RVA: 0x2418798 Offset: 0x2418798 VA: 0x2418798
	public void .ctor() { }
}
