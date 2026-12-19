// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankAwardsDesc : IMessage // TypeDefIndex: 10496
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

	// RVA: 0x3FB5C28 Offset: 0x3FB5C28 VA: 0x3FB5C28
	public void .ctor() { }

	// RVA: 0x3FB5CB4 Offset: 0x3FB5CB4 VA: 0x3FB5CB4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
