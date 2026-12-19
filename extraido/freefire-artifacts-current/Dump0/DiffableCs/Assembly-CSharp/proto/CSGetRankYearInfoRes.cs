// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRankYearInfoRes // TypeDefIndex: 10098
{

	// Fields
	[ProtoMember(1)]
	public uint season_year_id; // 0x10
	[ProtoMember(2)]
	public uint active_seconds; // 0x14
	[ProtoMember(3)]
	public uint period_seconds; // 0x18
	[ProtoMember(4)]
	public uint small_chest_unopened; // 0x1C
	[ProtoMember(5)]
	public uint small_chest_gained; // 0x20
	[ProtoMember(6)]
	public uint small_chest_opened; // 0x24
	[ProtoMember(7)]
	public uint week_chest_count; // 0x28
	[ProtoMember(8)]
	public uint weekly_chest_limit; // 0x2C
	[ProtoMember(9)]
	public uint small_chest_pity; // 0x30
	[ProtoMember(10)]
	public uint big_chest_opened; // 0x34
	[ProtoMember(11)]
	public bool month_key_obtained; // 0x38
	[ProtoMember(12, IsPacked = true)]
	public uint[] obtained_big_rewards; // 0x40
	[ProtoMember(14)]
	public uint big_chest_unopened; // 0x48
	[ProtoMember(15)]
	public uint next_need_seconds; // 0x4C
	[ProtoMember(16)]
	public uint required_minutes; // 0x50
	[ProtoMember(17)]
	public uint big_reward_guarantee; // 0x54
	[ProtoMember(18)]
	public uint near_guarantee_show_count; // 0x58

	// Methods

	// RVA: 0x3DBA614 Offset: 0x3DBA614 VA: 0x3DBA614
	public void .ctor() { }
}
