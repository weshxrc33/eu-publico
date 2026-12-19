// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountChampionshipInfo // TypeDefIndex: 8466
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint championship_type; // 0x18
	[ProtoMember(3)]
	public uint championship_id; // 0x1C
	[ProtoMember(4)]
	public uint trial_valid_score; // 0x20
	[ProtoMember(5)]
	public uint trial_pos; // 0x24
	[ProtoMember(6)]
	public bool can_get_trial_reward; // 0x28
	[ProtoMember(7)]
	public uint final_valid_score; // 0x2C
	[ProtoMember(8)]
	public uint final_pos; // 0x30
	[ProtoMember(9)]
	public bool rewarded; // 0x34
	[ProtoMember(10)]
	public bool is_enter_final; // 0x35

	// Methods

	// RVA: 0x3C998B0 Offset: 0x3C998B0 VA: 0x3C998B0
	public void .ctor() { }
}
