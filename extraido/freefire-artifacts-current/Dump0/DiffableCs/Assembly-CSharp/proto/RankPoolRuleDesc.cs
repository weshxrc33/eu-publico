// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankPoolRuleDesc // TypeDefIndex: 11032
{

	// Fields
	[ProtoMember(1)]
	public uint season_day_start; // 0x10
	[ProtoMember(2)]
	public uint season_day_end; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] time; // 0x18
	[ProtoMember(4)]
	public uint match_mode; // 0x20
	[ProtoMember(5)]
	public uint rank_point_start; // 0x24
	[ProtoMember(6)]
	public uint rank_point_end; // 0x28
	[ProtoMember(7, IsPacked = true)]
	public uint[] pool_probability; // 0x30
	[ProtoMember(8)]
	public uint group_mode; // 0x38

	// Methods

	// RVA: 0x40B04A4 Offset: 0x40B04A4 VA: 0x40B04A4
	public void .ctor() { }
}
