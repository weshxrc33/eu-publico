// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PrimePointsChangeNtf // TypeDefIndex: 2063
{

	// Fields
	[ProtoMember(1)]
	public int prime_points; // 0x10
	[ProtoMember(2)]
	public int prime_points_delta; // 0x14
	[ProtoMember(3)]
	public uint curr_level; // 0x18
	[ProtoMember(4)]
	public long last_gain_time_stamp; // 0x20
	[ProtoMember(5)]
	public uint month_id; // 0x28
	[ProtoMember(6)]
	public bool upgrade; // 0x2C
	[ProtoMember(7)]
	public uint lv_before_last_change; // 0x30
	[ProtoMember(8)]
	public int prime_event_gems; // 0x34
	[ProtoMember(9)]
	public PrimePiggyBankUnlockInfo piggy_bank_unlock_info; // 0x38

	// Methods

	// RVA: 0x220BDAC Offset: 0x220BDAC VA: 0x220BDAC
	public void .ctor() { }
}
