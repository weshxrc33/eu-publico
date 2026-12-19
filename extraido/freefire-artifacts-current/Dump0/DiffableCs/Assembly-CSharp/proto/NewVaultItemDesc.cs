// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewVaultItemDesc // TypeDefIndex: 10451
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public NewVaultShowType show_type; // 0x14
	[ProtoMember(3)]
	public uint tag; // 0x18
	[ProtoMember(4)]
	public long start_timestamp; // 0x20
	[ProtoMember(5)]
	public long end_timestamp; // 0x28
	[ProtoMember(6)]
	public bool is_go_pos_used; // 0x30
	[ProtoMember(7)]
	public uint go_pos_type; // 0x34
	[ProtoMember(8)]
	public uint go_pos; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string sub_go_pos; // 0x40
	[ProtoMember(10)]
	[DefaultValue("")]
	public string button_name; // 0x48

	// Methods

	// RVA: 0x3EC60B0 Offset: 0x3EC60B0 VA: 0x3EC60B0
	public void .ctor() { }
}
