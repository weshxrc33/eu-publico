// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TreasureTable : IMessage // TypeDefIndex: 6453
{

	// Fields
	public ResourceID Icon; // 0x10
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x18
	[ProtoMember(2)]
	public uint id; // 0x20
	[ProtoMember(3)]
	public uint item_id; // 0x24
	[DefaultValue("")]
	[ProtoMember(4)]
	public string name; // 0x28
	[ProtoMember(5)]
	public uint start_time; // 0x30
	[ProtoMember(6)]
	public uint end_time; // 0x34
	[ProtoMember(7)]
	public uint quantity; // 0x38
	[ProtoMember(8)]
	public uint daily_quantity; // 0x3C
	[ProtoMember(9)]
	public bool is_festival_item; // 0x40
	[ProtoMember(10)]
	public EInventory.ItemSubType item_sub_type; // 0x44
	[ProtoMember(11)]
	public bool is_big_event_token; // 0x48

	// Methods

	// RVA: 0x3985424 Offset: 0x3985424 VA: 0x3985424
	public void .ctor() { }

	// RVA: 0x3985498 Offset: 0x3985498 VA: 0x3985498 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
