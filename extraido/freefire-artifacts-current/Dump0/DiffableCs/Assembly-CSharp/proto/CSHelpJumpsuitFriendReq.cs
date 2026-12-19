// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSHelpJumpsuitFriendReq // TypeDefIndex: 9022
{

	// Fields
	[ProtoMember(1)]
	public ulong helpee_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string helper_name; // 0x18
	[ProtoMember(3)]
	public ELimitedEvent.JumpsuitJoinType join_type; // 0x20

	// Methods

	// RVA: 0x3CA98B0 Offset: 0x3CA98B0 VA: 0x3CA98B0
	public void .ctor() { }
}
