// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RemoveLeaderboardTitleReq // TypeDefIndex: 6563
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	public uint leaderboard_title_type; // 0x20

	// Methods

	// RVA: 0x3985AE4 Offset: 0x3985AE4 VA: 0x3985AE4
	public void .ctor() { }
}
