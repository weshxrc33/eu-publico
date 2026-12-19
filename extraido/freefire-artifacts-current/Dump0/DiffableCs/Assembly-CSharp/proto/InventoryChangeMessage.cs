// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InventoryChangeMessage : IMessage // TypeDefIndex: 7811
{

	// Fields
	[ProtoMember(1)]
	public List<Item> items; // 0x10
	[ProtoMember(2)]
	public List<InventoryItemExceedMaxNum> exceed_max_items; // 0x18
	[ProtoMember(3)]
	public List<ItemTagInfo> item_tag_infos; // 0x20

	// Methods

	// RVA: 0x3B997B4 Offset: 0x3B997B4 VA: 0x3B997B4
	public void .ctor() { }

	// RVA: 0x3B998E8 Offset: 0x3B998E8 VA: 0x3B998E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
