// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DeliverRebateCardInfo : IMessage // TypeDefIndex: 6631
{

	// Fields
	[ProtoMember(1)]
	public uint rebate_card_id; // 0x10
	[ProtoMember(2)]
	public uint deliver_time; // 0x14
	[ProtoMember(3)]
	public AwardData rewards; // 0x18

	// Methods

	// RVA: 0x398BCD8 Offset: 0x398BCD8 VA: 0x398BCD8
	public void .ctor() { }

	// RVA: 0x398BCE0 Offset: 0x398BCE0 VA: 0x398BCE0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
