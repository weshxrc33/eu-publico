// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRebateRewardReq // TypeDefIndex: 7917
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string login_token; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] rebate_card_ids; // 0x18

	// Methods

	// RVA: 0x3BA0234 Offset: 0x3BA0234 VA: 0x3BA0234
	public void .ctor() { }
}
