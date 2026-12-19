// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LeaderboardTitleInfo : IMessage // TypeDefIndex: 6996
{

	// Fields
	[ProtoMember(1)]
	public List<WeaponPowerTitleInfo> weapon_power_title_info; // 0x10
	[ProtoMember(2)]
	public List<GuildWarTitleInfo> guild_war_title_info; // 0x18
	[ProtoMember(3)]
	public List<RankingTitleInfo> ranking_title_info; // 0x20
	[ProtoMember(4)]
	public bool title_first_receive; // 0x28
	[ProtoMember(5)]
	public List<CSPeakTitleInfo> cs_peak_title_info; // 0x30
	[ProtoMember(6)]
	public bool peak_title_first_receive; // 0x38

	// Methods

	// RVA: 0x3A89E44 Offset: 0x3A89E44 VA: 0x3A89E44
	public void .ctor() { }

	// RVA: 0x3A89FCC Offset: 0x3A89FCC VA: 0x3A89FCC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
