// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public abstract class TBTActionLeaf : TBTAction // TypeDefIndex: 2550
{

	// Fields
	private const int ACTION_READY = 0;
	private const int ACTION_RUNNING = 1;
	private const int ACTION_FINISHED = 2;

	// Methods

	// RVA: 0x2419230 Offset: 0x2419230 VA: 0x2419230
	public void .ctor() { }

	// RVA: 0x24192A4 Offset: 0x24192A4 VA: 0x24192A4 Slot: 6
	protected sealed override int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x24193E8 Offset: 0x24193E8 VA: 0x24193E8 Slot: 7
	protected sealed override void onTransition(TBTWorkingData wData) { }

	// RVA: -1 Offset: -1
	protected T getUserContexData<T>(TBTWorkingData wData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B56C0 Offset: 0x79B56C0 VA: 0x79B56C0
	|-TBTActionLeaf.getUserContexData<object>
	*/

	// RVA: 0x2417858 Offset: 0x2417858 VA: 0x2417858 Slot: 8
	protected virtual void onEnter(TBTWorkingData wData) { }

	// RVA: 0x2419488 Offset: 0x2419488 VA: 0x2419488 Slot: 9
	protected virtual int onExecute(TBTWorkingData wData) { }

	// RVA: 0x241787C Offset: 0x241787C VA: 0x241787C Slot: 10
	protected virtual void onExit(TBTWorkingData wData, int runningStatus) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TBTActionLeafContext : TBTActionContext // TypeDefIndex: 2549
{

	// Fields
	internal int status; // 0x10
	internal bool needExit; // 0x14
	private object _userData; // 0x18

	// Methods

	// RVA: -1 Offset: -1
	public T getUserData<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A02358 Offset: 0x7A02358 VA: 0x7A02358
	|-TBTActionLeaf.TBTActionLeafContext.getUserData<object>
	*/

	// RVA: 0x2419490 Offset: 0x2419490 VA: 0x2419490
	public void .ctor() { }
}
