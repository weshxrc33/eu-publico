// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClanTrendMsgInfo // TypeDefIndex: 25620
{

	// Fields
	public ulong MsgID; // 0x10
	public EClan.ClanMsgType MsgType; // 0x18
	public ulong MsgTriggerID; // 0x20
	public ulong MsgContentsAccountId; // 0x28
	public uint MsgContentsReason; // 0x30
	public Dictionary<uint, ClanTrendMsgEmoteReplyInfo> MsgEmojiReplyInfoDict; // 0x38
	public long MsgCreatTime; // 0x40
	public bool PlayerHaveReact; // 0x48
	public bool ShowThisMsg; // 0x49

	// Methods

	// RVA: 0x474B700 Offset: 0x474B700 VA: 0x474B700
	public void .ctor(ClanMsgInfo data) { }

	// RVA: 0x474BC38 Offset: 0x474BC38 VA: 0x474BC38
	public void RefreshMemberInfo() { }

	// RVA: 0x474BD18 Offset: 0x474BD18 VA: 0x474BD18
	public void AddNewPlayerReply(uint emoji, ulong accountId) { }
}
