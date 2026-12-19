// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class FriendReq // TypeDefIndex: 1743
{

	// Fields
	[ProtoMember(1)]
	public ulong adder; // 0x10
	[ProtoMember(3)]
	public ulong addee; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string lock_region; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string noti_region; // 0x28
	[ProtoMember(6)]
	public uint common_friends_num; // 0x30
	[ProtoMember(7)]
	public uint add_from; // 0x34
	[ProtoMember(8, IsPacked = true)]
	public ulong[] common_friend_ids; // 0x38
	[ProtoMember(9)]
	public uint booyah_times; // 0x40
	[ProtoMember(10)]
	public uint saving_times; // 0x44
	[ProtoMember(11)]
	public uint match_times; // 0x48
	[ProtoMember(12)]
	public uint adder_platform_type; // 0x4C

	// Methods

	// RVA: 0x22022C8 Offset: 0x22022C8 VA: 0x22022C8
	public void .ctor() { }
}
