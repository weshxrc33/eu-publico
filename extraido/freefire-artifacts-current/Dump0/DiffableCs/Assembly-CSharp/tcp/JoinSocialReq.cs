// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class JoinSocialReq // TypeDefIndex: 2000
{

	// Fields
	[ProtoMember(1)]
	public ulong social_player_id; // 0x10
	[ProtoMember(2)]
	public EMatch.GameMode game_mode; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string ugc_social_url; // 0x20
	[ProtoMember(4)]
	public EMatchmaking.JoinSocialReason join_reason; // 0x28

	// Methods

	// RVA: 0x220B1BC Offset: 0x220B1BC VA: 0x220B1BC
	public void .ctor() { }
}
