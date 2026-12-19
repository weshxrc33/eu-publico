// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamingScoreRuleDesc : IMessage // TypeDefIndex: 10818
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint group_mode; // 0x18
	[ProtoMember(4)]
	public uint team_limit_rank_low; // 0x1C
	[ProtoMember(5)]
	public uint team_limit_rank_high; // 0x20
	[ProtoMember(6)]
	public uint team_limit_rank_rule; // 0x24
	[ProtoMember(7)]
	public uint discount; // 0x28
	[ProtoMember(8)]
	public uint season_start; // 0x2C
	[ProtoMember(9)]
	public uint season_end; // 0x30

	// Methods

	// RVA: 0x40A60D4 Offset: 0x40A60D4 VA: 0x40A60D4
	public void .ctor() { }

	// RVA: 0x40A60DC Offset: 0x40A60DC VA: 0x40A60DC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
