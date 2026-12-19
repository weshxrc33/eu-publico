// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSubmitCreatorFeedbackReq // TypeDefIndex: 8888
{

	// Fields
	[ProtoMember(1)]
	public uint feedback_type; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string description; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string language; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string platform; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string device_model; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string os_version; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string project_id; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string project_name; // 0x48
	[DefaultValue("")]
	[ProtoMember(9)]
	public string project_url; // 0x50
	[ProtoMember(10)]
	public List<string> screenshot_urls; // 0x58
	[ProtoMember(11)]
	public List<string> video_urls; // 0x60
	[ProtoMember(12)]
	public uint template_type; // 0x68
	[ProtoMember(13)]
	public uint group_mode; // 0x6C
	[ProtoMember(14)]
	[DefaultValue("")]
	public string editor_version; // 0x70
	[ProtoMember(15)]
	[DefaultValue("")]
	public string game_version; // 0x78
	[ProtoMember(16)]
	[DefaultValue("")]
	public string resource_version; // 0x80
	[ProtoMember(17)]
	[DefaultValue("")]
	public string network_type; // 0x88
	[ProtoMember(18)]
	public uint module_selection; // 0x90
	[ProtoMember(19)]
	[DefaultValue("")]
	public string report_log; // 0x98

	// Methods

	// RVA: 0x3CA3CA8 Offset: 0x3CA3CA8 VA: 0x3CA3CA8
	public void .ctor() { }
}
