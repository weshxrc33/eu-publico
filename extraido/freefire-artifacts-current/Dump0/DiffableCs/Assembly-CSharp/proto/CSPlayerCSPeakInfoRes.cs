// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerCSPeakInfoRes // TypeDefIndex: 9692
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x18
	[ProtoMember(3)]
	public uint peak_points; // 0x1C
	[ProtoMember(4)]
	public CSPeakInfo last_season_info; // 0x20
	[ProtoMember(5)]
	public uint max_peak_points; // 0x28
	[ProtoMember(6)]
	public bool display_point; // 0x2C
	[ProtoMember(7)]
	public uint peak_energy; // 0x30
	[ProtoMember(8)]
	public uint rank_pos; // 0x34
	[ProtoMember(9)]
	public bool first_init; // 0x38
	[ProtoMember(10)]
	public uint streak_wins; // 0x3C
	[ProtoMember(11)]
	public bool first_season_init; // 0x40

	// Methods

	// RVA: 0x3DB1864 Offset: 0x3DB1864 VA: 0x3DB1864
	public void .ctor() { }
}
