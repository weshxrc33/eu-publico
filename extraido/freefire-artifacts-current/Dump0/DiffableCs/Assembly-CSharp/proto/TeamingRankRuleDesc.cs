// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamingRankRuleDesc : IMessage // TypeDefIndex: 10817
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint group_mode; // 0x18
	[ProtoMember(5)]
	public uint team_limit_rank_rule; // 0x1C
	[ProtoMember(6)]
	public uint team_unlimited_num; // 0x20
	[ProtoMember(8)]
	public uint team_limit_rank_low; // 0x24
	[ProtoMember(9)]
	public uint team_limit_rank_high; // 0x28
	[ProtoMember(10)]
	public uint season_start; // 0x2C
	[ProtoMember(11)]
	public uint season_end; // 0x30

	// Methods

	// RVA: 0x3FC5420 Offset: 0x3FC5420 VA: 0x3FC5420
	public void .ctor() { }

	// RVA: 0x3FC5428 Offset: 0x3FC5428 VA: 0x3FC5428 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
