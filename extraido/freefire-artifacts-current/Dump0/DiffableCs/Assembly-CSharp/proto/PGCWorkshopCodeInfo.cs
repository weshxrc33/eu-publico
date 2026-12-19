// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PGCWorkshopCodeInfo // TypeDefIndex: 7125
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public WorkshopBasicInfo workshop_basic_info; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string export_settings_url; // 0x20
	[ProtoMember(4)]
	public List<WorkshopExportSetting> binding_export_settings; // 0x28

	// Methods

	// RVA: 0x3A8D234 Offset: 0x3A8D234 VA: 0x3A8D234
	public void .ctor() { }
}
