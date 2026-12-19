// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMembershipDescRes // TypeDefIndex: 8985
{

	// Fields
	[ProtoMember(1)]
	public List<MembershipDesc> rebate_descs; // 0x10
	[ProtoMember(2)]
	public List<MembershipAwardDesc> award_descs; // 0x18
	[ProtoMember(3)]
	public List<MembershipBigAwardDesc> big_award_descs; // 0x20
	[ProtoMember(4)]
	public bool membership_switch; // 0x28
	[ProtoMember(5)]
	public bool membership_purchase_switch; // 0x29

	// Methods

	// RVA: 0x3CA6DB4 Offset: 0x3CA6DB4 VA: 0x3CA6DB4
	public void .ctor() { }
}
