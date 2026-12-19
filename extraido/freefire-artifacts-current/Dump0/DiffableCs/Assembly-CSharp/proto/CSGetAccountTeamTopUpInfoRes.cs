// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountTeamTopUpInfoRes // TypeDefIndex: 9732
{

	// Fields
	[ProtoMember(1)]
	public TopUpTeam team; // 0x10
	[ProtoMember(2)]
	public List<TopUpTeamInvitation> invitations; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] claimed_award_tier_ids; // 0x20
	[ProtoMember(4)]
	public uint top_up_amount; // 0x28
	[ProtoMember(5)]
	public bool has_created_team; // 0x2C
	[ProtoMember(6)]
	public uint created_team_count; // 0x30
	[ProtoMember(7)]
	public long last_create_team_timestamp; // 0x38

	// Methods

	// RVA: 0x3DB20B4 Offset: 0x3DB20B4 VA: 0x3DB20B4
	public void .ctor() { }
}
