// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class LeaderboardTitleInfo : IMessage // TypeDefIndex: 2362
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

	// RVA: 0x2312DFC Offset: 0x2312DFC VA: 0x2312DFC
	public void .ctor() { }

	// RVA: 0x2312F84 Offset: 0x2312F84 VA: 0x2312F84 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
