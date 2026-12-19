// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InviteFriendData // TypeDefIndex: 26081
{

	// Fields
	public ulong AccountID; // 0x10
	public string Region; // 0x18
	public EGroup.InviteeType InviteeType; // 0x20
	public bool isOffline; // 0x24
	public bool isCsBan; // 0x25
	public EInvitePushType PushType; // 0x28
	public string NickName; // 0x30

	// Methods

	// RVA: 0x48F33B4 Offset: 0x48F33B4 VA: 0x48F33B4
	public void .ctor(ulong account, string region, EGroup.InviteeType inviteeType, bool offline, EInvitePushType pushType, bool csBan, string nickName) { }
}
