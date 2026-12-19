// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpecificIntimacyRankAwardInfo // TypeDefIndex: 8145
{

	// Fields
	[ProtoMember(1)]
	public ulong related_friend_id; // 0x10
	[ProtoMember(2)]
	public EFriend.RelationType relation_type; // 0x18
	[ProtoMember(3)]
	public List<IntimacyRankAwardInfo> award_infos; // 0x20

	// Methods

	// RVA: 0x3BA7668 Offset: 0x3BA7668 VA: 0x3BA7668
	public void .ctor() { }
}
