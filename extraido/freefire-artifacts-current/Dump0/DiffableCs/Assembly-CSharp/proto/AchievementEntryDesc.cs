// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AchievementEntryDesc // TypeDefIndex: 10771
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public EAchievement.Type ach_type; // 0x14
	[ProtoMember(3)]
	public uint level; // 0x18
	[ProtoMember(4)]
	public uint achievement_sub_type; // 0x1C
	[DefaultValue("")]
	[ProtoMember(5)]
	public string name; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string desc; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string icon_cdn; // 0x30
	[ProtoMember(8)]
	public List<AwardDesc> awards; // 0x38
	[ProtoMember(9)]
	public uint rarity; // 0x40
	[ProtoMember(10)]
	public uint sort; // 0x44
	[ProtoMember(11)]
	public AchievementCdt conditions; // 0x48
	[ProtoMember(12)]
	public uint icon_uifx_type; // 0x50
	[ProtoMember(13)]
	[DefaultValue("")]
	public string event_start_time; // 0x58
	[DefaultValue("")]
	[ProtoMember(14)]
	public string logo_cdn; // 0x60
	[ProtoMember(15)]
	public uint big_event_award_id; // 0x68
	[ProtoMember(16)]
	public long start_time; // 0x70
	[ProtoMember(17)]
	public long end_time; // 0x78
	[ProtoMember(18)]
	public long open_time; // 0x80
	[ProtoMember(19)]
	public long close_time; // 0x88
	[DefaultValue("")]
	[ProtoMember(20)]
	public string hint_tips; // 0x90

	// Methods

	// RVA: 0x3FC19D8 Offset: 0x3FC19D8 VA: 0x3FC19D8
	public void .ctor() { }
}
