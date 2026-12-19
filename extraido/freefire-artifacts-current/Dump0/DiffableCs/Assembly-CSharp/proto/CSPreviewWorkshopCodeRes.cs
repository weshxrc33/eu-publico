// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPreviewWorkshopCodeRes // TypeDefIndex: 8847
{

	// Fields
	[ProtoMember(1)]
	public byte[] workshop_settings; // 0x10
	[ProtoMember(2)]
	public byte[] mode_settings; // 0x18
	[ProtoMember(3)]
	public byte[] object_attribute_settings; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string project_settings_url; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string export_settings_url; // 0x30
	[ProtoMember(6)]
	public uint map_id; // 0x38
	[ProtoMember(7)]
	public ulong author_id; // 0x40

	// Methods

	// RVA: 0x3CA2A78 Offset: 0x3CA2A78 VA: 0x3CA2A78
	public void .ctor() { }
}
