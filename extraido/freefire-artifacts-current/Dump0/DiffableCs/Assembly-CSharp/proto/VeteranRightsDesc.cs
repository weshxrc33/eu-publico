// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranRightsDesc // TypeDefIndex: 10313
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string icon; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string title; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string context; // 0x28
	[ProtoMember(6)]
	public List<string> num; // 0x30
	[ProtoMember(7)]
	public uint gopos; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string sub_gopos; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string gopos_text; // 0x48
	[ProtoMember(10)]
	public long start_time; // 0x50
	[ProtoMember(11)]
	public long end_time; // 0x58
	[DefaultValue("")]
	[ProtoMember(12)]
	public string veteran_rights_style; // 0x60

	// Methods

	// RVA: 0x3DC1B2C Offset: 0x3DC1B2C VA: 0x3DC1B2C
	public void .ctor() { }
}
