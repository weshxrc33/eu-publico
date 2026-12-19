// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FriendRequestStats // TypeDefIndex: 6761
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[ProtoMember(2)]
	public bool is_read; // 0x18
	[ProtoMember(3)]
	public uint add_from; // 0x1C
	[ProtoMember(4)]
	public uint common_friends_num; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public ulong[] common_friend_ids; // 0x28
	[ProtoMember(6)]
	public uint friend_platform_type; // 0x30

	// Methods

	// RVA: 0x3A86874 Offset: 0x3A86874 VA: 0x3A86874
	public void .ctor() { }
}
