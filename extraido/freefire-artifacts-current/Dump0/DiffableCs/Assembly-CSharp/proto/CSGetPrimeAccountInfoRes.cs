// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPrimeAccountInfoRes // TypeDefIndex: 8991
{

	// Fields
	[ProtoMember(1)]
	public uint curr_level; // 0x10
	[ProtoMember(2)]
	public uint highest_level; // 0x14
	[ProtoMember(3)]
	public long last_gain_points_time; // 0x18
	[ProtoMember(4)]
	public uint month_id; // 0x20
	[ProtoMember(5)]
	public int prime_points; // 0x24
	[ProtoMember(6, IsPacked = true)]
	public uint[] privilege_hidden_list; // 0x28
	[ProtoMember(7)]
	public uint sharee_remain_times; // 0x30
	[ProtoMember(9)]
	public uint lv_before_last_change; // 0x34
	[ProtoMember(10)]
	public PrimeFestivalAward festival_award; // 0x38
	[ProtoMember(11)]
	public int prime_event_gems; // 0x40
	[ProtoMember(12)]
	public PrimePiggyBankInfo last_piggy_bank_info; // 0x48
	[ProtoMember(13)]
	public PrimePiggyBankInfo cur_piggy_bank_info; // 0x50

	// Methods

	// RVA: 0x3CA8F44 Offset: 0x3CA8F44 VA: 0x3CA8F44
	public void .ctor() { }
}
