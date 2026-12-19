// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankYearAutoOpenedDetail // TypeDefIndex: 7569
{

	// Fields
	[ProtoMember(1)]
	public List<RankYearGrandReward> big_rewards; // 0x10
	[ProtoMember(2)]
	public uint middle_chest_count; // 0x18
	[ProtoMember(3)]
	public List<Item> middle_rewards; // 0x20
	[ProtoMember(4)]
	public uint small_chest_count; // 0x28
	[ProtoMember(5)]
	public List<Item> small_rewards; // 0x30
	[ProtoMember(6)]
	public uint small_chest_pity; // 0x38
	[ProtoMember(7)]
	public uint opened_count; // 0x3C
	[ProtoMember(8)]
	public uint coins_gained; // 0x40
	[ProtoMember(9)]
	public uint gems_gained; // 0x44
	[ProtoMember(10)]
	public List<ExchangedAward> exchanged_awards; // 0x48
	[ProtoMember(11)]
	public uint small_coins_gained; // 0x50
	[ProtoMember(12)]
	public uint middle_coins_gained; // 0x54

	// Methods

	// RVA: 0x3A95014 Offset: 0x3A95014 VA: 0x3A95014
	public void .ctor() { }
}
