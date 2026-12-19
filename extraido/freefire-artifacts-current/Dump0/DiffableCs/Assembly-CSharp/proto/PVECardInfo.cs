// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVECardInfo // TypeDefIndex: 10470
{

	// Fields
	[ProtoMember(1)]
	public bool enable_flip; // 0x10
	[ProtoMember(2)]
	public List<CardPrice> card_price; // 0x18
	[ProtoMember(3)]
	public List<AwardFromCard> awards; // 0x20
	[ProtoMember(4)]
	public uint flip_count_today; // 0x28
	[ProtoMember(5)]
	public uint flip_count_max; // 0x2C
	[ProtoMember(6)]
	public List<CardImageDesc> back_image; // 0x30
	[ProtoMember(7)]
	public uint match_rank; // 0x38

	// Methods

	// RVA: 0x3EC6DBC Offset: 0x3EC6DBC VA: 0x3EC6DBC
	public void .ctor() { }
}
