// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTournamentPointInitDesc // TypeDefIndex: 10999
{

	// Fields
	[ProtoMember(1)]
	public bool is_open; // 0x10
	[ProtoMember(2)]
	public float rp_inherit_ratio; // 0x14
	[ProtoMember(3)]
	public float max_rp_inherit; // 0x18
	[ProtoMember(4)]
	public float bp_inherit_ration; // 0x1C
	[ProtoMember(5)]
	public float max_bp_inherit; // 0x20
	[ProtoMember(6)]
	public float min_bp_inherit; // 0x24
	[ProtoMember(7)]
	public uint base_bp; // 0x28
	[ProtoMember(8)]
	public uint season_id; // 0x2C

	// Methods

	// RVA: 0x40AF20C Offset: 0x40AF20C VA: 0x40AF20C
	public void .ctor() { }
}
