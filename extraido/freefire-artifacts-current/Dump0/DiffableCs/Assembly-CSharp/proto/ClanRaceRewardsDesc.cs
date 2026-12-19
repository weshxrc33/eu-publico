// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanRaceRewardsDesc // TypeDefIndex: 10326
{

	// Fields
	[ProtoMember(1)]
	public uint stage_id; // 0x10
	[ProtoMember(2)]
	public uint min_race_point; // 0x14
	[ProtoMember(3)]
	public uint race_point_cost; // 0x18
	[ProtoMember(4)]
	public uint reward_honor; // 0x1C
	[ProtoMember(5)]
	public AwardDesc all_member_award; // 0x20
	[ProtoMember(6)]
	public AwardDesc unlock_award; // 0x28

	// Methods

	// RVA: 0x3DC25E0 Offset: 0x3DC25E0 VA: 0x3DC25E0
	public void .ctor() { }
}
