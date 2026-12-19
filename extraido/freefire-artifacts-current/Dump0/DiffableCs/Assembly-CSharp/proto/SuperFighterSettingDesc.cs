// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SuperFighterSettingDesc // TypeDefIndex: 10567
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
	public uint sugar_id; // 0x38
	[ProtoMember(9)]
	public uint token_id; // 0x3C
	[ProtoMember(10)]
	[DefaultValue("")]
	public string web_url; // 0x40

	// Methods

	// RVA: 0x3FB9774 Offset: 0x3FB9774 VA: 0x3FB9774
	public void .ctor() { }
}
