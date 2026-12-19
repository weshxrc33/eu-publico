// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountLeaderboardRes // TypeDefIndex: 7700
{

	// Fields
	[ProtoMember(1)]
	public List<AccountLeaderboardItem> items; // 0x10
	[ProtoMember(2)]
	public AccountLeaderboardItem self; // 0x18
	[ProtoMember(3)]
	public uint leaderboard_size; // 0x20

	// Methods

	// RVA: 0x3A99160 Offset: 0x3A99160 VA: 0x3A99160
	public void .ctor() { }
}
