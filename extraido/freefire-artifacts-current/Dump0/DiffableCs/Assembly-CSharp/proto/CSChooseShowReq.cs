// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseShowReq // TypeDefIndex: 7783
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] shows; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20
	[ProtoMember(4)]
	public List<RandomSkinInfo> random_shows; // 0x28
	[ProtoMember(5)]
	public ulong shard_key; // 0x30
	[ProtoMember(6)]
	public uint game_mode; // 0x38

	// Methods

	// RVA: 0x3A9B7B8 Offset: 0x3A9B7B8 VA: 0x3A9B7B8
	public void .ctor() { }
}
