// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AchievementCdt // TypeDefIndex: 10772
{

	// Fields
	[ProtoMember(1)]
	public EAchievement.CdtType cdt_type; // 0x10
	[ProtoMember(2)]
	public uint cdt_value; // 0x14
	[ProtoMember(3)]
	public uint achievement_points; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] match_modes; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] game_modes; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] map_ids; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] group_modes; // 0x38
	[ProtoMember(8)]
	public List<AchievementPreCdt> pre_conditions; // 0x40
	[ProtoMember(9, IsPacked = true)]
	public uint[] cdt_values; // 0x48
	[ProtoMember(10, IsPacked = true)]
	public uint[] ach_points; // 0x50
	[ProtoMember(11)]
	public uint season_year_id; // 0x58

	// Methods

	// RVA: 0x3FC1AE0 Offset: 0x3FC1AE0 VA: 0x3FC1AE0
	public void .ctor() { }
}
