// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditPublishedSlotInfo // TypeDefIndex: 13845
{

	// Fields
	private uint m_SlotId; // 0x10
	private string m_LongShareCode; // 0x18
	private uint m_SlotIdLocal; // 0x20
	public SceneEditSlotInfo ServerSlotInfo; // 0x28
	public int ReservedLocalSlotId; // 0x30
	public int MapRank; // 0x34

	// Properties
	public uint SlotId { get; set; }
	public string LongShareCode { get; set; }
	public uint SlotIdLocal { get; set; }

	// Methods

	// RVA: 0x6B50E08 Offset: 0x6B50E08 VA: 0x6B50E08
	public uint get_SlotId() { }

	// RVA: 0x6B50E7C Offset: 0x6B50E7C VA: 0x6B50E7C
	public void set_SlotId(uint value) { }

	// RVA: 0x6B50EE8 Offset: 0x6B50EE8 VA: 0x6B50EE8
	public string get_LongShareCode() { }

	// RVA: 0x6B50F58 Offset: 0x6B50F58 VA: 0x6B50F58
	public void set_LongShareCode(string value) { }

	// RVA: 0x6B50FE4 Offset: 0x6B50FE4 VA: 0x6B50FE4
	public uint get_SlotIdLocal() { }

	// RVA: 0x6B51054 Offset: 0x6B51054 VA: 0x6B51054
	public void set_SlotIdLocal(uint value) { }

	// RVA: 0x6B510C0 Offset: 0x6B510C0 VA: 0x6B510C0
	public void SetEmpty() { }

	// RVA: 0x6B51418 Offset: 0x6B51418 VA: 0x6B51418 Slot: 3
	public override string ToString() { }

	// RVA: 0x6B514A0 Offset: 0x6B514A0 VA: 0x6B514A0
	public SceneEditSlotInfo GetLocalSlotInfo() { }

	// RVA: 0x6B51690 Offset: 0x6B51690 VA: 0x6B51690
	public SceneEditSlotInfo GetLocalOrServerSlotInfo() { }

	// RVA: 0x6B51744 Offset: 0x6B51744 VA: 0x6B51744
	public void .ctor() { }

	// RVA: 0x6B5174C Offset: 0x6B5174C VA: 0x6B5174C
	public string <>iFixBaseProxy_ToString() { }
}
