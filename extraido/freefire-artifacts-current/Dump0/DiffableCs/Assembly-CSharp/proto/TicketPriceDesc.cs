// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TicketPriceDesc : IMessage // TypeDefIndex: 10389
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(3)]
	public EInventory.CurrencyType cost_type; // 0x20
	[ProtoMember(4)]
	public uint cost_value; // 0x24
	[ProtoMember(5)]
	public uint bundle_value; // 0x28
	[ProtoMember(6)]
	public uint bundle_badge; // 0x2C
	[ProtoMember(7)]
	public uint bundle_reward_item1; // 0x30
	[ProtoMember(8)]
	public uint bundle_reward_num1; // 0x34
	[ProtoMember(9)]
	public uint bundle_reward_time1; // 0x38
	[ProtoMember(10)]
	public bool is_customized; // 0x3C
	[DefaultValue("")]
	[ProtoMember(11)]
	public string customize_start_time; // 0x40
	[DefaultValue("")]
	[ProtoMember(12)]
	public string customize_end_time; // 0x48
	[ProtoMember(13)]
	public long customize_start_timestamp; // 0x50
	[ProtoMember(14)]
	public long customize_end_timestamp; // 0x58

	// Methods

	// RVA: 0x3EBF9C4 Offset: 0x3EBF9C4 VA: 0x3EBF9C4
	public void .ctor() { }

	// RVA: 0x3EBFA48 Offset: 0x3EBFA48 VA: 0x3EBFA48 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
