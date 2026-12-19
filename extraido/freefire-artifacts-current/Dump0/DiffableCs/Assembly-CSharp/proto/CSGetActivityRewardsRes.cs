// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetActivityRewardsRes // TypeDefIndex: 7915
{

	// Fields
	[ProtoMember(1)]
	public AwardData awards; // 0x10
	[ProtoMember(2)]
	public List<ActivityUpdateInfo> update_activitys; // 0x18
	[ProtoMember(3)]
	public ExchangeChangeData exchange_awards; // 0x20

	// Methods

	// RVA: 0x3BA0144 Offset: 0x3BA0144 VA: 0x3BA0144
	public void .ctor() { }
}
