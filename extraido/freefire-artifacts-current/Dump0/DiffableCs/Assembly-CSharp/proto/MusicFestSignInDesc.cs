// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MusicFestSignInDesc // TypeDefIndex: 10663
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint start_timestamp; // 0x14
	[ProtoMember(3)]
	public uint end_timestamp; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string today_pic; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string sign_in_desc; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string next_pic; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string next_desc; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string today_activity_pic; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string today_activity_pic_desc; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string go_pos_text; // 0x50
	[ProtoMember(11)]
	public uint go_pos; // 0x58
	[DefaultValue("")]
	[ProtoMember(12)]
	public string sub_go_pos; // 0x60
	[DefaultValue("")]
	[ProtoMember(13)]
	public string character; // 0x68
	[ProtoMember(14)]
	[DefaultValue("")]
	public string next_char; // 0x70

	// Methods

	// RVA: 0x3FBD35C Offset: 0x3FBD35C VA: 0x3FBD35C
	public void .ctor() { }
}
