// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SutoritoSettingDesc // TypeDefIndex: 10573
{

	// Fields
	[ProtoMember(1)]
	public uint big_reward_round; // 0x10
	[ProtoMember(2)]
	public AwardDesc big_reward; // 0x18
	[ProtoMember(3)]
	public AwardDesc defeat_reward; // 0x20
	[ProtoMember(4)]
	public uint mission_start; // 0x28
	[ProtoMember(5)]
	public uint mission_end; // 0x2C
	[ProtoMember(6)]
	public uint web_event_start; // 0x30
	[ProtoMember(7)]
	public uint web_event_end; // 0x34
	[ProtoMember(8)]
	[DefaultValue("")]
	public string web_url; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string web_cdn; // 0x40
	[ProtoMember(10)]
	public uint rev_start; // 0x48
	[ProtoMember(11)]
	public uint rev_end; // 0x4C
	[ProtoMember(12)]
	[DefaultValue("")]
	public string rev_gopos; // 0x50
	[ProtoMember(13)]
	[DefaultValue("")]
	public string rev_sub_gopos; // 0x58
	[DefaultValue("")]
	[ProtoMember(14)]
	public string rev_cdn; // 0x60
	[ProtoMember(15)]
	public uint token_id; // 0x68
	[ProtoMember(16)]
	public uint sugar_id; // 0x6C

	// Methods

	// RVA: 0x3FB98C8 Offset: 0x3FB98C8 VA: 0x3FB98C8
	public void .ctor() { }
}
