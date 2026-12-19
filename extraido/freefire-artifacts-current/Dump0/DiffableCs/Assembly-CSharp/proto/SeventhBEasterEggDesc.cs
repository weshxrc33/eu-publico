// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBEasterEggDesc // TypeDefIndex: 10902
{

	// Fields
	[ProtoMember(1)]
	public uint chapter_id; // 0x10
	[ProtoMember(2)]
	public uint sub_chapter_id; // 0x14
	[ProtoMember(3)]
	public uint choose_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string title; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string content; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string sound; // 0x30
	[ProtoMember(7)]
	public uint item_id; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string sprite_name; // 0x40
	[ProtoMember(9)]
	public uint go_pos; // 0x48
	[ProtoMember(10)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x50

	// Methods

	// RVA: 0x40AA9E0 Offset: 0x40AA9E0 VA: 0x40AA9E0
	public void .ctor() { }
}
