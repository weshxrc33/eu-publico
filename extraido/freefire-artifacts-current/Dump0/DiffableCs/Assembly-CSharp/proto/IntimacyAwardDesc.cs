// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class IntimacyAwardDesc // TypeDefIndex: 10453
{

	// Fields
	[ProtoMember(1)]
	public EFriend.RelationType relation_type; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[ProtoMember(4)]
	public EFriend.IntimacyAwardType intimacy_award_type; // 0x20

	// Methods

	// RVA: 0x3EC6284 Offset: 0x3EC6284 VA: 0x3EC6284
	public void .ctor() { }
}
