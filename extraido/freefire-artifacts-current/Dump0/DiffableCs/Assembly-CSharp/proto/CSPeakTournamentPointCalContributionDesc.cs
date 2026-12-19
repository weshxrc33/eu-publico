// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTournamentPointCalContributionDesc // TypeDefIndex: 10995
{

	// Fields
	[ProtoMember(1)]
	public uint point_start; // 0x10
	[ProtoMember(2)]
	public uint point_end; // 0x14
	[ProtoMember(3)]
	public uint rating_rank_start; // 0x18
	[ProtoMember(4)]
	public uint rating_rank_end; // 0x1C
	[ProtoMember(5)]
	public double win_contribution_param; // 0x20
	[ProtoMember(6)]
	public double lose_contribution_param; // 0x28
	[ProtoMember(7)]
	public float rating_start; // 0x30
	[ProtoMember(8)]
	public float rating_end; // 0x34
	[ProtoMember(9)]
	public uint mvp_bonus_win; // 0x38
	[ProtoMember(10)]
	public uint mvp_bonus_lose; // 0x3C

	// Methods

	// RVA: 0x40AF130 Offset: 0x40AF130 VA: 0x40AF130
	public void .ctor() { }
}
