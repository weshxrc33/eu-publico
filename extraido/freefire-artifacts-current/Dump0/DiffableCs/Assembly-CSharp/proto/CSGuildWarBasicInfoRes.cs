// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGuildWarBasicInfoRes : IMessage // TypeDefIndex: 8004
{

	// Fields
	[ProtoMember(1)]
	public List<GuildWarOpenInfoDesc> guild_war_open_info; // 0x10
	[ProtoMember(3)]
	public List<GuildWarConditionConfigDesc> guild_war_cdt_config; // 0x18
	[ProtoMember(4)]
	public List<GuildWarTournamentDesc> guild_war_tournament; // 0x20
	[ProtoMember(5)]
	public AllGuildWarPointParamDesc all_guild_war_point_param; // 0x28

	// Methods

	// RVA: 0x3BA33B0 Offset: 0x3BA33B0 VA: 0x3BA33B0
	public void .ctor() { }

	// RVA: 0x3BA34E4 Offset: 0x3BA34E4 VA: 0x3BA34E4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
