// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangedAward : IMessage // TypeDefIndex: 6611
{

	// Fields
	[ProtoMember(1)]
	public EInventory.AwardType origin_award_type; // 0x10
	[ProtoMember(2)]
	public uint origin_award_id; // 0x14
	[ProtoMember(3)]
	public uint origin_award_num; // 0x18
	[ProtoMember(4)]
	public EInventory.AwardType dest_award_type; // 0x1C
	[ProtoMember(5)]
	public uint dest_award_id; // 0x20
	[ProtoMember(6)]
	public uint dest_award_num; // 0x24
	[ProtoMember(7)]
	public uint origin_award_time; // 0x28
	[ProtoMember(8)]
	public uint source_item_id; // 0x2C
	[ProtoMember(9)]
	public List<AwardDesc> dest_award_list; // 0x30

	// Methods

	// RVA: 0x3985D78 Offset: 0x3985D78 VA: 0x3985D78
	public void .ctor() { }

	// RVA: 0x3985E04 Offset: 0x3985E04 VA: 0x3985E04 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
