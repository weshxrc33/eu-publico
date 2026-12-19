// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPotentiaBSettingRes // TypeDefIndex: 9185
{

	// Fields
	[ProtoMember(1)]
	public List<PotentiaBFiveDimensionalDesc> five_dimensional; // 0x10
	[ProtoMember(2)]
	public PotentiaBSettingDesc setting; // 0x18
	[ProtoMember(3)]
	public List<PotentiaBStarRewardDesc> star_reward; // 0x20
	[ProtoMember(4)]
	public List<PoolRankRewardDesc> pool_rank_reward; // 0x28
	[ProtoMember(5)]
	public List<ClientPotentiaBBooyahRuleDesc> booyah_point_rule; // 0x30

	// Methods

	// RVA: 0x3CAEC60 Offset: 0x3CAEC60 VA: 0x3CAEC60
	public void .ctor() { }
}
