// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BackPackBaseInfo : CollectionBaseInfo, IComparable<BackPackBaseInfo> // TypeDefIndex: 25662
{

	// Fields
	public BackPackData backpack_data; // 0x30

	// Methods

	// RVA: 0x477C0D8 Offset: 0x477C0D8 VA: 0x477C0D8
	public void .ctor(uint backpackId) { }

	[IDTag(0)]
	// RVA: 0x477C30C Offset: 0x477C30C VA: 0x477C30C
	public static BackPackBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477C3B0 Offset: 0x477C3B0 VA: 0x477C3B0
	public static BackPackBaseInfo op_Implicit(BackPackData backpack) { }

	// RVA: 0x477C454 Offset: 0x477C454 VA: 0x477C454 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477C544 Offset: 0x477C544 VA: 0x477C544 Slot: 6
	public int CompareTo(BackPackBaseInfo other) { }

	// RVA: 0x477C5B0 Offset: 0x477C5B0 VA: 0x477C5B0
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
