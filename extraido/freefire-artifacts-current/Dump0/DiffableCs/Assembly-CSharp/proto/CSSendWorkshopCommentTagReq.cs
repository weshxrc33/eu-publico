// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSendWorkshopCommentTagReq // TypeDefIndex: 8891
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] comment_tags; // 0x18
	[ProtoMember(3)]
	public uint comment_scene; // 0x20
	[ProtoMember(4)]
	public ulong match_id; // 0x28

	// Methods

	// RVA: 0x3CA3EFC Offset: 0x3CA3EFC VA: 0x3CA3EFC
	public void .ctor() { }
}
