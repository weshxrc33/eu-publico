// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBTActionGSSelector : GSTBTAction // TypeDefIndex: 2530
{

	// Methods

	// RVA: 0x232C1C0 Offset: 0x232C1C0 VA: 0x232C1C0
	public void .ctor() { }

	// RVA: 0x232C1CC Offset: 0x232C1CC VA: 0x232C1CC Slot: 5
	protected override bool onEvaluate(TBTWorkingData wData) { }

	// RVA: 0x232C2D0 Offset: 0x232C2D0 VA: 0x232C2D0 Slot: 6
	protected override int onUpdate(TBTWorkingData wData) { }

	// RVA: 0x232C418 Offset: 0x232C418 VA: 0x232C418 Slot: 7
	protected override void onTransition(TBTWorkingData wData) { }

	// RVA: 0x232C4C0 Offset: 0x232C4C0 VA: 0x232C4C0 Slot: 11
	protected override void OnClose(TBTWorkingData wData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TBTActionGSSelectorContext : TBTActionContext // TypeDefIndex: 2529
{

	// Fields
	internal int currentSelectedIndex; // 0x10
	internal int lastSelectedIndex; // 0x14

	// Methods

	// RVA: 0x232C5F0 Offset: 0x232C5F0 VA: 0x232C5F0
	public void .ctor() { }
}
