// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetUploadWorkshopURLRes // TypeDefIndex: 8881
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public long update_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string project_settings_url; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string export_settings_url; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string open_attributes_ext_url; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string map_cover_url; // 0x38
	[ProtoMember(8)]
	public List<string> map_screenshot_urls; // 0x40
	[ProtoMember(9)]
	public List<string> customize_resource_screenshot_urls; // 0x48
	[ProtoMember(10)]
	public bool is_map_cover_need_audit; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string client_export_settings_url; // 0x58
	[ProtoMember(12)]
	public List<string> loading_image_upload_urls; // 0x60

	// Methods

	// RVA: 0x3CA3A68 Offset: 0x3CA3A68 VA: 0x3CA3A68
	public void .ctor() { }
}
