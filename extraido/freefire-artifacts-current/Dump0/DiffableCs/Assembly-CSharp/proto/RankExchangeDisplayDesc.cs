// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankExchangeDisplayDesc : IMessage // TypeDefIndex: 10423
{

	// Fields
	[ProtoMember(1)]
	public uint exchange_award_id; // 0x10
	[ProtoMember(2)]
	public uint exchange_award_rank; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string exchange_store_bg_url; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] available_type; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string exchange_store_reward_url; // 0x28
	[ProtoMember(6)]
	public uint exchange_award_rank_sort_id; // 0x30

	// Methods

	// RVA: 0x3EC3DA4 Offset: 0x3EC3DA4 VA: 0x3EC3DA4
	public void .ctor() { }

	// RVA: 0x3EC3E18 Offset: 0x3EC3E18 VA: 0x3EC3E18 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
