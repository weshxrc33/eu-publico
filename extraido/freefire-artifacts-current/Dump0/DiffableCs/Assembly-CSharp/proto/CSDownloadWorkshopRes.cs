// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDownloadWorkshopRes // TypeDefIndex: 8843
{

	// Fields
	[ProtoMember(5)]
	public byte[] workshop_settings; // 0x10
	[ProtoMember(6)]
	public EWorkshop.SlotType slot_type; // 0x18
	[ProtoMember(7)]
	public uint slot_id; // 0x1C
	[ProtoMember(8)]
	public byte[] mode_settings; // 0x20
	[ProtoMember(9)]
	public byte[] object_attribute_settings; // 0x28
	[ProtoMember(10)]
	[DefaultValue("")]
	public string project_settings_url; // 0x30
	[DefaultValue("")]
	[ProtoMember(11)]
	public string export_settings_url; // 0x38

	// Methods

	// RVA: 0x3CA2934 Offset: 0x3CA2934 VA: 0x3CA2934
	public void .ctor() { }
}
