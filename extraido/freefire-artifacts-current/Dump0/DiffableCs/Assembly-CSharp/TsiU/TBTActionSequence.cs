// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionSequence : TBTAction // TypeDefIndex: 2560
{

	// Fields
	private bool _continueIfErrorOccors; // 0x28

	// Methods

	// RVA: 0x241A6AC Offset: 0x241A6AC VA: 0x241A6AC
	public void .ctor() { }

	// RVA: 0x241A724 Offset: 0x241A724 VA: 0x241A724
	public TBTActionSequence SetContinueIfErrorOccors(bool v) { }

	// RVA: 0x241A72C Offset: 0x241A72C VA: 0x241A72C Slot: 5
	protected override bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x241A8A8 Offset: 0x241A8A8 VA: 0x241A8A8 Slot: 6
	protected override int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x241A9FC Offset: 0x241A9FC VA: 0x241A9FC Slot: 7
	protected override void onTransition(TBTWorkingData wData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TBTActionSequenceContext : TBTActionContext // TypeDefIndex: 2559
{

	// Fields
	internal int currentSelectedIndex; // 0x10

	// Methods

	// RVA: 0x241AABC Offset: 0x241AABC VA: 0x241AABC
	public void .ctor() { }
}
