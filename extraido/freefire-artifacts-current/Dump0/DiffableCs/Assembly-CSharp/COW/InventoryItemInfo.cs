// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InventoryItemInfo : BaseItemInfo, IComparable<InventoryItemInfo> // TypeDefIndex: 26230
{

	// Fields
	public CSSharedItemData itemData; // 0x88
	public Item protoItem; // 0x90
	public bool IsNewOwned; // 0x98
	public uint iID; // 0x9C

	// Methods

	// RVA: 0x496390C Offset: 0x496390C VA: 0x496390C
	public void .ctor(Item it) { }

	[IDTag(0)]
	// RVA: 0x4963A60 Offset: 0x4963A60 VA: 0x4963A60
	public static InventoryItemInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x4963AF4 Offset: 0x4963AF4 VA: 0x4963AF4
	public static CSVBaseData op_Implicit(InventoryItemInfo info) { }

	// RVA: 0x4963B58 Offset: 0x4963B58 VA: 0x4963B58 Slot: 4
	public int CompareTo(InventoryItemInfo other) { }
}
