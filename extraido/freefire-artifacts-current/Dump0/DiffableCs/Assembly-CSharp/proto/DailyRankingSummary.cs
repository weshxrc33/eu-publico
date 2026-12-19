// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DailyRankingSummary // TypeDefIndex: 7456
{

	// Fields
	[ProtoMember(1)]
	public List<DailyRankingSummary.match> match_list; // 0x10

	// Methods

	// RVA: 0x3A93164 Offset: 0x3A93164 VA: 0x3A93164
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class match // TypeDefIndex: 7455
{

	// Fields
	[ProtoMember(1)]
	public ulong match_id; // 0x10
	[ProtoMember(2)]
	public uint rank_points; // 0x18
	[ProtoMember(3)]
	public uint season_id; // 0x1C
	[ProtoMember(4)]
	public long end_at; // 0x20
	[ProtoMember(5)]
	public uint pre_rank_points; // 0x28

	// Methods

	// RVA: 0x3A931F0 Offset: 0x3A931F0 VA: 0x3A931F0
	public void .ctor() { }
}
