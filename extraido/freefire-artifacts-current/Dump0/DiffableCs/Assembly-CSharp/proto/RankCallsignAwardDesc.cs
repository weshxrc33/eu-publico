// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankCallsignAwardDesc : IMessage // TypeDefIndex: 11137
{

	// Fields
	[ProtoMember(1)]
	public uint group_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public uint head_pic_item_id; // 0x18
	[ProtoMember(4)]
	public uint banner_item_id; // 0x1C
	[ProtoMember(5)]
	public uint next_sort_id; // 0x20
	[ProtoMember(6)]
	public uint unlock_need_rank_num; // 0x24
	[ProtoMember(7)]
	public uint rank_id; // 0x28
	[ProtoMember(8)]
	public ERanking.RankingType rank_mode; // 0x2C

	// Methods

	// RVA: 0x41B2D00 Offset: 0x41B2D00 VA: 0x41B2D00
	public void .ctor() { }

	// RVA: 0x41B2D08 Offset: 0x41B2D08 VA: 0x41B2D08 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
