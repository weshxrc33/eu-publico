// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaCollectRewardDesc : IMessage // TypeDefIndex: 11113
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public uint unique_id; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] req_item_id; // 0x20
	[ProtoMember(5)]
	public uint award_type; // 0x28
	[ProtoMember(6)]
	public uint award_id; // 0x2C
	[ProtoMember(7)]
	public uint award_num; // 0x30
	[ProtoMember(8)]
	public uint award_time; // 0x34
	[ProtoMember(9)]
	public uint limited_times; // 0x38
	[ProtoMember(10)]
	public uint owned_change_item_type; // 0x3C
	[ProtoMember(11)]
	public uint owned_change_item_id; // 0x40
	[ProtoMember(12)]
	public uint owned_change_item_num; // 0x44

	// Methods

	// RVA: 0x41B1AC8 Offset: 0x41B1AC8 VA: 0x41B1AC8
	public void .ctor() { }

	// RVA: 0x41B1AD0 Offset: 0x41B1AD0 VA: 0x41B1AD0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
