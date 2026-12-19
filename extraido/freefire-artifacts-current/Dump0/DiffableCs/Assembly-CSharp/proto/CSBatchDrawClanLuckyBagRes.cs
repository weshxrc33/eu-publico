// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchDrawClanLuckyBagRes // TypeDefIndex: 7994
{

	// Fields
	[ProtoMember(1)]
	public List<DrawClanLuckyBagResultInfo> result_infos; // 0x10
	[ProtoMember(6)]
	public bool is_reach_max_draw_num; // 0x18
	[ProtoMember(7)]
	public uint batch_draw_lucky_bag_max_counts; // 0x1C
	[ProtoMember(8)]
	public bool is_reach_batch_draw_lucky_bag_max_counts; // 0x20
	[ProtoMember(9)]
	public List<DrawLuckBagResult> draw_result; // 0x28

	// Methods

	// RVA: 0x3BA2F44 Offset: 0x3BA2F44 VA: 0x3BA2F44
	public void .ctor() { }
}
