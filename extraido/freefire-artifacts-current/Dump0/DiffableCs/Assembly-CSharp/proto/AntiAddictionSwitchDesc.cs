// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiAddictionSwitchDesc : IMessage // TypeDefIndex: 10483
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string country; // 0x10
	[ProtoMember(2)]
	public bool function_switch; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string limit_age; // 0x20
	[ProtoMember(4)]
	public bool children_group; // 0x28
	[ProtoMember(5)]
	public bool skip; // 0x29
	[DefaultValue("")]
	[ProtoMember(6)]
	public string remind_cdn; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string ban_mode_cdn; // 0x38
	[ProtoMember(8)]
	public bool age_certification_switch; // 0x40
	[ProtoMember(9, IsPacked = true)]
	public uint[] phone_num_control_list; // 0x48
	[ProtoMember(10)]
	public uint cd_time; // 0x50
	[ProtoMember(11)]
	public uint daily_reset_hour; // 0x54
	[ProtoMember(12)]
	public bool lobby_time_switch; // 0x58
	[ProtoMember(13)]
	public bool message_send_switch; // 0x59
	[DefaultValue("")]
	[ProtoMember(14)]
	public string region; // 0x60
	[ProtoMember(15)]
	public bool ugc_offline_time_switch; // 0x68
	[ProtoMember(16)]
	public EAntiAddiction.AntiAddictionType anti_addiction_type; // 0x6C
	[ProtoMember(17)]
	public EAntiAddiction.PlayTimeResetType play_time_reset_type; // 0x70

	// Methods

	// RVA: 0x3EC833C Offset: 0x3EC833C VA: 0x3EC833C
	public void .ctor() { }

	// RVA: 0x3EC83E0 Offset: 0x3EC83E0 VA: 0x3EC83E0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
