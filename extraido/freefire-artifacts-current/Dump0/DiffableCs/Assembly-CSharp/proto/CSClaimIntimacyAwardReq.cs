// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimIntimacyAwardReq // TypeDefIndex: 8147
{

	// Fields
	[ProtoMember(1)]
	public ulong related_friend_id; // 0x10
	[ProtoMember(2)]
	public EFriend.RelationType relation_type; // 0x18
	[ProtoMember(3)]
	public uint intimacy_level; // 0x1C

	// Methods

	// RVA: 0x3BA77D4 Offset: 0x3BA77D4 VA: 0x3BA77D4
	public void .ctor() { }
}
