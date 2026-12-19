// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVERoundInfoDesc // TypeDefIndex: 10829
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint round_id; // 0x14
	[ProtoMember(3)]
	public uint difficulty; // 0x18
	[ProtoMember(4)]
	public uint drop_item_id; // 0x1C
	[ProtoMember(5)]
	public uint drop_count; // 0x20
	[ProtoMember(6)]
	public bool is_unlock_level; // 0x24
	[ProtoMember(7)]
	public bool is_limited_time; // 0x25
	[DefaultValue("")]
	[ProtoMember(8)]
	public string unlock_level_param; // 0x28

	// Methods

	// RVA: 0x40A6928 Offset: 0x40A6928 VA: 0x40A6928
	public void .ctor() { }
}
