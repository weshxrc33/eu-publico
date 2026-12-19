// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class CasualMatchStats // TypeDefIndex: 2303
{

	// Fields
	[ProtoMember(1)]
	public CasualMatchKDDetails casual_kd_details; // 0x10
	[ProtoMember(2)]
	public CasualWarmGameInfos casual_warm_game_infos; // 0x18
	[ProtoMember(3)]
	public uint streak_lose; // 0x20
	[ProtoMember(4)]
	public CasualVeteranWarmGameInfo casual_veteran_warm_game_info; // 0x28
	[ProtoMember(5)]
	public uint br_last_season_ranking_points; // 0x30
	[ProtoMember(6)]
	public uint cs_last_season_battle_points; // 0x34
	[ProtoMember(7)]
	public uint cs_constant_goods_id; // 0x38

	// Methods

	// RVA: 0x220FC40 Offset: 0x220FC40 VA: 0x220FC40
	public void .ctor() { }
}
