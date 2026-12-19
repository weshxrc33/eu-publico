// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGachaInfoRes // TypeDefIndex: 8212
{

	// Fields
	[ProtoMember(1)]
	public List<GachaInfo> gacha_info_list; // 0x10
	[ProtoMember(3)]
	public ELottery.LuckySpinType lucky_spin_type; // 0x18
	[ProtoMember(4)]
	public uint lucky_spin_unique_id; // 0x1C
	[ProtoMember(5)]
	public uint lucky_spin_sub_id; // 0x20
	[ProtoMember(6)]
	public uint month_max_reward_count; // 0x24
	[ProtoMember(7)]
	public long month_max_reward_ts; // 0x28
	[ProtoMember(8)]
	public List<LuckySpinStatus> lucky_spin_statuses; // 0x30

	// Methods

	// RVA: 0x3BAB26C Offset: 0x3BAB26C VA: 0x3BAB26C
	public void .ctor() { }
}
