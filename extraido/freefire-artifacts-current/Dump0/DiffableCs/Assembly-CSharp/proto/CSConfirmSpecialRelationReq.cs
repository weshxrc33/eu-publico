// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConfirmSpecialRelationReq // TypeDefIndex: 8128
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[ProtoMember(2)]
	public EFriend.RelationType relation_type; // 0x18
	[ProtoMember(3)]
	public bool is_create; // 0x1C

	// Methods

	// RVA: 0x3BA73F8 Offset: 0x3BA73F8 VA: 0x3BA73F8
	public void .ctor() { }
}
