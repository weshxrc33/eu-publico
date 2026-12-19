// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetClanLuckyBagInfoRes // TypeDefIndex: 7988
{

	// Fields
	[ProtoMember(1)]
	public List<ClanLuckyBag> lucky_bags; // 0x10
	[ProtoMember(2)]
	public List<LuckyBagDraw> draws; // 0x18
	[ProtoMember(7)]
	public bool is_reach_max_draw_num; // 0x20
	[ProtoMember(8)]
	public uint batch_draw_lucky_bag_max_counts; // 0x24

	// Methods

	// RVA: 0x3BA2DB8 Offset: 0x3BA2DB8 VA: 0x3BA2DB8
	public void .ctor() { }
}
