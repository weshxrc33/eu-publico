// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DailyCSRankingSummary // TypeDefIndex: 7458
{

	// Fields
	[ProtoMember(1)]
	public List<DailyCSRankingSummary.match> match_list; // 0x10

	// Methods

	// RVA: 0x3A931F8 Offset: 0x3A931F8 VA: 0x3A931F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class match // TypeDefIndex: 7457
{

	// Fields
	[ProtoMember(1)]
	public ulong match_id; // 0x10
	[ProtoMember(2)]
	public uint rank_star; // 0x18
	[ProtoMember(3)]
	public uint season_id; // 0x1C
	[ProtoMember(4)]
	public long end_at; // 0x20
	[ProtoMember(5)]
	public uint pre_rank_star; // 0x28
	[ProtoMember(6)]
	public uint rank; // 0x2C
	[ProtoMember(7)]
	public uint pre_rank; // 0x30
	[ProtoMember(8)]
	public uint rank_points; // 0x34
	[ProtoMember(9)]
	public uint pre_rank_points; // 0x38

	// Methods

	// RVA: 0x3A93284 Offset: 0x3A93284 VA: 0x3A93284
	public void .ctor() { }
}
