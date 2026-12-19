// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBPAllDescsRes : IMessage // TypeDefIndex: 8269
{

	// Fields
	[ProtoMember(1)]
	public EventSettingDesc event_setting; // 0x10
	[ProtoMember(2)]
	public BPEventExpression event_expression; // 0x18
	[ProtoMember(3)]
	public List<BPGoods> goods; // 0x20
	[ProtoMember(4)]
	public BPCycleGoods cycle_goods; // 0x28
	[ProtoMember(5)]
	public BPPrice price; // 0x30
	[ProtoMember(7)]
	public BPSubscribe subscribe; // 0x38
	[ProtoMember(8)]
	public List<EPDailyProcessRewardDesc> daily_process_reward_desc; // 0x40
	[ProtoMember(10)]
	public List<ChallengeDesc> daily_challenge; // 0x48
	[ProtoMember(11)]
	public List<ChallengeDesc> weekly_challenge; // 0x50
	[ProtoMember(12)]
	public List<ChallengeDesc> weekly_challenge_pool; // 0x58
	[ProtoMember(13)]
	public BPPrice next_price; // 0x60

	// Methods

	// RVA: 0x3BAF988 Offset: 0x3BAF988 VA: 0x3BAF988
	public void .ctor() { }

	// RVA: 0x3BAFB04 Offset: 0x3BAFB04 VA: 0x3BAFB04 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
