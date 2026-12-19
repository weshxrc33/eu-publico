// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GetAntiAddictionInfoRes // TypeDefIndex: 6890
{

	// Fields
	[ProtoMember(1)]
	public AccountAntiAddictionInfo anti_addiction_info; // 0x10
	[ProtoMember(2)]
	public AntiAddictionAgeAuthInfo br_auth_info; // 0x18
	[ProtoMember(3)]
	public AntiAddictionAgeAuthInfo tr_auth_info; // 0x20

	// Methods

	// RVA: 0x3A88428 Offset: 0x3A88428 VA: 0x3A88428
	public void .ctor() { }
}
