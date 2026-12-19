// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VetBarrageInfo // TypeDefIndex: 8149
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint intimacy_value; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string nickname; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28
	[ProtoMember(5)]
	public ExternalIconInfo external_icon_info; // 0x30
	[ProtoMember(6)]
	public uint br_wining_streaks; // 0x38
	[ProtoMember(7)]
	public uint cs_wining_streaks; // 0x3C
	[ProtoMember(8)]
	public uint max_br_rank; // 0x40
	[ProtoMember(9)]
	public uint max_br_peak_rank_pos; // 0x44
	[ProtoMember(10)]
	public uint max_cs_rank; // 0x48
	[ProtoMember(11)]
	public uint max_cs_peak_rank_pos; // 0x4C
	[ProtoMember(12)]
	public uint lb_cs_rank; // 0x50
	[ProtoMember(13)]
	public uint lb_br_rank; // 0x54
	[DefaultValue("")]
	[ProtoMember(14)]
	public string lb_wp_region; // 0x58
	[ProtoMember(15)]
	public uint lb_wp_title_cfg_id; // 0x60
	[ProtoMember(16)]
	public ulong lb_wp_leaderboard_id; // 0x68
	[ProtoMember(17)]
	public uint lb_wp_weapon_id; // 0x70
	[ProtoMember(18)]
	public uint lb_wp_rank; // 0x74

	// Methods

	// RVA: 0x3BA7868 Offset: 0x3BA7868 VA: 0x3BA7868
	public void .ctor() { }
}
