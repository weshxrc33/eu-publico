// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ClanInfo // TypeDefIndex: 2315
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string clan_name; // 0x18
	[ProtoMember(3)]
	public uint badge_id; // 0x20
	[ProtoMember(4)]
	public uint frame_id; // 0x24
	[ProtoMember(5)]
	[DefaultValue("")]
	public string custom_badge; // 0x28
	[ProtoMember(6)]
	public bool use_custom_badge; // 0x30
	[ProtoMember(7)]
	public List<GuildWarLeaderboardInfo> guild_war_leaderboard_info; // 0x38
	[ProtoMember(8)]
	public uint total_guild_war_point; // 0x40
	[ProtoMember(9)]
	public uint current_round_guild_war_point; // 0x44
	[DefaultValue("")]
	[ProtoMember(10)]
	public string region; // 0x48
	[ProtoMember(11)]
	public List<GuildWarLeaderboardInfo> cur_guild_war_leaderboard_info; // 0x50

	// Methods

	// RVA: 0x220FEF4 Offset: 0x220FEF4 VA: 0x220FEF4
	public void .ctor() { }
}
