// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GachaDesc : IMessage // TypeDefIndex: 8219
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public ClientChestType chest_type; // 0x18
	[ProtoMember(3)]
	public List<GachaShowItemsWithJackpot> item_list_with_jackpot; // 0x20
	[ProtoMember(4)]
	public List<ExtraRewardDesc> extra_rewards; // 0x28
	[ProtoMember(5)]
	public List<ChestRuleDesc> chest_rules; // 0x30
	[ProtoMember(6)]
	public SharedGachaSettingDesc shared_gacha_settings; // 0x38
	[ProtoMember(7)]
	public List<SharedGachaCollectRewardDesc> shared_gacha_collect_rewards; // 0x40

	// Methods

	// RVA: 0x3BAB45C Offset: 0x3BAB45C VA: 0x3BAB45C
	public void .ctor() { }

	// RVA: 0x3BAB5E4 Offset: 0x3BAB5E4 VA: 0x3BAB5E4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
