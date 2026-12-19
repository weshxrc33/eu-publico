// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Gameserver2ServicePkg // TypeDefIndex: 6627
{

	// Fields
	[ProtoMember(1)]
	public EGameServerManager.Proto cmd; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public ulong account_id; // 0x18
	[ProtoMember(6)]
	public byte[] data; // 0x20
	[ProtoMember(8)]
	public ulong group_id; // 0x28
	[ProtoMember(9)]
	public ulong pre_group_id; // 0x30
	[ProtoMember(10)]
	public ulong match_id; // 0x38
	[ProtoMember(11)]
	public ulong room_id; // 0x40
	[ProtoMember(12)]
	public long sent_ts; // 0x48
	[ProtoMember(13)]
	public uint game_mode; // 0x50
	[ProtoMember(14)]
	public ulong shard_key; // 0x58

	// Methods

	// RVA: 0x398B7B4 Offset: 0x398B7B4 VA: 0x398B7B4
	public void .ctor() { }
}
