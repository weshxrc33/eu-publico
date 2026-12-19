// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSendWorkshopCommentReq // TypeDefIndex: 10225
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string content; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x20
	[ProtoMember(4)]
	public uint comment_scene; // 0x28
	[ProtoMember(5)]
	public uint feedback_type; // 0x2C

	// Methods

	// RVA: 0x3DBC538 Offset: 0x3DBC538 VA: 0x3DBC538
	public void .ctor() { }
}
