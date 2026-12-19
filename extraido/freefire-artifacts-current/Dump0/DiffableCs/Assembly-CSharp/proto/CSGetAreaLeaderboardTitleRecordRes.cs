// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAreaLeaderboardTitleRecordRes // TypeDefIndex: 9514
{

	// Fields
	[ProtoMember(1)]
	public CSGetAccountWeaponPowerTitleRecordRes weapon_power_title_record; // 0x10
	[ProtoMember(2)]
	public RankingTitleRecords rank_title_record; // 0x18
	[ProtoMember(3)]
	public List<WeaponPowerPlayerTitleInfo> weapon_power_title_own; // 0x20
	[ProtoMember(4)]
	public List<RankingPlayerTitleInfo> ranking_title_own; // 0x28
	[ProtoMember(5)]
	public List<GuildWarPlayerTitleInfo> guild_war_title_own; // 0x30
	[ProtoMember(6)]
	public CSPeakTitleRecords cs_peak_title_record; // 0x38
	[ProtoMember(7)]
	public List<CSPeakPlayerTitleInfo> cs_peak_title_own; // 0x40

	// Methods

	// RVA: 0x3DAD8D0 Offset: 0x3DAD8D0 VA: 0x3DAD8D0
	public void .ctor() { }
}
