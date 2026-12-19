// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LootBoxBaseInfo : CollectionBaseInfo, IComparable<LootBoxBaseInfo> // TypeDefIndex: 25661
{

	// Fields
	public LootBoxData lootbox_data; // 0x30

	// Methods

	// RVA: 0x477BBA4 Offset: 0x477BBA4 VA: 0x477BBA4
	public void .ctor(uint lootboxId) { }

	[IDTag(0)]
	// RVA: 0x477BDD8 Offset: 0x477BDD8 VA: 0x477BDD8
	public static LootBoxBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477BE7C Offset: 0x477BE7C VA: 0x477BE7C
	public static LootBoxBaseInfo op_Implicit(LootBoxData box) { }

	// RVA: 0x477BF20 Offset: 0x477BF20 VA: 0x477BF20 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477C010 Offset: 0x477C010 VA: 0x477C010 Slot: 6
	public int CompareTo(LootBoxBaseInfo other) { }

	// RVA: 0x477C07C Offset: 0x477C07C VA: 0x477C07C
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
