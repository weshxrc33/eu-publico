// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExtraRewardDesc : IMessage // TypeDefIndex: 10411
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string icon; // 0x18
	[ProtoMember(3)]
	public uint cdt_type; // 0x20
	[ProtoMember(4)]
	public uint cdt_value; // 0x24
	[ProtoMember(5)]
	public List<ExchangedAward> reward_list; // 0x28
	[ProtoMember(6)]
	public uint chest_sub_id; // 0x30
	[ProtoMember(8)]
	public uint token_id; // 0x34
	[ProtoMember(9)]
	public uint token_num; // 0x38
	[ProtoMember(11)]
	public uint rare_reward; // 0x3C
	[ProtoMember(12)]
	public bool is_show_box; // 0x40

	// Methods

	// RVA: 0x3EC2CB4 Offset: 0x3EC2CB4 VA: 0x3EC2CB4
	public void .ctor() { }

	// RVA: 0x3EC2D6C Offset: 0x3EC2D6C VA: 0x3EC2D6C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
