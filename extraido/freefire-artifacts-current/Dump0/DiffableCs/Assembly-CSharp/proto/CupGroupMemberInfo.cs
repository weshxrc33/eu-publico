// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupGroupMemberInfo // TypeDefIndex: 6780
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string nickname; // 0x10
	[ProtoMember(2)]
	public uint cs_rank; // 0x18
	[ProtoMember(3)]
	public uint cs_ranking_points; // 0x1C
	[ProtoMember(4)]
	public uint cs_peak_ranking_pos; // 0x20
	[ProtoMember(5)]
	public ExternalIconInfo external_icon_info; // 0x28
	[ProtoMember(6)]
	public uint head_pic; // 0x30
	[ProtoMember(7)]
	public bool team_up_buff; // 0x34
	[ProtoMember(8)]
	public BadgeInfo badge_info; // 0x38
	[ProtoMember(9)]
	public uint role; // 0x40
	[ProtoMember(10)]
	public bool membership_privilege; // 0x44
	[ProtoMember(11)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x48
	[ProtoMember(12)]
	public uint cs_peak_points; // 0x50
	[ProtoMember(13)]
	public bool display_cs_peak_point; // 0x54
	[ProtoMember(14)]
	public uint avatar_frame; // 0x58

	// Methods

	// RVA: 0x3A87430 Offset: 0x3A87430 VA: 0x3A87430
	public void .ctor() { }
}
