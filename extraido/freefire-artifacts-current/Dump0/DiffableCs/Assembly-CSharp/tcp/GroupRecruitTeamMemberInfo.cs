// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupRecruitTeamMemberInfo // TypeDefIndex: 1864
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint head_pic; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x1C
	[ProtoMember(4)]
	public uint player_proficiency_type; // 0x20
	[ProtoMember(5)]
	public uint leave_days_tag; // 0x24
	[ProtoMember(6)]
	public long join_time; // 0x28
	[ProtoMember(7)]
	public uint cs_rank; // 0x30
	[ProtoMember(8)]
	public uint periodic_rank; // 0x34
	[ProtoMember(9)]
	public uint peak_rank_pos; // 0x38
	[ProtoMember(10)]
	public uint cs_peak_rank_pos; // 0x3C
	[ProtoMember(11)]
	public ExternalIconInfo external_icon_info; // 0x40
	[ProtoMember(12)]
	public bool is_seventhb_distributor; // 0x48
	[ProtoMember(13)]
	public bool is_eighthb_distributor; // 0x49
	[ProtoMember(14)]
	public BadgeInfo badge_info; // 0x50
	[ProtoMember(15)]
	public uint role; // 0x58
	[ProtoMember(17)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x60
	[ProtoMember(18)]
	public uint cs_peak_points; // 0x68
	[ProtoMember(19)]
	public bool display_cs_peak_point; // 0x6C
	[ProtoMember(20)]
	public uint avatar_frame; // 0x70
	[ProtoMember(21)]
	public RecruitTeamMemberHighLight cs_highlight; // 0x78
	[ProtoMember(22)]
	public RecruitTeamMemberHighLight br_highlight; // 0x80
	[ProtoMember(23)]
	public RecruitTeamMemberHighLight hippo_highlight; // 0x88
	[ProtoMember(24)]
	public RecruitTeamMemberHighLight cs_peak_highlight; // 0x90

	// Methods

	// RVA: 0x220902C Offset: 0x220902C VA: 0x220902C
	public void .ctor() { }
}
