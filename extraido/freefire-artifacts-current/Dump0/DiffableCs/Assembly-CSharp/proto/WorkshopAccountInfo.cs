// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAccountInfo // TypeDefIndex: 7073
{

	// Fields
	[ProtoMember(1)]
	public uint exp; // 0x10
	[ProtoMember(2)]
	public uint create_times; // 0x14
	[ProtoMember(3)]
	public ulong liked_times; // 0x18
	[ProtoMember(4)]
	public long play_duration; // 0x20
	[ProtoMember(5)]
	public uint play_count; // 0x28
	[ProtoMember(6)]
	public uint create_room_times; // 0x2C
	[ProtoMember(7)]
	public ulong subscription_times; // 0x30
	[ProtoMember(8)]
	public uint award_claimed_level; // 0x38
	[ProtoMember(9)]
	public uint author_tag; // 0x3C
	[ProtoMember(10)]
	public bool subscribe_recommend_info; // 0x40
	[ProtoMember(11)]
	public int birth_year; // 0x44

	// Methods

	// RVA: 0x3A8B584 Offset: 0x3A8B584 VA: 0x3A8B584
	public void .ctor() { }
}
