// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientGiftRankDesc // TypeDefIndex: 8357
{

	// Fields
	[ProtoMember(1)]
	public uint rank_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string rank_name; // 0x18
	[ProtoMember(3)]
	public long open_time; // 0x20
	[ProtoMember(4)]
	public long close_time; // 0x28
	[ProtoMember(5)]
	public bool is_time_show; // 0x30
	[ProtoMember(6)]
	public uint giver_item_id; // 0x34
	[ProtoMember(7)]
	public uint receiver_item_id; // 0x38
	[ProtoMember(8)]
	public uint gift_ratio; // 0x3C

	// Methods

	// RVA: 0x3C95A24 Offset: 0x3C95A24 VA: 0x3C95A24
	public void .ctor() { }
}
