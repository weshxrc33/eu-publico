// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseHeadPicReq // TypeDefIndex: 7776
{

	// Fields
	[ProtoMember(1)]
	public uint head_pic; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20
	[ProtoMember(4)]
	public bool is_uninstall_external_icon; // 0x28
	[ProtoMember(5)]
	public ulong shard_key; // 0x30
	[ProtoMember(6)]
	public uint game_mode; // 0x38

	// Methods

	// RVA: 0x3A9AF0C Offset: 0x3A9AF0C VA: 0x3A9AF0C
	public void .ctor() { }
}
