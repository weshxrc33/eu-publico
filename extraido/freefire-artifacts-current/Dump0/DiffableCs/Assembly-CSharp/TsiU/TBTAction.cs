// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public abstract class TBTAction : TBTTreeNode // TypeDefIndex: 2548
{

	// Fields
	private static int sUNIQUEKEY; // 0x0
	protected int _uniqueKey; // 0x1C
	protected TBTPrecondition _precondition; // 0x20

	// Methods

	// RVA: 0x2418F14 Offset: 0x2418F14 VA: 0x2418F14
	private static int genUniqueKey() { }

	// RVA: 0x2418F70 Offset: 0x2418F70 VA: 0x2418F70
	public void .ctor(int maxChildCount) { }

	// RVA: 0x24190B4 Offset: 0x24190B4 VA: 0x24190B4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2416BCC Offset: 0x2416BCC VA: 0x2416BCC
	public bool Evaluate(TBTWorkingData wData) { }

	// RVA: 0x241917C Offset: 0x241917C VA: 0x241917C Slot: 4
	public virtual int Update(TBTWorkingData wData) { }

	// RVA: 0x24191B4 Offset: 0x24191B4 VA: 0x24191B4
	public void Transition(TBTWorkingData wData) { }

	// RVA: 0x24191EC Offset: 0x24191EC VA: 0x24191EC
	public TBTAction SetPrecondition(TBTPrecondition precondition) { }

	// RVA: 0x2419214 Offset: 0x2419214 VA: 0x2419214 Slot: 2
	public override int GetHashCode() { }

	// RVA: -1 Offset: -1
	protected T getContext<T>(TBTWorkingData wData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B5518 Offset: 0x79B5518 VA: 0x79B5518
	|-TBTAction.getContext<object>
	*/

	// RVA: 0x241921C Offset: 0x241921C VA: 0x241921C Slot: 5
	protected virtual bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x2419224 Offset: 0x2419224 VA: 0x2419224 Slot: 6
	protected virtual int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x241922C Offset: 0x241922C VA: 0x241922C Slot: 7
	protected virtual void onTransition(TBTWorkingData wData) { }
}
