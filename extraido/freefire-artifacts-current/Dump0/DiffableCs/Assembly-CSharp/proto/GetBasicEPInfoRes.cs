// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GetBasicEPInfoRes : IMessage // TypeDefIndex: 8261
{

	// Fields
	[ProtoMember(1)]
	public bool owned_pass; // 0x10
	[ProtoMember(2)]
	public uint ep_event_id; // 0x14
	[ProtoMember(3)]
	public long start_time; // 0x18
	[ProtoMember(4)]
	public long end_time; // 0x20
	[ProtoMember(5)]
	public uint ep_badge; // 0x28
	[ProtoMember(6)]
	public uint gold_limit_improved; // 0x2C
	[ProtoMember(7)]
	public bool owned_fp_challenge; // 0x30
	[ProtoMember(8)]
	public uint badge_cnt; // 0x34
	[ProtoMember(9)]
	public TicketPriceDesc ep_price; // 0x38

	// Methods

	// RVA: 0x3BAF6E4 Offset: 0x3BAF6E4 VA: 0x3BAF6E4
	public void .ctor() { }

	// RVA: 0x3BAF6EC Offset: 0x3BAF6EC VA: 0x3BAF6EC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
