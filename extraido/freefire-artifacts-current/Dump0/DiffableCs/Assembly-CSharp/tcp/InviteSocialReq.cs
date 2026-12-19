// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class InviteSocialReq // TypeDefIndex: 1997
{

	// Fields
	[ProtoMember(1)]
	public ulong invitee_id; // 0x10
	[ProtoMember(2)]
	public ulong match_id; // 0x18
	[ProtoMember(3)]
	public ulong shard_key; // 0x20
	[ProtoMember(4)]
	public EMatch.GameMode game_mode; // 0x28
	[ProtoMember(5)]
	public bool join_lonewolf; // 0x2C

	// Methods

	// RVA: 0x220B0EC Offset: 0x220B0EC VA: 0x220B0EC
	public void .ctor() { }
}
