// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAccountCupInfoRes // TypeDefIndex: 7710
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint cup_type; // 0x18
	[ProtoMember(3)]
	public uint cup_id; // 0x1C
	[ProtoMember(4)]
	public uint tier; // 0x20
	[ProtoMember(5)]
	public CupTeamInfo team_info; // 0x28
	[ProtoMember(6)]
	public ulong team_id; // 0x30
	[ProtoMember(7)]
	public bool award_claimed; // 0x38
	[ProtoMember(8)]
	public bool use_ticket; // 0x39
	[ProtoMember(9)]
	public uint member_type; // 0x3C
	[ProtoMember(10)]
	public ulong join_at; // 0x40

	// Methods

	// RVA: 0x3A9A260 Offset: 0x3A9A260 VA: 0x3A9A260
	public void .ctor() { }
}
