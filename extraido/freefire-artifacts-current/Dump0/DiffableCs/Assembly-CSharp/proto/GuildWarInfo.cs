// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarInfo // TypeDefIndex: 6723
{

	// Fields
	[ProtoMember(1)]
	public uint last_round_guild_war_point; // 0x10
	[ProtoMember(2)]
	public uint current_round_guild_war_point; // 0x14
	[ProtoMember(3)]
	public List<GuildWarLeaderboardInfo> leaderboard_info; // 0x18
	[ProtoMember(4)]
	public uint total_guild_war_point; // 0x20
	[ProtoMember(5)]
	public bool is_guild_war_open; // 0x24
	[ProtoMember(6)]
	public List<GuildWarLeaderboardInfo> cur_leaderboard_info; // 0x28
	[ProtoMember(7)]
	public uint cs_wins; // 0x30
	[ProtoMember(8)]
	public uint cs_lose; // 0x34
	[ProtoMember(9)]
	public uint cs_participation_limit; // 0x38

	// Methods

	// RVA: 0x3A860D8 Offset: 0x3A860D8 VA: 0x3A860D8
	public void .ctor() { }
}
