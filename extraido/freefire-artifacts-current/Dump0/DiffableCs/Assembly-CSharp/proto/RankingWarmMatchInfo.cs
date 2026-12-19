// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingWarmMatchInfo // TypeDefIndex: 7292
{

	// Fields
	[ProtoMember(1)]
	public uint today_warm_cnt; // 0x10
	[ProtoMember(2)]
	public uint streak_lose; // 0x14
	[ProtoMember(3)]
	public uint season_id; // 0x18
	[ProtoMember(4)]
	public uint season_warm_cnt; // 0x1C
	[ProtoMember(5)]
	public long last_update_time; // 0x20
	[ProtoMember(6)]
	public uint streak_win; // 0x28
	[ProtoMember(7)]
	public uint veteran_warm_cnt; // 0x2C
	[ProtoMember(8)]
	public uint seven_day_match_cnt; // 0x30
	[ProtoMember(9)]
	public uint seven_day_match_survival_time; // 0x34
	[ProtoMember(10)]
	public List<TodayMatchRecord> today_match_record; // 0x38
	[ProtoMember(11)]
	public uint today_land_fight_warm_cnt; // 0x40
	[ProtoMember(12)]
	public uint ai_match_cooldown; // 0x44

	// Methods

	// RVA: 0x3A8FBD4 Offset: 0x3A8FBD4 VA: 0x3A8FBD4
	public void .ctor() { }
}
