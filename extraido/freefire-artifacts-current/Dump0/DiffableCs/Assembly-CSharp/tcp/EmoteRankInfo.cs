// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EmoteRankInfo // TypeDefIndex: 1832
{

	// Fields
	[ProtoMember(1)]
	public int br_max_rank; // 0x10
	[ProtoMember(2)]
	public uint br_season_id; // 0x14
	[ProtoMember(3)]
	public uint br_max_rank_master_level; // 0x18
	[ProtoMember(4)]
	public int br_rank_score; // 0x1C
	[ProtoMember(5)]
	public int br_peak_rank_pos; // 0x20
	[ProtoMember(6)]
	public int cs_max_rank; // 0x24
	[ProtoMember(7)]
	public uint cs_season_id; // 0x28
	[ProtoMember(8)]
	public uint cs_max_rank_master_level; // 0x2C
	[ProtoMember(9)]
	public int cs_rank_score; // 0x30
	[ProtoMember(10)]
	public int cs_peak_rank_pos; // 0x34

	// Methods

	// RVA: 0x220863C Offset: 0x220863C VA: 0x220863C
	public void .ctor() { }
}
