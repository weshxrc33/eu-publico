// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopEditorChoiceDesc // TypeDefIndex: 10686
{

	// Fields
	[ProtoMember(1)]
	public uint choice_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[ProtoMember(3)]
	public uint type; // 0x20
	[ProtoMember(4)]
	public uint order; // 0x24
	[ProtoMember(5)]
	[DefaultValue("")]
	public string title; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string desc; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string cover_cdn; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string content_cdn; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string text; // 0x48
	[ProtoMember(10, IsPacked = true)]
	public uint[] include_map_ids; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string gopos; // 0x58
	[DefaultValue("")]
	[ProtoMember(13)]
	public string sub_gopos; // 0x60
	[ProtoMember(14)]
	public long shelf_time; // 0x68
	[ProtoMember(15)]
	public long under_time; // 0x70
	[ProtoMember(16)]
	public uint enable_direct_gopos; // 0x78
	[ProtoMember(17)]
	public uint series_id; // 0x7C
	[ProtoMember(18)]
	[DefaultValue("")]
	public string map_code; // 0x80
	[ProtoMember(19)]
	public uint tag_display; // 0x88

	// Methods

	// RVA: 0x3FBDB9C Offset: 0x3FBDB9C VA: 0x3FBDB9C
	public void .ctor() { }
}
