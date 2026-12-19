// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityFestivalDesc : IMessage // TypeDefIndex: 10265
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint table_type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string table_sprite; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string language; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string event_title; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string event_lobby_icon; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string start_time; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string end_time; // 0x40
	[ProtoMember(9)]
	public uint festival_item_id; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string cdn_url; // 0x50
	[ProtoMember(11)]
	public uint affiliate_table; // 0x58
	[ProtoMember(12)]
	public uint group_id; // 0x5C
	[ProtoMember(13)]
	[DefaultValue("")]
	public string color_value; // 0x60
	[ProtoMember(14)]
	[DefaultValue("")]
	public string select_line; // 0x68
	[ProtoMember(15)]
	[DefaultValue("")]
	public string event_lobby_vfx; // 0x70
	[ProtoMember(16)]
	public uint leave_days; // 0x78
	[ProtoMember(17)]
	public uint feature_period_time; // 0x7C
	[ProtoMember(18)]
	public uint max_features; // 0x80
	[ProtoMember(19)]
	public long patch_note_top_time; // 0x88
	[DefaultValue("")]
	[ProtoMember(20)]
	public string icon_cdn_url; // 0x90
	[ProtoMember(21)]
	public uint sort_id; // 0x98

	// Methods

	// RVA: 0x3DBE948 Offset: 0x3DBE948 VA: 0x3DBE948
	public void .ctor() { }

	// RVA: 0x3DBEA4C Offset: 0x3DBEA4C VA: 0x3DBEA4C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
