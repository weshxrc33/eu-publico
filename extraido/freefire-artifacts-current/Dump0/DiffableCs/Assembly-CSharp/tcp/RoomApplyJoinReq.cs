// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomApplyJoinReq // TypeDefIndex: 2168
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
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
	public ulong participant_id; // 0x48
	[ProtoMember(12)]
	public ERoom.Type room_type; // 0x50
	[ProtoMember(13)]
	public ulong original_room_id; // 0x58
	[ProtoMember(14)]
	public ulong original_group_id; // 0x60
	[ProtoMember(15)]
	public BadgeInfo badge_info; // 0x68
	[ProtoMember(16)]
	public uint role; // 0x70
	[ProtoMember(17)]
	public bool membership_privilege; // 0x74
	[ProtoMember(18)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x78
	[ProtoMember(19)]
	public uint cs_peak_points; // 0x80
	[ProtoMember(20)]
	public bool display_cs_peak_point; // 0x84
	[ProtoMember(21)]
	public uint avatar_frame; // 0x88

	// Methods

	// RVA: 0x220D80C Offset: 0x220D80C VA: 0x220D80C
	public void .ctor() { }
}
