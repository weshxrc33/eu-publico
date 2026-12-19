// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSExchangeGachaExtraRewardRes // TypeDefIndex: 8207
{

	// Fields
	[ProtoMember(2, IsPacked = true)]
	public uint[] exchanged_reward_list; // 0x10
	[ProtoMember(3)]
	public List<ExchangedAward> extra_rewards; // 0x18
	[ProtoMember(4)]
	public List<ItemTagInfo> new_tag_items; // 0x20

	// Methods

	// RVA: 0x3BAAC10 Offset: 0x3BAAC10 VA: 0x3BAAC10
	public void .ctor() { }
}
