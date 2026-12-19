// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimPotentiaBRewardsRes // TypeDefIndex: 9188
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.PotentiaBClaimRewardsType reward_type; // 0x10
	[ProtoMember(2)]
	public AwardData rewards; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] claim_star_id_list; // 0x20
	[ProtoMember(4)]
	public ExchangeChangeData exchange_awards; // 0x28

	// Methods

	// RVA: 0x3CAEDF8 Offset: 0x3CAEDF8 VA: 0x3CAEDF8
	public void .ctor() { }
}
