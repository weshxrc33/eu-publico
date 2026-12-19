// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaAccountInfo // TypeDefIndex: 10051
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public ulong shared_gacha_id; // 0x18
	[ProtoMember(4)]
	public uint rare_lucky_points; // 0x20
	[ProtoMember(5)]
	public uint total_draw_count; // 0x24
	[ProtoMember(6)]
	public uint switch_total; // 0x28
	[ProtoMember(7)]
	public long switch_last_time; // 0x30
	[ProtoMember(8)]
	public long free_draw_last_time; // 0x38
	[ProtoMember(9)]
	public uint discount_count_single; // 0x40
	[ProtoMember(10)]
	public long last_update_time; // 0x48
	[ProtoMember(11)]
	public uint discount_count_batch1; // 0x50
	[ProtoMember(12)]
	public uint discount_count_batch2; // 0x54
	[ProtoMember(13)]
	public uint discount_count_batch3; // 0x58
	[ProtoMember(14)]
	public List<SharedGachaAccountRewardInfo> reward_list; // 0x60
	[ProtoMember(15)]
	public uint active_switch_type; // 0x68

	// Methods

	// RVA: 0x3DB9C3C Offset: 0x3DB9C3C VA: 0x3DB9C3C
	public void .ctor() { }
}
