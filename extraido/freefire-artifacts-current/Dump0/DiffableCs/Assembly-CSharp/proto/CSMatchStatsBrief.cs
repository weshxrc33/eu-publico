// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSMatchStatsBrief // TypeDefIndex: 7580
{

	// Fields
	[ProtoMember(1)]
	public uint rank_before; // 0x10
	[ProtoMember(2)]
	public uint rank_after; // 0x14
	[ProtoMember(3)]
	public int ranking_points_before; // 0x18
	[ProtoMember(4)]
	public int ranking_points_after; // 0x1C
	[ProtoMember(5)]
	public int cs_peak_points_before; // 0x20
	[ProtoMember(6)]
	public int cs_peak_points_after; // 0x24
	[ProtoMember(7)]
	public float rating_point; // 0x28
	[ProtoMember(8)]
	public RankingCertificationChange ranking_certification_change; // 0x30

	// Methods

	// RVA: 0x3A95870 Offset: 0x3A95870 VA: 0x3A95870
	public void .ctor() { }
}
