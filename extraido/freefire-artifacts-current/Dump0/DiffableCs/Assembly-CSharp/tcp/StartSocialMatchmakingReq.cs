// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class StartSocialMatchmakingReq // TypeDefIndex: 1977
{

	// Fields
	[ProtoMember(1)]
	public EMatch.GameMode game_mode; // 0x10
	[ProtoMember(2)]
	public MatchmakingStartReq solo_matchmaking; // 0x18
	[ProtoMember(3)]
	public MatchmakingGroupStartReq group_matchmaking; // 0x20
	[ProtoMember(4)]
	public bool is_solo_matchmaking; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public ulong[] in_social_friends; // 0x30
	[ProtoMember(6)]
	public List<FriendIntimacy> friend_intimacys; // 0x38
	[ProtoMember(7, IsPacked = true)]
	public ulong[] recommend_social_players; // 0x40

	// Methods

	// RVA: 0x220A908 Offset: 0x220A908 VA: 0x220A908
	public void .ctor() { }
}
