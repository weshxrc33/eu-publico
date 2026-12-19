// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelInGameChat : UIBaseModel // TypeDefIndex: 26220
{

	// Fields
	private const int MAXMESSAGECOUNT = 50;
	public const uint PropID_InGameChatReceiveNewMessage = 2;
	public const uint PropID_InGameChatRevived = 4;
	public const uint PropID_InGameTeamChatReceiveNewMessage = 8;
	public const uint PropID_InGameChatReceiveNewUGCMessage = 16;
	public const uint PropID_InGameChatSystemPinMessageChanged = 32;
	private List<ClientInGameChatMessage> m_ChatMessages; // 0x20
	private List<ClientInGameChatMessage> m_AllChatMessages; // 0x28
	private List<ClientInGameChatMessage> m_TeamChatMessages; // 0x30
	private List<ClientInGameChatMessage> m_UGCMessages; // 0x38
	private List<ClientInGameChatMessage> m_AllUGCMessages; // 0x40
	private readonly Queue<ClientInGameSystemPinMessage> m_SystemPinMessages; // 0x48
	private Dictionary<int, int> m_ChatType2UnreadCount; // 0x50

	// Methods

	// RVA: 0x495D8C4 Offset: 0x495D8C4 VA: 0x495D8C4 Slot: 6
	public override uint GetModelType() { }

	[IDTag(0)]
	// RVA: 0x495D924 Offset: 0x495D924 VA: 0x495D924
	public List<ClientInGameChatMessage> GetMessageList() { }

	// RVA: 0x495D984 Offset: 0x495D984 VA: 0x495D984
	public List<ClientInGameChatMessage> GetAllMessageList() { }

	// RVA: 0x495D9E4 Offset: 0x495D9E4 VA: 0x495D9E4
	public List<ClientInGameChatMessage> GetTeamChatMessageList() { }

	// RVA: 0x495DA44 Offset: 0x495DA44 VA: 0x495DA44
	public List<ClientInGameChatMessage> GetUGCMessageList() { }

	// RVA: 0x495DAA4 Offset: 0x495DAA4 VA: 0x495DAA4
	public ClientInGameChatMessage GetLatestUGCMessage() { }

	// RVA: 0x495DB5C Offset: 0x495DB5C VA: 0x495DB5C
	public ClientInGameSystemPinMessage PeekSystemPinMessage() { }

	// RVA: 0x495DC14 Offset: 0x495DC14 VA: 0x495DC14
	public void DismissSystemPinMessage(ClientInGameSystemPinMessage current) { }

	// RVA: 0x495DCDC Offset: 0x495DCDC VA: 0x495DCDC
	public void OnUGCSystemMessageReceived(List<FGKOEGNKFBE> parameters) { }

	// RVA: 0x495E3F8 Offset: 0x495E3F8 VA: 0x495E3F8
	public void ReturnToLobby() { }

	// RVA: 0x495E5CC Offset: 0x495E5CC VA: 0x495E5CC
	public void ClearTeamChatMessages() { }

	// RVA: 0x495E674 Offset: 0x495E674 VA: 0x495E674
	public void ClearUGCMessageList() { }

	// RVA: 0x495E7A0 Offset: 0x495E7A0 VA: 0x495E7A0
	public void OnRevived() { }

	// RVA: 0x495E1B8 Offset: 0x495E1B8 VA: 0x495E1B8
	public int GetMsgMaxCnt() { }

	// RVA: 0x495E8F0 Offset: 0x495E8F0 VA: 0x495E8F0
	private bool IsAntiAddictionCommunicationScopeActive(UIModelAntiAddiction antiAddictionModel) { }

	// RVA: 0x495E9A8 Offset: 0x495E9A8 VA: 0x495E9A8
	public bool HasRestrictedTeammate() { }

	// RVA: 0x495EDE0 Offset: 0x495EDE0 VA: 0x495EDE0
	public void OnMessageReveiced(List<ClientInGameChatMessage> messages) { }

	// RVA: 0x495EF3C Offset: 0x495EF3C VA: 0x495EF3C
	public void OnTeamChatMessageReceived(List<ClientInGameChatMessage> messages) { }

	// RVA: 0x495F470 Offset: 0x495F470 VA: 0x495F470
	public void OnUGCMessageReceived(List<ClientInGameChatMessage> messages) { }

	// RVA: 0x495E260 Offset: 0x495E260 VA: 0x495E260
	public int GetChatTypeUnreadCount(JKAFGAMPHLB chatType) { }

	// RVA: 0x495E344 Offset: 0x495E344 VA: 0x495E344
	public void SetChatTypeUnreadCount(JKAFGAMPHLB chatType, int count) { }

	[IDTag(1)]
	// RVA: 0x495FB50 Offset: 0x495FB50 VA: 0x495FB50
	public List<ClientInGameChatMessage> GetMessageList(JKAFGAMPHLB chatType) { }

	// RVA: 0x495FBD0 Offset: 0x495FBD0 VA: 0x495FBD0
	public void .ctor() { }
}
