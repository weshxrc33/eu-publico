// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSetAntiAddictionAgeStateReq // TypeDefIndex: 8521
{

	// Fields
	[ProtoMember(1)]
	public EAntiAddiction.AgeState age_state; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string country_code; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string access_token; // 0x20

	// Methods

	// RVA: 0x3C9A8C8 Offset: 0x3C9A8C8 VA: 0x3C9A8C8
	public void .ctor() { }
}
