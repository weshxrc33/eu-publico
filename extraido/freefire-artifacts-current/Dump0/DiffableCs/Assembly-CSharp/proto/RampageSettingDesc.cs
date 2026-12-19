// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RampageSettingDesc // TypeDefIndex: 10544
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string main_cdn; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string b_character_cdn; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string l_character_cdn; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string b_store_cdn; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string l_store_cdn; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string b_signup_cdn; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string l_signup_cdn; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string web_link; // 0x48
	[ProtoMember(9)]
	public uint mode_id; // 0x50
	[ProtoMember(10)]
	public uint points_id; // 0x54
	[ProtoMember(11)]
	public uint token_id; // 0x58
	[DefaultValue("")]
	[ProtoMember(12)]
	public string b_reward; // 0x60
	[ProtoMember(13)]
	[DefaultValue("")]
	public string l_reward; // 0x68
	[ProtoMember(14)]
	public uint pp_start_timestamp; // 0x70
	[ProtoMember(15)]
	public uint peak_day_reward_id; // 0x74
	[ProtoMember(16)]
	[DefaultValue("")]
	public string winner_reward_cdn; // 0x78

	// Methods

	// RVA: 0x3FB8AD0 Offset: 0x3FB8AD0 VA: 0x3FB8AD0
	public void .ctor() { }
}
