// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBSettingDesc // TypeDefIndex: 10897
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public List<string> social_user_tags; // 0x18
	[ProtoMember(3)]
	public uint share_activity_id; // 0x20
	[ProtoMember(4)]
	public bool is_open_all_chapter_share; // 0x24
	[ProtoMember(5)]
	public float map_center_posx; // 0x28
	[ProtoMember(6)]
	public float map_center_posz; // 0x2C
	[ProtoMember(7)]
	public float map_scale_x; // 0x30
	[ProtoMember(8)]
	public float map_scale_z; // 0x34
	[ProtoMember(9)]
	public uint br_season_from; // 0x38
	[ProtoMember(10)]
	public uint br_season_to; // 0x3C
	[ProtoMember(11)]
	public uint cs_season_from; // 0x40
	[ProtoMember(12)]
	public uint cs_season_to; // 0x44
	[ProtoMember(13)]
	public uint go_pos; // 0x48
	[ProtoMember(14)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x50

	// Methods

	// RVA: 0x40AA764 Offset: 0x40AA764 VA: 0x40AA764
	public void .ctor() { }
}
