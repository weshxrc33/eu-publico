// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SquadTreasureAwardDesc : IMessage // TypeDefIndex: 11008
{

	// Fields
	[ProtoMember(1)]
	public uint squad_treasure_id; // 0x10
	[ProtoMember(2)]
	public uint award_tier_id; // 0x14
	[ProtoMember(3)]
	public uint award_type; // 0x18
	[ProtoMember(4)]
	public uint award_item_id; // 0x1C
	[ProtoMember(5)]
	public uint award_num; // 0x20
	[ProtoMember(6)]
	public uint award_time; // 0x24
	[ProtoMember(7)]
	public bool is_big_award; // 0x28
	[ProtoMember(8)]
	public AwardDesc awards; // 0x30
	[ProtoMember(9)]
	public uint award_background_effect; // 0x38

	// Methods

	// RVA: 0x40AF7A0 Offset: 0x40AF7A0 VA: 0x40AF7A0
	public void .ctor() { }

	// RVA: 0x40AF7A8 Offset: 0x40AF7A8 VA: 0x40AF7A8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
