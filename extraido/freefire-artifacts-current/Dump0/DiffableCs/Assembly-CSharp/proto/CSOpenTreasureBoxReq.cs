// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSOpenTreasureBoxReq // TypeDefIndex: 7865
{

	// Fields
	[ProtoMember(1)]
	public uint treasure_id; // 0x10
	[ProtoMember(2)]
	public ulong trans_id; // 0x18
	[ProtoMember(3)]
	public ETreasureBox.BoxType box_type; // 0x20
	[ProtoMember(4)]
	public bool can_get_unique; // 0x24
	[ProtoMember(5)]
	public uint item_cnt; // 0x28
	[ProtoMember(6)]
	public bool is_crate_treasure; // 0x2C
	[ProtoMember(7)]
	public bool is_auto_open; // 0x2D

	// Methods

	// RVA: 0x3B9D058 Offset: 0x3B9D058 VA: 0x3B9D058
	public void .ctor() { }
}
