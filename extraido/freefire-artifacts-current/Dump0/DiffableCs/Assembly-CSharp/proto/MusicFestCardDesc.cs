// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MusicFestCardDesc // TypeDefIndex: 10661
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string card_icon1; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string card_icon2; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string card_text1; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string card_text2; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string default_cdn; // 0x38
	[ProtoMember(8)]
	public uint go_pos; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string sub_go_pos; // 0x48

	// Methods

	// RVA: 0x3FBD2A0 Offset: 0x3FBD2A0 VA: 0x3FBD2A0
	public void .ctor() { }
}
