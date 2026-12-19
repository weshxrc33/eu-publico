// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomApplyJoinNtf // TypeDefIndex: 2169
{

	// Fields
	[ProtoMember(1)]
	public ulong applicant_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string applicant_nickname; // 0x18
	[ProtoMember(3)]
	public ExternalIconInfo external_icon_info; // 0x20
	[ProtoMember(4)]
	public uint rank; // 0x28
	[ProtoMember(5)]
	public uint ranking_points; // 0x2C
	[ProtoMember(6)]
	public uint cs_rank; // 0x30
	[ProtoMember(7)]
	public uint cs_ranking_points; // 0x34
	[ProtoMember(8)]
	public uint peak_rank_pos; // 0x38
	[ProtoMember(9)]
	public uint cs_peak_rank_pos; // 0x3C
	[ProtoMember(10)]
	public uint head_pic; // 0x40
	[ProtoMember(11)]
	public BadgeInfo badge_info; // 0x48
	[ProtoMember(12)]
	public uint role; // 0x50
	[ProtoMember(13)]
	public bool membership_privilege; // 0x54
	[ProtoMember(14)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x58
	[ProtoMember(15)]
	public uint cs_peak_points; // 0x60
	[ProtoMember(16)]
	public bool display_cs_peak_point; // 0x64
	[ProtoMember(17)]
	public uint avatar_frame; // 0x68

	// Methods

	// RVA: 0x220D870 Offset: 0x220D870 VA: 0x220D870
	public void .ctor() { }
}
