// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public abstract class GSTBTAction : TBTAction, IGSTBTAction // TypeDefIndex: 2527
{

	// Fields
	protected bool m_IsOpen; // 0x28

	// Methods

	// RVA: 0x232BF28 Offset: 0x232BF28 VA: 0x232BF28
	protected void .ctor(int maxChildCount) { }

	// RVA: 0x232BF30 Offset: 0x232BF30 VA: 0x232BF30 Slot: 4
	public override int Update(TBTWorkingData wData) { }

	// RVA: 0x232C064 Offset: 0x232C064 VA: 0x232C064 Slot: 10
	protected virtual void OnOpen(TBTWorkingData wData) { }

	// RVA: 0x232C068 Offset: 0x232C068 VA: 0x232C068 Slot: 11
	protected virtual void OnClose(TBTWorkingData wData) { }

	// RVA: 0x232BFD4 Offset: 0x232BFD4 VA: 0x232BFD4 Slot: 8
	public void Open(TBTWorkingData wData) { }

	// RVA: 0x232C014 Offset: 0x232C014 VA: 0x232C014 Slot: 9
	public void Close(TBTWorkingData wData) { }
}
