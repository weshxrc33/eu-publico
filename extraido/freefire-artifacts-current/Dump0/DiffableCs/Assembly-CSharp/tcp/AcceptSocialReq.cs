// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AcceptSocialReq // TypeDefIndex: 1999
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	public ulong match_id; // 0x18
	[ProtoMember(3)]
	public ulong shard_key; // 0x20
	[ProtoMember(4)]
	public EMatch.GameMode game_mode; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string ugc_social_url; // 0x30
	[ProtoMember(6)]
	public bool join_lonewolf; // 0x38

	// Methods

	// RVA: 0x220B158 Offset: 0x220B158 VA: 0x220B158
	public void .ctor() { }
}
