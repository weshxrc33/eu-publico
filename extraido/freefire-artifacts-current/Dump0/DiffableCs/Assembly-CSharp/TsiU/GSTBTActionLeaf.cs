// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public abstract class GSTBTActionLeaf : TBTActionLeaf, IGSTBTAction // TypeDefIndex: 2528
{

	// Fields
	protected bool m_IsOpen; // 0x28

	// Methods

	// RVA: 0x232C06C Offset: 0x232C06C VA: 0x232C06C Slot: 4
	public override int Update(TBTWorkingData wData) { }

	// RVA: 0x232C1B0 Offset: 0x232C1B0 VA: 0x232C1B0 Slot: 13
	protected virtual void OnOpen(TBTWorkingData wData) { }

	// RVA: 0x232C1B4 Offset: 0x232C1B4 VA: 0x232C1B4 Slot: 14
	protected virtual void OnClose(TBTWorkingData wData) { }

	// RVA: 0x232C118 Offset: 0x232C118 VA: 0x232C118 Slot: 11
	public void Open(TBTWorkingData wData) { }

	// RVA: 0x232C15C Offset: 0x232C15C VA: 0x232C15C Slot: 12
	public void Close(TBTWorkingData wData) { }

	// RVA: 0x232C1B8 Offset: 0x232C1B8 VA: 0x232C1B8
	protected void .ctor() { }
}
