// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VipCardInfo // TypeDefIndex: 8978
{

	// Fields
	[ProtoMember(1)]
	public EVipCard.VipCardType card_type; // 0x10
	[ProtoMember(2)]
	public uint start_time; // 0x14
	[ProtoMember(3)]
	public uint end_time; // 0x18
	[ProtoMember(4)]
	public List<VipCardAwardStatus> award_infos; // 0x20
	[ProtoMember(5)]
	public uint last_period_start_time; // 0x28
	[ProtoMember(6)]
	public uint last_period_end_time; // 0x2C
	[ProtoMember(7)]
	public List<VipCardAwardStatus> last_period_award_infos; // 0x30

	// Methods

	// RVA: 0x3CA6B78 Offset: 0x3CA6B78 VA: 0x3CA6B78
	public void .ctor() { }
}
