// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopExportSettingRes // TypeDefIndex: 9001
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string export_settings_url; // 0x10
	[ProtoMember(2)]
	public List<WorkshopExportSetting> binding_export_settings; // 0x18

	// Methods

	// RVA: 0x3CA9120 Offset: 0x3CA9120 VA: 0x3CA9120
	public void .ctor() { }
}
