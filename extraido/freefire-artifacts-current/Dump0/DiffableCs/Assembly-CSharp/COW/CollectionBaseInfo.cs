// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionBaseInfo : IComparable<CollectionBaseInfo> // TypeDefIndex: 25660
{

	// Fields
	public uint id; // 0x10
	public uint sort_id; // 0x14
	public bool is_default; // 0x18
	public bool is_owned; // 0x19
	public Item item; // 0x20
	public CSSharedItemData item_data; // 0x28

	// Methods

	// RVA: 0x477AF10 Offset: 0x477AF10 VA: 0x477AF10 Slot: 5
	public virtual uint GetCurrentId() { }

	// RVA: 0x477AC4C Offset: 0x477AC4C VA: 0x477AC4C Slot: 4
	public int CompareTo(CollectionBaseInfo other) { }

	// RVA: 0x477A8F8 Offset: 0x477A8F8 VA: 0x477A8F8
	public void .ctor() { }
}
