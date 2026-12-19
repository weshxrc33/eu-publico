// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TreasureBoxInfo // TypeDefIndex: 7244
{

	// Fields
	[ProtoMember(1)]
	public uint treasure_id; // 0x10
	[ProtoMember(2)]
	public ulong trans_id; // 0x18
	[ProtoMember(3)]
	public ETreasureBox.BoxType box_type; // 0x20
	[ProtoMember(4)]
	public uint item_cnt; // 0x24
	[ProtoMember(5)]
	public bool is_crate_box; // 0x28

	// Methods

	// RVA: 0x3A8EC68 Offset: 0x3A8EC68 VA: 0x3A8EC68
	public void .ctor() { }
}
