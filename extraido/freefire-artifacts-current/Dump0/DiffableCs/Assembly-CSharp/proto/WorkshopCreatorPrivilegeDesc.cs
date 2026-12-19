// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopCreatorPrivilegeDesc // TypeDefIndex: 10720
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string icon; // 0x20
	[ProtoMember(4)]
	public uint tips_type; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string tips_text; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string tips_pic; // 0x38
	[ProtoMember(7)]
	public uint go_pos; // 0x40
	[ProtoMember(8)]
	public bool is_hide; // 0x44
	[ProtoMember(9)]
	public uint unlock_level; // 0x48
	[ProtoMember(10)]
	public uint weight; // 0x4C
	[DefaultValue("")]
	[ProtoMember(11)]
	public string sub_go_pos; // 0x50
	[ProtoMember(12)]
	public int is_important; // 0x58
	[ProtoMember(13)]
	public bool prefers_external; // 0x5C

	// Methods

	// RVA: 0x3FBE698 Offset: 0x3FBE698 VA: 0x3FBE698
	public void .ctor() { }
}
