// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConsumeNB2ReSysTokenRes // TypeDefIndex: 10129
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public bool is_success; // 0x14
	[ProtoMember(3)]
	public uint challenge_times; // 0x18
	[ProtoMember(4)]
	public uint next_success_probability; // 0x1C
	[ProtoMember(5)]
	public uint free_times; // 0x20
	[ProtoMember(6)]
	public ExchangeChangeData rewards; // 0x28
	[ProtoMember(7)]
	public uint win_player_percent; // 0x30
	[ProtoMember(8)]
	public CSGetNB2ReSysCombatResultRes.RatingType score_type; // 0x34

	// Methods

	// RVA: 0x3DBAE1C Offset: 0x3DBAE1C VA: 0x3DBAE1C
	public void .ctor() { }
}
