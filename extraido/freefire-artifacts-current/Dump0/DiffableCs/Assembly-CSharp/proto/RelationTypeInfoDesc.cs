// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RelationTypeInfoDesc : IMessage // TypeDefIndex: 10452
{

	// Fields
	[ProtoMember(2)]
	public EFriend.RelationType relation_type; // 0x10
	[ProtoMember(4)]
	public uint relation_item_id; // 0x14
	[ProtoMember(5)]
	public uint reject_countdown; // 0x18
	[ProtoMember(6)]
	public uint relation_break_up_cd; // 0x1C
	[ProtoMember(7)]
	public uint relation_break_up_countdown; // 0x20
	[ProtoMember(9)]
	public float item_intimacy_diamond_rate; // 0x24
	[ProtoMember(10)]
	public float item_intimacy_coin_rate; // 0x28
	[ProtoMember(11)]
	public uint intimacy_week_max; // 0x2C
	[ProtoMember(13)]
	public uint relation_friend_max; // 0x30

	// Methods

	// RVA: 0x3EC6124 Offset: 0x3EC6124 VA: 0x3EC6124
	public void .ctor() { }

	// RVA: 0x3EC612C Offset: 0x3EC612C VA: 0x3EC612C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
