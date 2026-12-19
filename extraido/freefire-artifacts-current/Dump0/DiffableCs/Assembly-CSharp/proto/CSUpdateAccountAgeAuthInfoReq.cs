// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateAccountAgeAuthInfoReq // TypeDefIndex: 9942
{

	// Fields
	[ProtoMember(1)]
	public EAntiAddiction.AuthState auth_state; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string age_type; // 0x18
	[ProtoMember(3)]
	public bool player_refresh; // 0x20
	[ProtoMember(4)]
	public bool re_auth; // 0x21

	// Methods

	// RVA: 0x3DB65AC Offset: 0x3DB65AC VA: 0x3DB65AC
	public void .ctor() { }
}
