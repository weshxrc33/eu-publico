// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionBookItemDesc : IComparable // TypeDefIndex: 10792
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint book_id; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[ProtoMember(4)]
	public bool hidden_state; // 0x1C
	[ProtoMember(5)]
	public AwardDesc award; // 0x20
	[ProtoMember(6)]
	public uint token_id; // 0x28
	[ProtoMember(7)]
	public EInventory.AwardType token_type; // 0x2C
	[ProtoMember(8)]
	public uint token_num; // 0x30
	[ProtoMember(9)]
	public uint back_token_num; // 0x34
	[ProtoMember(10)]
	public uint unlock_hidden_probability; // 0x38
	[ProtoMember(11)]
	[DefaultValue("")]
	public string circle_size; // 0x40
	[ProtoMember(12)]
	[DefaultValue("")]
	public string circle_pos; // 0x48
	[ProtoMember(13)]
	public bool grand_prize; // 0x50
	[ProtoMember(14)]
	public uint token_id2; // 0x54
	[ProtoMember(15)]
	public EInventory.AwardType token_type2; // 0x58

	// Methods

	// RVA: 0x3FC2728 Offset: 0x3FC2728 VA: 0x3FC2728
	public void .ctor() { }

	// RVA: 0x3FC279C Offset: 0x3FC279C VA: 0x3FC279C Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x3FC2848 Offset: 0x3FC2848 VA: 0x3FC2848
	public CollectionBookItemDesc Clone() { }
}
