// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipTeamDesc : IMessage // TypeDefIndex: 10478
{

	// Fields
	[ProtoMember(1)]
	public uint player_num_limit; // 0x10
	[ProtoMember(2)]
	public uint limit_num; // 0x14
	[ProtoMember(3)]
	public uint clean_time; // 0x18
	[ProtoMember(4)]
	public uint player_apply_num; // 0x1C
	[ProtoMember(5)]
	public uint team_invite_num; // 0x20
	[ProtoMember(6)]
	public uint team_exit_cd; // 0x24
	[ProtoMember(7)]
	public uint team_join_cd; // 0x28
	[ProtoMember(8)]
	public uint team_scale_type; // 0x2C
	[ProtoMember(9)]
	public uint player_num_min; // 0x30

	// Methods

	// RVA: 0x3EC7A90 Offset: 0x3EC7A90 VA: 0x3EC7A90
	public void .ctor() { }

	// RVA: 0x3EC7A98 Offset: 0x3EC7A98 VA: 0x3EC7A98 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
