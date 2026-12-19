// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakInfo // TypeDefIndex: 7372
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint peak_points; // 0x14
	[ProtoMember(3)]
	public uint rank_pos; // 0x18
	[ProtoMember(4)]
	public long open_time; // 0x20
	[ProtoMember(5)]
	public long end_time; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string season_name; // 0x30

	// Methods

	// RVA: 0x3A91AA4 Offset: 0x3A91AA4 VA: 0x3A91AA4
	public void .ctor() { }
}
