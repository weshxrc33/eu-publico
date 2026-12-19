// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseCollectionActionsReq // TypeDefIndex: 7756
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public ulong room_id; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] collection_actions; // 0x20
	[ProtoMember(4)]
	public List<RandomSkinInfo> random_actions; // 0x28
	[ProtoMember(5)]
	public ulong shard_key; // 0x30
	[ProtoMember(6)]
	public uint game_mode; // 0x38

	// Methods

	// RVA: 0x3A9ACE0 Offset: 0x3A9ACE0 VA: 0x3A9ACE0
	public void .ctor() { }
}
