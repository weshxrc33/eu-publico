// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionLoop : TBTAction // TypeDefIndex: 2552
{

	// Fields
	public const int INFINITY = -1;
	private int _loopCount; // 0x28

	// Methods

	// RVA: 0x24194C8 Offset: 0x24194C8 VA: 0x24194C8
	public void .ctor() { }

	// RVA: 0x2419544 Offset: 0x2419544 VA: 0x2419544
	public TBTActionLoop SetLoopCount(int count) { }

	// RVA: 0x241954C Offset: 0x241954C VA: 0x241954C Slot: 5
	protected override bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x24196F8 Offset: 0x24196F8 VA: 0x24196F8 Slot: 6
	protected override int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x2419834 Offset: 0x2419834 VA: 0x2419834 Slot: 7
	protected override void onTransition(TBTWorkingData wData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TBTActionLoopContext : TBTActionContext // TypeDefIndex: 2551
{

	// Fields
	internal int currentCount; // 0x10

	// Methods

	// RVA: 0x2419924 Offset: 0x2419924 VA: 0x2419924
	public void .ctor() { }
}
