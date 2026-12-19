// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SocialPlayerReachMaxCntNtf // TypeDefIndex: 2001
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	public ulong invitee_id; // 0x18
	[ProtoMember(3)]
	public EMatch.GameMode game_mode; // 0x20

	// Methods

	// RVA: 0x220B220 Offset: 0x220B220 VA: 0x220B220
	public void .ctor() { }
}
