// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class BriefProfile // TypeDefIndex: 1632
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string nickname; // 0x10
	[ProtoMember(2)]
	public uint head_pic; // 0x18
	[ProtoMember(3)]
	public uint banner_id; // 0x1C
	[ProtoMember(4)]
	public uint rank; // 0x20
	[ProtoMember(5)]
	public uint pin_id; // 0x24
	[ProtoMember(6)]
	public uint role; // 0x28
	[ProtoMember(7)]
	public uint identities; // 0x2C
	[ProtoMember(8)]
	[DefaultValue("")]
	public string clan_name; // 0x30
	[DefaultValue("")]
	[ProtoMember(9)]
	public string lock_region; // 0x38
	[ProtoMember(10)]
	public bool membership_state; // 0x40
	[ProtoMember(11)]
	public uint peak_rank_pos; // 0x44
	[ProtoMember(12)]
	public uint cs_peak_rank_pos; // 0x48
	[ProtoMember(13)]
	public BadgeInfo badge_info; // 0x50
	[ProtoMember(14)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x58
	[ProtoMember(15)]
	public uint cs_peak_point; // 0x60
	[ProtoMember(16)]
	public bool display_cs_peak_point; // 0x64
	[ProtoMember(17)]
	public uint avatar_frame; // 0x68
	[ProtoMember(18)]
	public WorkshopAccountSummaryInfo workshop_summary_info; // 0x70

	// Methods

	// RVA: 0x2200FD4 Offset: 0x2200FD4 VA: 0x2200FD4
	public void .ctor() { }
}
