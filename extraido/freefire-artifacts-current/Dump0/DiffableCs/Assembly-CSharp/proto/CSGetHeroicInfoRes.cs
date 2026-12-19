// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHeroicInfoRes // TypeDefIndex: 7643
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] br_reached_season; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] cs_reached_season; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] br_reached_season_max_rank; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] cs_reached_season_max_rank; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] br_grandmaster_seasons; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] cs_grandmaster_seasons; // 0x38
	[ProtoMember(7)]
	public List<SeasonMaxRank> season_max_ranks; // 0x40
	[ProtoMember(8, IsPacked = true)]
	public uint[] br_master_seasons; // 0x48
	[ProtoMember(9, IsPacked = true)]
	public uint[] cs_master_seasons; // 0x50
	[ProtoMember(10)]
	public uint br_heroic_mark_count; // 0x58
	[ProtoMember(11)]
	public uint cs_heroic_mark_count; // 0x5C
	[ProtoMember(12)]
	public uint br_master_mark_count; // 0x60
	[ProtoMember(13)]
	public uint cs_master_mark_count; // 0x64
	[ProtoMember(14)]
	public uint br_grandmaster_mark_count; // 0x68
	[ProtoMember(15)]
	public uint cs_grandmaster_mark_count; // 0x6C
	[ProtoMember(16)]
	public CareerMaxRankInfo br_career_max_rank; // 0x70
	[ProtoMember(17)]
	public CareerMaxRankInfo cs_career_max_rank; // 0x78
	[ProtoMember(18, IsPacked = true)]
	public uint[] mark_showcase; // 0x80

	// Methods

	// RVA: 0x3A974E4 Offset: 0x3A974E4 VA: 0x3A974E4
	public void .ctor() { }
}
