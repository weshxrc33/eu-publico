// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateAccountCollectionCustomItemReq // TypeDefIndex: 10015
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string custom_info; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	public ulong room_id; // 0x28
	[ProtoMember(5)]
	public int source; // 0x30
	[ProtoMember(6)]
	public List<ItemCollectionCustomLog> custom_contents; // 0x38
	[ProtoMember(7)]
	public ulong shard_key; // 0x40
	[ProtoMember(8)]
	public uint game_mode; // 0x48

	// Methods

	// RVA: 0x3DB9420 Offset: 0x3DB9420 VA: 0x3DB9420
	public void .ctor() { }
}
