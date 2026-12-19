// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankAwardsDesc : IMessage // TypeDefIndex: 10374
{

	// Fields
	[ProtoMember(1)]
	public uint rank; // 0x10
	[ProtoMember(2)]
	public List<AwardDesc> level_awards; // 0x18
	[ProtoMember(4)]
	public uint rank_master_level; // 0x20
	[ProtoMember(5)]
	public uint callsign_group_id; // 0x24
	[ProtoMember(6)]
	public uint rank_year_chest_num; // 0x28

	// Methods

	// RVA: 0x3EBD97C Offset: 0x3EBD97C VA: 0x3EBD97C
	public void .ctor() { }

	// RVA: 0x3EBDA08 Offset: 0x3EBDA08 VA: 0x3EBDA08 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
