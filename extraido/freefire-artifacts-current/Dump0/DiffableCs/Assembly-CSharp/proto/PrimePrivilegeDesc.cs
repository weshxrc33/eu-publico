// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimePrivilegeDesc : IMessage // TypeDefIndex: 10733
{

	// Fields
	[ProtoMember(1)]
	public uint privilege_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string icon; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string privilege_name; // 0x20
	[ProtoMember(4)]
	public uint item_id1; // 0x28
	[ProtoMember(5)]
	public uint item_id2; // 0x2C
	[ProtoMember(6)]
	public uint go_pos; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string sub_go_pos; // 0x38
	[ProtoMember(8)]
	public uint show_type; // 0x40
	[ProtoMember(9)]
	public bool can_close; // 0x44
	[ProtoMember(10)]
	[DefaultValue("")]
	public string go_pos_key; // 0x48
	[ProtoMember(11)]
	public uint guide_id; // 0x50
	[ProtoMember(12)]
	public bool is_client_show; // 0x54

	// Methods

	// RVA: 0x3FBF1F4 Offset: 0x3FBF1F4 VA: 0x3FBF1F4
	public void .ctor() { }

	// RVA: 0x3FBF288 Offset: 0x3FBF288 VA: 0x3FBF288 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
