// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UGCPlayerStats // TypeDefIndex: 8879
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nickname; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string clan_name; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x28
	[ProtoMember(5)]
	public uint banner_id; // 0x2C
	[ProtoMember(6)]
	public uint avatar_id; // 0x30
	[ProtoMember(7)]
	public uint role; // 0x34
	[ProtoMember(8)]
	public uint liked; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string lock_region; // 0x40
	[ProtoMember(10)]
	public bool is_mvp; // 0x48
	[ProtoMember(11)]
	public bool is_quit; // 0x49
	[ProtoMember(12)]
	public uint relation_mask; // 0x4C
	[ProtoMember(13, IsPacked = true)]
	public int[] score_to_show; // 0x50
	[ProtoMember(14)]
	public uint global_rank; // 0x58
	[ProtoMember(15)]
	public uint custom_result; // 0x5C
	[ProtoMember(16)]
	public List<string> custom_score_name; // 0x60
	[ProtoMember(17)]
	public List<string> custom_score_value; // 0x68
	[ProtoMember(19)]
	public BadgeInfo badge_info; // 0x70
	[ProtoMember(20)]
	public bool membership_privilege; // 0x78
	[ProtoMember(21)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x80
	[ProtoMember(22)]
	public uint avatar_frame; // 0x88

	// Methods

	// RVA: 0x3CA36B4 Offset: 0x3CA36B4 VA: 0x3CA36B4
	public void .ctor() { }
}
