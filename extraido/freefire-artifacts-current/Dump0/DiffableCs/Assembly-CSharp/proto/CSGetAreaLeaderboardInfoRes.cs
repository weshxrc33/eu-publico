// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAreaLeaderboardInfoRes // TypeDefIndex: 9512
{

	// Fields
	[ProtoMember(1)]
	public uint area_id; // 0x10
	[ProtoMember(2)]
	public long choose_area_time; // 0x18
	[ProtoMember(3)]
	public CSWeaponPowerLeaderboardInfoRes weapon_power_leaderboard_info; // 0x20
	[ProtoMember(4)]
	public CSGetClanAreaLeaderboardInfoRes clan_area_leaderboard_info; // 0x28
	[ProtoMember(5)]
	public AreaLeaderboardInfoWithTitle area_leaderboard_info; // 0x30
	[ProtoMember(6)]
	public CSGetCSPeakLeaderboardInfoRes cs_peak_leaderboard_info; // 0x38
	[ProtoMember(7)]
	public bool area_id_delete; // 0x40
	[ProtoMember(8)]
	public long choose_area_next_effect_time; // 0x48

	// Methods

	// RVA: 0x3DAD8C0 Offset: 0x3DAD8C0 VA: 0x3DAD8C0
	public void .ctor() { }
}
