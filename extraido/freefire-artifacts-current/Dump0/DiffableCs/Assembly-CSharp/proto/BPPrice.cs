// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BPPrice : IMessage // TypeDefIndex: 10395
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public uint cost_value; // 0x14
	[ProtoMember(3)]
	public uint discount_value; // 0x18
	[ProtoMember(4)]
	public uint bundle_value; // 0x1C
	[ProtoMember(5)]
	public uint bundle_discount_value; // 0x20
	[ProtoMember(6)]
	public uint bundle_exp; // 0x24
	[ProtoMember(7)]
	public uint exp_value; // 0x28
	[ProtoMember(8)]
	public uint exp_discount_value; // 0x2C
	[ProtoMember(10)]
	public AwardDesc bundle_award1; // 0x30
	[ProtoMember(11)]
	public long exp_discount_start_time; // 0x38
	[ProtoMember(12)]
	public long exp_discount_end_time; // 0x40
	[DefaultValue("")]
	[ProtoMember(13)]
	public string premium_show_award_levels; // 0x48
	[ProtoMember(15)]
	public uint extra_exp; // 0x50
	[ProtoMember(16)]
	public uint veteran_task_bonus; // 0x54
	[ProtoMember(19)]
	public uint exp_id; // 0x58
	[ProtoMember(22)]
	public uint discount_level; // 0x5C
	[ProtoMember(23)]
	public uint repurchase_value; // 0x60
	[ProtoMember(24)]
	public uint bundle_repurchase_value; // 0x64
	[ProtoMember(25)]
	public uint exp_bundle_level; // 0x68
	[ProtoMember(26)]
	public uint exp_bundle_value; // 0x6C
	[ProtoMember(27)]
	public uint exp_bundle_discount_value; // 0x70
	[ProtoMember(28)]
	public uint exp_bundle_limit; // 0x74

	// Methods

	// RVA: 0x3EC08E4 Offset: 0x3EC08E4 VA: 0x3EC08E4
	public void .ctor() { }

	// RVA: 0x3EC0948 Offset: 0x3EC0948 VA: 0x3EC0948 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
