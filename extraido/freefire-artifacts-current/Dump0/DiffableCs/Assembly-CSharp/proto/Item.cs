// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Item : IMessage // TypeDefIndex: 6609
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint cnt; // 0x14
	[ProtoMember(3)]
	public uint expire_time; // 0x18
	[ProtoMember(4)]
	public int left_use_times; // 0x1C
	[ProtoMember(5)]
	public uint history_owned_cnt; // 0x20
	[ProtoMember(6)]
	public uint left_expire_time; // 0x24
	[ProtoMember(7)]
	public EInventory.ItemStatus item_status; // 0x28
	[ProtoMember(8)]
	public EInventory.ItemType item_type; // 0x2C
	[ProtoMember(9)]
	public EInventory.ItemSubType item_sub_type; // 0x30
	[ProtoMember(14)]
	public uint permanent_value; // 0x34

	// Methods

	// RVA: 0x3985B78 Offset: 0x3985B78 VA: 0x3985B78
	public void .ctor() { }

	// RVA: 0x3985B80 Offset: 0x3985B80 VA: 0x3985B80 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
