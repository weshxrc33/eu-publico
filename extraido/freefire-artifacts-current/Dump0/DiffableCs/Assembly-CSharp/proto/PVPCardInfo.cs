// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVPCardInfo // TypeDefIndex: 10469
{

	// Fields
	[ProtoMember(1)]
	public bool enable_flip; // 0x10
	[ProtoMember(2)]
	public bool win_award; // 0x11
	[ProtoMember(3)]
	public List<CardPrice> card_price; // 0x18
	[ProtoMember(4)]
	public List<AwardFromCard> awards; // 0x20
	[ProtoMember(5)]
	public uint flip_count_today; // 0x28
	[ProtoMember(6)]
	public uint flip_count_max; // 0x2C
	[DefaultValue("")]
	[ProtoMember(7)]
	public string back_image_url; // 0x30

	// Methods

	// RVA: 0x3EC6CB0 Offset: 0x3EC6CB0 VA: 0x3EC6CB0
	public void .ctor() { }
}
