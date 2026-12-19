// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSEPClaimRewardReq // TypeDefIndex: 8239
{

	// Fields
	[ProtoMember(1)]
	public List<unlock> unlock_reward; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public bool claim_max_reward; // 0x20

	// Methods

	// RVA: 0x3BAE658 Offset: 0x3BAE658 VA: 0x3BAE658
	public void .ctor() { }
}
