// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuildTitleLeaderboardInfo // TypeDefIndex: 1676
{

	// Fields
	[ProtoMember(1)]
	public ulong leaderboard_id; // 0x10
	[ProtoMember(2)]
	public uint pre_rank; // 0x18
	[ProtoMember(3)]
	public uint cur_rank; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string region; // 0x20

	// Methods

	// RVA: 0x2201870 Offset: 0x2201870 VA: 0x2201870
	public void .ctor() { }
}
