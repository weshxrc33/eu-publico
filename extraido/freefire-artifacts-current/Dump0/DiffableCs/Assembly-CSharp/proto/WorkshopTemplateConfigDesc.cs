// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopTemplateConfigDesc // TypeDefIndex: 10833
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint template_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string map_code; // 0x18
	[ProtoMember(4)]
	public uint show_rank; // 0x20
	[ProtoMember(5)]
	public uint mark; // 0x24
	[ProtoMember(6)]
	public long shelf_timestamp; // 0x28
	[ProtoMember(7)]
	public long under_timestamp; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string map_cdn; // 0x38
	[ProtoMember(9)]
	public uint map_code_type; // 0x40
	[ProtoMember(10)]
	public uint map_id; // 0x44
	[DefaultValue("")]
	[ProtoMember(11)]
	public string tutorial_url; // 0x48

	// Methods

	// RVA: 0x40A6B38 Offset: 0x40A6B38 VA: 0x40A6B38
	public void .ctor() { }
}
