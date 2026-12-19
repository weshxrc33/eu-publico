// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class KitchenBNPCDesc // TypeDefIndex: 10839
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint npc_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string ncp_name; // 0x18
	[ProtoMember(4)]
	public uint wish_points; // 0x20
	[ProtoMember(5)]
	public bool first_achieve_wish; // 0x24
	[DefaultValue("")]
	[ProtoMember(6)]
	public string role_story; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string role_comic_resource; // 0x30
	[DefaultValue("")]
	[ProtoMember(9)]
	public string kitchen_icon; // 0x38
	[DefaultValue("")]
	[ProtoMember(10)]
	public string kitchen_box_icon; // 0x40
	[ProtoMember(11)]
	public bool completion; // 0x48

	// Methods

	// RVA: 0x40A6F34 Offset: 0x40A6F34 VA: 0x40A6F34
	public void .ctor() { }
}
