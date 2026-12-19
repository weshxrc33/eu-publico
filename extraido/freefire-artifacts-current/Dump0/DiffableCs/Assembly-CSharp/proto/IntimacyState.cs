// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class IntimacyState // TypeDefIndex: 6756
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[ProtoMember(2)]
	public EFriend.RelationType relation_type; // 0x18
	[ProtoMember(3)]
	public uint intimacy; // 0x1C
	[ProtoMember(4)]
	public long create_at; // 0x20
	[ProtoMember(5)]
	public uint maintain_days; // 0x28
	[ProtoMember(6)]
	public EFriend.SpecialFriendState state; // 0x2C
	[ProtoMember(7)]
	public long request_at; // 0x30
	[ProtoMember(8)]
	public bool is_visible; // 0x38
	[ProtoMember(9)]
	public bool enable_friend_skill; // 0x39

	// Methods

	// RVA: 0x3A867B8 Offset: 0x3A867B8 VA: 0x3A867B8
	public void .ctor() { }
}
