// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopInfo // TypeDefIndex: 7066
{

	// Fields
	[ProtoMember(4)]
	public byte[] workshop_settings; // 0x10
	[DefaultValue("")]
	[ProtoMember(5)]
	public string workshop_code; // 0x18
	[ProtoMember(8)]
	public WorkshopBasicInfo workshop_basic_info; // 0x20
	[ProtoMember(9)]
	public byte[] object_attribute_settings; // 0x28
	[DefaultValue("")]
	[ProtoMember(10)]
	public string project_settings_url; // 0x30
	[ProtoMember(11)]
	[DefaultValue("")]
	public string export_settings_url; // 0x38
	[ProtoMember(12)]
	public WorkshopRoomFreeInfo workshop_room_free_info; // 0x40
	[ProtoMember(13)]
	public bool allow_quick_join; // 0x48
	[ProtoMember(14)]
	public WorkshopTagMatchInfo tag_match_info; // 0x50
	[ProtoMember(15)]
	public byte[] open_attributes; // 0x58
	[ProtoMember(17)]
	public WorkshopLocalization localization; // 0x60
	[ProtoMember(18)]
	public WorkshopMatchmakingRule matchmaking_rule; // 0x68
	[ProtoMember(19)]
	public ShortWorkshopCodeInfo short_workshop_code_info; // 0x70
	[ProtoMember(20)]
	public uint resource_perm_mark; // 0x78
	[DefaultValue("")]
	[ProtoMember(21)]
	public string client_export_settings_url; // 0x80
	[ProtoMember(22)]
	public List<WorkshopExportSetting> binding_export_settings; // 0x88

	// Methods

	// RVA: 0x3A8B258 Offset: 0x3A8B258 VA: 0x3A8B258
	public void .ctor() { }
}
