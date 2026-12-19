// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNB2ReSysInfoRes // TypeDefIndex: 10126
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint cur_free_times; // 0x20
	[ProtoMember(4)]
	public uint next_success_probability; // 0x24
	[ProtoMember(5)]
	public uint cur_challenge_times; // 0x28
	[ProtoMember(6)]
	public bool has_grand_prize; // 0x2C
	[ProtoMember(7)]
	public uint choose_id; // 0x30
	[ProtoMember(8)]
	public bool is_buy_additional; // 0x34
	[ProtoMember(9)]
	public bool is_konan_challenge_completed; // 0x35
	[ProtoMember(10)]
	public long pre_grand_prize_claimed_date; // 0x38
	[ProtoMember(11)]
	public bool is_nb2_old_player; // 0x40

	// Methods

	// RVA: 0x3DBAE04 Offset: 0x3DBAE04 VA: 0x3DBAE04
	public void .ctor() { }
}
