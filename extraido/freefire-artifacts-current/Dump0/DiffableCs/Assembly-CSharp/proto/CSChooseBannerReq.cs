// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseBannerReq // TypeDefIndex: 7775
{

	// Fields
	[ProtoMember(1)]
	public uint banner_id; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20
	[ProtoMember(4)]
	public ulong shard_key; // 0x28
	[ProtoMember(5)]
	public uint game_mode; // 0x30

	// Methods

	// RVA: 0x3A9AF04 Offset: 0x3A9AF04 VA: 0x3A9AF04
	public void .ctor() { }
}
