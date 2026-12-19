// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LeaderboardProfile // TypeDefIndex: 7695
{

	// Fields
	[ProtoMember(1)]
	public bool has_data; // 0x10
	[ProtoMember(2)]
	public AccountLeaderboardProfile account_profile; // 0x18
	[ProtoMember(3)]
	public ClanLeaderboardProfile clan_profile; // 0x20
	[ProtoMember(4)]
	public TeamLeaderboardProfile team_profile; // 0x28

	// Methods

	// RVA: 0x3A99060 Offset: 0x3A99060 VA: 0x3A99060
	public void .ctor() { }
}
