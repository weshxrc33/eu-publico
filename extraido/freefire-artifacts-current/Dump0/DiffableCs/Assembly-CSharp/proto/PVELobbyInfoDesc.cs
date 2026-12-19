// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVELobbyInfoDesc // TypeDefIndex: 10830
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint difficulty; // 0x14
	[ProtoMember(3)]
	public bool is_limited_time; // 0x18
	[ProtoMember(4)]
	public uint sort_id; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string difficulty_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(7)]
	public string difficulty_data_type; // 0x28
	[ProtoMember(9)]
	public bool is_default_difficulty; // 0x30
	[ProtoMember(10)]
	[DefaultValue("")]
	public string difficulty_cdn; // 0x38
	[ProtoMember(11)]
	public AwardDesc award; // 0x40
	[ProtoMember(12)]
	[DefaultValue("")]
	public string award_name; // 0x48
	[DefaultValue("")]
	[ProtoMember(13)]
	public string difficulty_lock_cdn; // 0x50
	[DefaultValue("")]
	[ProtoMember(15)]
	public string workshop_code; // 0x58
	[DefaultValue("")]
	[ProtoMember(16)]
	public string leaderboard_cdn; // 0x60

	// Methods

	// RVA: 0x40A698C Offset: 0x40A698C VA: 0x40A698C
	public void .ctor() { }
}
