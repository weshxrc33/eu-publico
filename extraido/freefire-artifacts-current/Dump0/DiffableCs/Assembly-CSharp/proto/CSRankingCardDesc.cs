// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingCardDesc : IMessage // TypeDefIndex: 10433
{

	// Fields
	[ProtoMember(1)]
	public uint card_id; // 0x10
	[ProtoMember(2)]
	public bool is_no_deduct; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string use_desc; // 0x18
	[ProtoMember(4)]
	public uint lower_rank; // 0x20
	[ProtoMember(5)]
	public uint upper_rank; // 0x24
	[ProtoMember(6)]
	public uint card_type; // 0x28
	[ProtoMember(7)]
	public uint lower_rank_sort_id; // 0x2C
	[ProtoMember(8)]
	public uint upper_rank_sort_id; // 0x30
	[ProtoMember(9)]
	public int award_protect_point; // 0x34

	// Methods

	// RVA: 0x3EC4CEC Offset: 0x3EC4CEC VA: 0x3EC4CEC
	public void .ctor() { }

	// RVA: 0x3EC4D50 Offset: 0x3EC4D50 VA: 0x3EC4D50 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
