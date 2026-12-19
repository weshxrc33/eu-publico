// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SupercarSettingDesc // TypeDefIndex: 10570
{

	// Fields
	[ProtoMember(1)]
	public uint length; // 0x10
	[ProtoMember(2)]
	public uint second_level_speed; // 0x14
	[ProtoMember(3)]
	public uint third_level_speed; // 0x18
	[ProtoMember(4)]
	public uint max_speed; // 0x1C
	[ProtoMember(5)]
	public uint token_id; // 0x20
	[ProtoMember(6)]
	public uint speed_per_token; // 0x24
	[ProtoMember(7)]
	public uint speed_per_help; // 0x28
	[ProtoMember(8)]
	public uint tokens_feed_back_help; // 0x2C
	[ProtoMember(9)]
	public AwardDesc helper_award; // 0x30
	[DefaultValue("")]
	[ProtoMember(10)]
	public string web_event_url; // 0x38
	[ProtoMember(11)]
	public uint web_event_start_timestamp; // 0x40
	[ProtoMember(12)]
	public uint web_event_end_timestamp; // 0x44
	[DefaultValue("")]
	[ProtoMember(13)]
	public string share_web_page_url; // 0x48

	// Methods

	// RVA: 0x3FB97E8 Offset: 0x3FB97E8 VA: 0x3FB97E8
	public void .ctor() { }
}
