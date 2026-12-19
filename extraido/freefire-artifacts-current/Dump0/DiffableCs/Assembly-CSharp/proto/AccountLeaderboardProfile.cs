// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountLeaderboardProfile // TypeDefIndex: 7696
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic basic_info; // 0x10
	[ProtoMember(2)]
	public AccountInfoWithStats stat; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x20
	[ProtoMember(4)]
	public uint ranking_points; // 0x24
	[ProtoMember(5)]
	public byte[] limited_event_info; // 0x28
	[ProtoMember(6)]
	public List<HuntingGroundRecords> hunting_ground_records; // 0x30
	[ProtoMember(7)]
	public List<HuntingGroundLikePVERecords> hgl_pve_records; // 0x38
	[ProtoMember(8)]
	public uint cs_peak_points; // 0x40

	// Methods

	// RVA: 0x3A99068 Offset: 0x3A99068 VA: 0x3A99068
	public void .ctor() { }
}
