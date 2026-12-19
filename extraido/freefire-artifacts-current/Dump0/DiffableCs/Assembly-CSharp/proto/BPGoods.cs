// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BPGoods : IMessage // TypeDefIndex: 10393
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3)]
	public AwardDesc fp_award; // 0x18
	[ProtoMember(4)]
	public uint show_fp_award; // 0x20
	[ProtoMember(5)]
	public AwardDesc bp_award1; // 0x28
	[ProtoMember(6)]
	public uint show_bp_award1; // 0x30
	[ProtoMember(7)]
	public AwardDesc bp_award2; // 0x38
	[ProtoMember(8)]
	public uint show_bp_award2; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string show_cdn; // 0x48

	// Methods

	// RVA: 0x3EC02EC Offset: 0x3EC02EC VA: 0x3EC02EC
	public void .ctor() { }

	// RVA: 0x3EC0350 Offset: 0x3EC0350 VA: 0x3EC0350 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
