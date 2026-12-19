// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisPreSetData : CSVBaseData // TypeDefIndex: 11527
{

	// Fields
	public uint ID; // 0x10
	public uint itemID; // 0x14
	public uint Account; // 0x18
	public uint Recommend; // 0x1C
	public bool Owned; // 0x20
	public uint OwnedNum; // 0x24
	public ulong UniqueId; // 0x28
	public uint StoreId; // 0x30
	public EHippoInventory.EquipType DstEquipType; // 0x34
	public EHippoCrisisEquipmentSlot DstSlot; // 0x38

	// Methods

	// RVA: 0x49BF470 Offset: 0x49BF470 VA: 0x49BF470 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BF550 Offset: 0x49BF550 VA: 0x49BF550
	public void .ctor() { }

	// RVA: 0x49BF5F0 Offset: 0x49BF5F0 VA: 0x49BF5F0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
