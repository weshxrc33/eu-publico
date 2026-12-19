// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelTeamReserve : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 27349
{

	// Fields
	public const int PropID_UpdateReserveStatus = 1;
	public const int PropID_UpdateReservationList = 2;
	public const int PropID_UpdateMixGroupInviteList = 4;
	public const int PropID_UpdateMixGroupJoinList = 8;
	public const int PropID_UpdateObserverGroupInvite = 16;
	public const int PropID_UpdateObserverGroupJoin = 32;
	private Dictionary<ulong, int> m_ReserveStatusDic; // 0x20
	private Dictionary<ulong, long> m_ReserveTimeDic; // 0x28
	private bool m_ReserveFlag; // 0x30
	private bool m_AutoReject; // 0x31
	private bool m_ReturnToLobbyFlag; // 0x32
	private List<FriendAccountInfo> m_ReserveReplyInfoList; // 0x38
	private Dictionary<ulong, ReserveReplyStatus> m_WaitingList; // 0x40
	private Dictionary<ulong, MixGroupInviteStatus> m_MixGroupInviteList; // 0x48
	private Dictionary<ulong, MixGroupJoinStatus> m_MixGroupJoinList; // 0x50
	private ulong m_PendingMixGroupInviteId; // 0x58
	private ulong m_PendingMixGroupJoinId; // 0x60
	private List<ulong> m_ObserverReserveIdList; // 0x68
	private Dictionary<ulong, UIModelTeamReserve.ObserverGroupInviteRequest> m_ObserverGroupInviteRequests; // 0x70
	private Dictionary<ulong, UIModelTeamReserve.ObserverGroupJoinRequest> m_ObserverGroupJoinRequests; // 0x78
	private Dictionary<ulong, UIModelTeamReserve.ObserverGroupRequestResult> m_ObserverGroupRequestResults; // 0x80
	private Dictionary<ulong, float> m_ObserverGroupClickTimes; // 0x88
	private UIModelTeamReserve.ObserverPresenceQuery m_ObserverPresenceQuery; // 0x90
	private const float OBSERVER_PRESENCE_TIMEOUT = 5;
	private Dictionary<ulong, uint> m_ReceiverIDToSourceDict; // 0x98
	private Dictionary<ulong, uint> m_SenderIDToSourceDict; // 0xA0
	private Dictionary<ulong, int> m_ReceiverStatusDict; // 0xA8
	private bool m_SettingSwitchOn; // 0xB0
	private bool m_IsReservationBlocked; // 0xB1
	public bool IsRoomReserveNeedRepop; // 0xB2
	public FriendAccountInfo m_RoomReservePopInfo; // 0xB8
	private UIPopupMessageBoxController m_QuitGroupHintMsgBox; // 0xC0
	private bool m_LeaveGroup; // 0xC8
	private ulong m_InviteAccountId; // 0xD0
	private string m_InviteRegion; // 0xD8
	private List<ulong> m_ReserveIdList; // 0xE0
	public bool Unread; // 0xE8
	private List<ReservationSenderInfo> m_NewReservationSenderInfos; // 0xF0
	private uint m_FriendListTimeoutDelayCallID; // 0xF8

	// Properties
	public bool IsReservationBlocked { get; set; }
	public Dictionary<ulong, int> ReserveStatusDic { get; set; }
	public Dictionary<ulong, ReserveReplyStatus> WaitingList { get; set; }
	public Dictionary<ulong, MixGroupInviteStatus> MixGroupInviteList { get; }
	public Dictionary<ulong, MixGroupJoinStatus> MixGroupJoinList { get; }
	public ulong PendingMixGroupInviteId { get; }
	public ulong PendingMixGroupJoinId { get; }

	// Methods

	// RVA: 0x4D797E0 Offset: 0x4D797E0 VA: 0x4D797E0
	public bool get_IsReservationBlocked() { }

	// RVA: 0x4D79840 Offset: 0x4D79840 VA: 0x4D79840
	public void set_IsReservationBlocked(bool value) { }

	// RVA: 0x4D798A8 Offset: 0x4D798A8 VA: 0x4D798A8
	public Dictionary<ulong, int> get_ReserveStatusDic() { }

	// RVA: 0x4D79908 Offset: 0x4D79908 VA: 0x4D79908
	public void set_ReserveStatusDic(Dictionary<ulong, int> value) { }

	// RVA: 0x4D79978 Offset: 0x4D79978 VA: 0x4D79978
	public Dictionary<ulong, ReserveReplyStatus> get_WaitingList() { }

	// RVA: 0x4D799D0 Offset: 0x4D799D0 VA: 0x4D799D0
	public void set_WaitingList(Dictionary<ulong, ReserveReplyStatus> value) { }

	// RVA: 0x4D79A40 Offset: 0x4D79A40 VA: 0x4D79A40
	public Dictionary<ulong, MixGroupInviteStatus> get_MixGroupInviteList() { }

	// RVA: 0x4D79A98 Offset: 0x4D79A98 VA: 0x4D79A98
	public Dictionary<ulong, MixGroupJoinStatus> get_MixGroupJoinList() { }

	// RVA: 0x4D79AF0 Offset: 0x4D79AF0 VA: 0x4D79AF0
	public ulong get_PendingMixGroupInviteId() { }

	// RVA: 0x4D79B48 Offset: 0x4D79B48 VA: 0x4D79B48
	public ulong get_PendingMixGroupJoinId() { }

	// RVA: 0x4D79BA0 Offset: 0x4D79BA0 VA: 0x4D79BA0 Slot: 4
	public override void Init() { }

	// RVA: 0x4D79C9C Offset: 0x4D79C9C VA: 0x4D79C9C Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4D7A460 Offset: 0x4D7A460 VA: 0x4D7A460
	private void CheckBlock() { }

	// RVA: 0x4D7A518 Offset: 0x4D7A518 VA: 0x4D7A518
	public void UpdateStatus(ulong id) { }

	// RVA: 0x4D7AAD4 Offset: 0x4D7AAD4 VA: 0x4D7AAD4
	public void CancelWaitingListDelayCall(ulong id) { }

	[IDTag(0)]
	// RVA: 0x4D7AC34 Offset: 0x4D7AC34 VA: 0x4D7AC34
	public void NotifyReservationSend(ReservationSenderInfo reservationSenderInfo, uint source) { }

	// RVA: 0x4D7ADE8 Offset: 0x4D7ADE8 VA: 0x4D7ADE8
	private uint GetReservationMessageSourceBySenderId(ulong id) { }

	// RVA: 0x4D7AEAC Offset: 0x4D7AEAC VA: 0x4D7AEAC
	private uint GetReservationMessageSourceByReceiverId(ulong id) { }

	// RVA: 0x4D7AF70 Offset: 0x4D7AF70 VA: 0x4D7AF70
	private int GetReservationGameTypeOfReceiver(ulong id) { }

	[IDTag(1)]
	// RVA: 0x4D7B034 Offset: 0x4D7B034 VA: 0x4D7B034
	public void NotifyReservationSend() { }

	// RVA: 0x4D7B758 Offset: 0x4D7B758 VA: 0x4D7B758
	public void RequestReservationReply(ulong id, UIModelTeamReserve.EReserveReplyStatus status, UIModelTeamReserve.ReserveRejectedReason reason = 0) { }

	// RVA: 0x4D7CB00 Offset: 0x4D7CB00 VA: 0x4D7CB00
	public void NotifyReservationReply(ulong id, bool isAccepted) { }

	// RVA: 0x4D7CC74 Offset: 0x4D7CC74 VA: 0x4D7CC74
	public bool IsObserverGroupRequestPending(ulong id) { }

	// RVA: 0x4D7CE1C Offset: 0x4D7CE1C VA: 0x4D7CE1C
	public UIModelTeamReserve.ReserveStatus GetObserverGroupRequestStatus(ulong id) { }

	// RVA: 0x4D7D290 Offset: 0x4D7D290 VA: 0x4D7D290
	private bool IsObserverGroupClickCoolingDown(ulong id) { }

	// RVA: 0x4D7D3A4 Offset: 0x4D7D3A4 VA: 0x4D7D3A4
	private bool IsObserverGroupRequestLocked(ulong id) { }

	// RVA: 0x4D7D4E0 Offset: 0x4D7D4E0 VA: 0x4D7D4E0
	private void MarkObserverGroupRequestSent(ulong id, ulong matchId, ulong groupId, UIModelTeamReserve.EObserverGroupRequestType type) { }

	// RVA: 0x4D7D7E8 Offset: 0x4D7D7E8 VA: 0x4D7D7E8
	private bool RejectObserverGroupRequest(ulong id, ulong groupId) { }

	// RVA: 0x4D7D9E8 Offset: 0x4D7D9E8 VA: 0x4D7D9E8
	public UIModelTeamReserve.EObserverGroupRequestType GetObserverGroupRequestType(ulong id) { }

	// RVA: 0x4D7DB4C Offset: 0x4D7DB4C VA: 0x4D7DB4C
	private UIModelTeamReserve.EObserverGroupRequestType GetObserverGroupInviteRequestType() { }

	// RVA: 0x4D7DC5C Offset: 0x4D7DC5C VA: 0x4D7DC5C
	private void SendObserverGroupJoin(ulong id, ulong groupId) { }

	// RVA: 0x4D7E308 Offset: 0x4D7E308 VA: 0x4D7E308
	private void FinishObserverGroupJoin(ulong id, string requestId) { }

	// RVA: 0x4D7E4F4 Offset: 0x4D7E4F4 VA: 0x4D7E4F4
	public void NotifyMixGroupJoinRefused(ulong refuserId, ulong groupId) { }

	// RVA: 0x4D7E5DC Offset: 0x4D7E5DC VA: 0x4D7E5DC
	public void OnObserverGroupCreateFailed() { }

	// RVA: 0x4D7A234 Offset: 0x4D7A234 VA: 0x4D7A234
	private void ClearObserverGroupJoins() { }

	// RVA: 0x4D7E678 Offset: 0x4D7E678 VA: 0x4D7E678
	private void ClearObserverGroupCoolDowns() { }

	// RVA: 0x4D7E90C Offset: 0x4D7E90C VA: 0x4D7E90C
	private void CompleteObserverGroupJoins() { }

	// RVA: 0x4D7EC3C Offset: 0x4D7EC3C VA: 0x4D7EC3C
	private void LockObserverGroupMembers() { }

	// RVA: 0x4D7CD7C Offset: 0x4D7CD7C VA: 0x4D7CD7C
	public bool IsObserverGroupInvitePending(ulong id) { }

	// RVA: 0x4D7D028 Offset: 0x4D7D028 VA: 0x4D7D028
	public bool IsObserverGroupMember(ulong id) { }

	// RVA: 0x4D7EEB0 Offset: 0x4D7EEB0 VA: 0x4D7EEB0
	private void FinishObserverGroupInvite(ulong id, string requestId) { }

	// RVA: 0x4D7A008 Offset: 0x4D7A008 VA: 0x4D7A008
	private void ClearObserverGroupInvites() { }

	// RVA: 0x4D7F140 Offset: 0x4D7F140 VA: 0x4D7F140
	private void CompleteObserverGroupInvites() { }

	// RVA: 0x4D7F554 Offset: 0x4D7F554 VA: 0x4D7F554
	private void SendObserverGroupInvite(ulong id) { }

	// RVA: 0x4D7F8F0 Offset: 0x4D7F8F0 VA: 0x4D7F8F0
	private void SetObserverGroupInviteTimeout(ulong id, UIModelTeamReserve.ObserverGroupInviteRequest request) { }

	// RVA: 0x4D7FFD8 Offset: 0x4D7FFD8 VA: 0x4D7FFD8
	private void SendObserverGroupInviteProtocol(ulong id, UIModelTeamReserve.ObserverGroupInviteRequest request) { }

	// RVA: 0x4D80374 Offset: 0x4D80374 VA: 0x4D80374
	public void NotifyObserverGroupInviteRefused(ulong id, bool isTimeout) { }

	// RVA: 0x4D80468 Offset: 0x4D80468 VA: 0x4D80468
	public void NotifyObserverGroupRequestBlocked(ulong id, ulong groupId) { }

	// RVA: 0x4D7A854 Offset: 0x4D7A854 VA: 0x4D7A854
	public void ClearReserveById(ulong id) { }

	// RVA: 0x4D7A6F4 Offset: 0x4D7A6F4 VA: 0x4D7A6F4
	public FriendAccountInfo GetFriendAccountInfoById(ulong id) { }

	// RVA: 0x4D80588 Offset: 0x4D80588 VA: 0x4D80588 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D80600 Offset: 0x4D80600 VA: 0x4D80600
	public void ClearData() { }

	// RVA: 0x4D80E20 Offset: 0x4D80E20 VA: 0x4D80E20
	public void ReturnToLobby(bool refreshFriendList = true) { }

	// RVA: 0x4D80FC0 Offset: 0x4D80FC0 VA: 0x4D80FC0
	public void ClearWaitingListData() { }

	// RVA: 0x4D81368 Offset: 0x4D81368 VA: 0x4D81368
	public void ClearReserveReplyInfoListData() { }

	// RVA: 0x4D81918 Offset: 0x4D81918 VA: 0x4D81918
	public void ClearReserve() { }

	// RVA: 0x4D81D58 Offset: 0x4D81D58 VA: 0x4D81D58
	public void SendMessage(ulong accountId, string content) { }

	// RVA: 0x4D81EF0 Offset: 0x4D81EF0 VA: 0x4D81EF0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D81F50 Offset: 0x4D81F50 VA: 0x4D81F50 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4D8320C Offset: 0x4D8320C VA: 0x4D8320C Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4D832C8 Offset: 0x4D832C8 VA: 0x4D832C8
	public void OnReserveBtnClick(ulong id) { }

	// RVA: 0x4D83628 Offset: 0x4D83628 VA: 0x4D83628
	public void SendReserveMessage(ulong id, bool isFrontEndGame = true) { }

	// RVA: 0x4D83744 Offset: 0x4D83744 VA: 0x4D83744
	private void RequestObserverGroupAction(ulong id) { }

	// RVA: 0x4D84514 Offset: 0x4D84514 VA: 0x4D84514
	public void OnObserverGroupTargetPresence(PresenceListRes res) { }

	// RVA: 0x4D84964 Offset: 0x4D84964 VA: 0x4D84964
	private bool FinishObserverPresenceQuery(UIModelTeamReserve.ObserverPresenceQuery query) { }

	// RVA: 0x4D79E4C Offset: 0x4D79E4C VA: 0x4D79E4C
	private void ClearObserverPresenceQuery() { }

	// RVA: 0x4D84B08 Offset: 0x4D84B08 VA: 0x4D84B08
	private void SendObserverGroupRequest(ulong id) { }

	// RVA: 0x4D83F48 Offset: 0x4D83F48 VA: 0x4D83F48
	private void SendReserveMessageInternal(ulong id, bool isFrontEndGame) { }

	// RVA: 0x4D7FB18 Offset: 0x4D7FB18 VA: 0x4D7FB18
	private void CreateObserverReservationGroup(ulong id) { }

	// RVA: 0x4D79EA8 Offset: 0x4D79EA8 VA: 0x4D79EA8
	private void ClearObserverReservationCreation(bool rejected) { }

	// RVA: 0x4D84DCC Offset: 0x4D84DCC VA: 0x4D84DCC
	public void AfterOnGroupCreate() { }

	// RVA: 0x4D82144 Offset: 0x4D82144 VA: 0x4D82144
	private void ProcessReserveContentForBeReserved() { }

	// RVA: 0x4D85628 Offset: 0x4D85628 VA: 0x4D85628
	public void ProcessReserveContentForReserve(GroupJoinRequestNtf joinData) { }

	// RVA: 0x4D859F4 Offset: 0x4D859F4 VA: 0x4D859F4
	public void AfterRequestLeaveGroup() { }

	// RVA: 0x4D85118 Offset: 0x4D85118 VA: 0x4D85118
	public void ShowQuitGroupHint(string hintContent, Action action, ulong accountId, string nickName, string title, bool isRoomConcerned = false) { }

	// RVA: 0x4D85BF8 Offset: 0x4D85BF8 VA: 0x4D85BF8
	public void RepopReserveForRoom() { }

	// RVA: 0x4D85F24 Offset: 0x4D85F24 VA: 0x4D85F24
	public UIModelTeamReserve.ReserveStatus GetReserveStatusByAccountId(ulong id) { }

	// RVA: 0x4D85FE8 Offset: 0x4D85FE8 VA: 0x4D85FE8
	public bool HasAcceptedReservation() { }

	// RVA: 0x4D7E20C Offset: 0x4D7E20C VA: 0x4D7E20C
	private bool IsMatchMaking() { }

	// RVA: 0x4D81518 Offset: 0x4D81518 VA: 0x4D81518
	private void RefuseReserve(ulong accountId, UIModelTeamReserve.ReserveRejectedReason reason = 0) { }

	// RVA: 0x4D7C890 Offset: 0x4D7C890 VA: 0x4D7C890
	private void AcceptReserve(ReservationSenderInfo reservationSenderInfo, ulong gameStartTime, uint gameMode, uint mapId, uint matchId) { }

	// RVA: 0x4D86190 Offset: 0x4D86190 VA: 0x4D86190
	private void LogReservationConfirm(ulong receivedAccountId, bool confirm) { }

	// RVA: 0x4D816C4 Offset: 0x4D816C4 VA: 0x4D816C4
	public void LogReservationResult(ulong sendAccountId, ulong receivedAccountId, bool result) { }

	// RVA: 0x4D862F4 Offset: 0x4D862F4 VA: 0x4D862F4
	public void OnJoinRequestNtfAndInviteNtfInGame(ulong id) { }

	// RVA: 0x4D863C8 Offset: 0x4D863C8 VA: 0x4D863C8
	public void OnMixGroupInviteNtfInGame(GroupInviteNtf data) { }

	// RVA: 0x4D86B24 Offset: 0x4D86B24 VA: 0x4D86B24
	private void OnMixGroupInviteExpired(ulong inviterId) { }

	// RVA: 0x4D86DF0 Offset: 0x4D86DF0 VA: 0x4D86DF0
	public void AcceptMixGroupInvite(ulong inviterId) { }

	// RVA: 0x4D87174 Offset: 0x4D87174 VA: 0x4D87174
	private void AutoRejectOtherMixGroupInvites(ulong acceptedInviterId) { }

	// RVA: 0x4D87588 Offset: 0x4D87588 VA: 0x4D87588
	public void RejectMixGroupInvite(ulong inviterId, uint rejectReasonIndex = 0) { }

	// RVA: 0x4D80978 Offset: 0x4D80978 VA: 0x4D80978
	public void ClearAllMixGroupInvites() { }

	// RVA: 0x4D87A18 Offset: 0x4D87A18 VA: 0x4D87A18
	public void OnMixGroupInviteAcceptSuccess() { }

	// RVA: 0x4D87CA8 Offset: 0x4D87CA8 VA: 0x4D87CA8
	public void OnMixGroupInviteAcceptFailed() { }

	// RVA: 0x4D87F2C Offset: 0x4D87F2C VA: 0x4D87F2C
	public void OnMixGroupJoinNtfInGame(GroupJoinRequestNtf data) { }

	// RVA: 0x4D88454 Offset: 0x4D88454 VA: 0x4D88454
	private void OnMixGroupJoinExpired(ulong requesterId) { }

	// RVA: 0x4D886E8 Offset: 0x4D886E8 VA: 0x4D886E8
	public void AcceptMixGroupJoin(ulong requesterId) { }

	// RVA: 0x4D88BC0 Offset: 0x4D88BC0 VA: 0x4D88BC0
	public void RejectMixGroupJoin(ulong requesterId) { }

	// RVA: 0x4D868E4 Offset: 0x4D868E4 VA: 0x4D868E4
	private void SendMixGroupReceipt(ulong targetId, ulong groupId, UIModelTeamReserve.ReserveRejectedReason reason) { }

	// RVA: 0x4D80BCC Offset: 0x4D80BCC VA: 0x4D80BCC
	public void ClearAllMixGroupJoins() { }

	// RVA: 0x4D88FF4 Offset: 0x4D88FF4 VA: 0x4D88FF4
	public void OnMixGroupJoinAcceptSuccess(GroupMemberInfo newMemberInfo, GroupInfo groupInfo) { }

	// RVA: 0x4D89490 Offset: 0x4D89490 VA: 0x4D89490
	public void OnMixGroupJoinAcceptFailed() { }

	// RVA: 0x4D89778 Offset: 0x4D89778 VA: 0x4D89778
	public void PopPendingMixGroupMessagesForMatchEnd(List<GroupInviteNtf> outInviteList, List<GroupJoinRequestNtf> outJoinList) { }

	// RVA: 0x4D89D70 Offset: 0x4D89D70 VA: 0x4D89D70
	public void .ctor() { }

	// RVA: 0x4D8A234 Offset: 0x4D8A234 VA: 0x4D8A234
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4D8A23C Offset: 0x4D8A23C VA: 0x4D8A23C
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4D8A244 Offset: 0x4D8A244 VA: 0x4D8A244
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReserveStatus // TypeDefIndex: 27324
{

	// Fields
	public int value__; // 0x0
	public const UIModelTeamReserve.ReserveStatus None = 0;
	public const UIModelTeamReserve.ReserveStatus Reserved = 1;
	public const UIModelTeamReserve.ReserveStatus Reserving = 2;
	public const UIModelTeamReserve.ReserveStatus ReserveRejected = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EReserveReplyStatus // TypeDefIndex: 27325
{

	// Fields
	public int value__; // 0x0
	public const UIModelTeamReserve.EReserveReplyStatus None = 0;
	public const UIModelTeamReserve.EReserveReplyStatus Accepted = 1;
	public const UIModelTeamReserve.EReserveReplyStatus Rejected = 2;
	public const UIModelTeamReserve.EReserveReplyStatus Expired = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReserveRejectedReason // TypeDefIndex: 27326
{

	// Fields
	public int value__; // 0x0
	public const UIModelTeamReserve.ReserveRejectedReason None = 0;
	public const UIModelTeamReserve.ReserveRejectedReason AcceptOther = 1;
	public const UIModelTeamReserve.ReserveRejectedReason MaxLimit = 2;
	public const UIModelTeamReserve.ReserveRejectedReason SettingBlock = 3;
	public const UIModelTeamReserve.ReserveRejectedReason TempBlock = 4;
	public const UIModelTeamReserve.ReserveRejectedReason Repeated = 5;
	public const UIModelTeamReserve.ReserveRejectedReason RejectAfterAll = 6;
	public const UIModelTeamReserve.ReserveRejectedReason NotInGame = 7;
	public const UIModelTeamReserve.ReserveRejectedReason InGame = 8;
	public const UIModelTeamReserve.ReserveRejectedReason Expired = 9;
	public const UIModelTeamReserve.ReserveRejectedReason GroupJoinRefused = 10;
	public const UIModelTeamReserve.ReserveRejectedReason ObserverSettingBlock = 11;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EObserverGroupRequestType // TypeDefIndex: 27327
{

	// Fields
	public int value__; // 0x0
	public const UIModelTeamReserve.EObserverGroupRequestType None = 0;
	public const UIModelTeamReserve.EObserverGroupRequestType Invite = 1;
	public const UIModelTeamReserve.EObserverGroupRequestType Join = 2;
	public const UIModelTeamReserve.EObserverGroupRequestType GroupFull = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ObserverGroupJoinRequest // TypeDefIndex: 27328
{

	// Fields
	public object sourceGame; // 0x10
	public ulong matchId; // 0x18
	public string requestId; // 0x20
	public ulong groupId; // 0x28
	public ulong sourceGroupId; // 0x30
	public Action cancelTimeout; // 0x38

	// Methods

	// RVA: 0x4D8A24C Offset: 0x4D8A24C VA: 0x4D8A24C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ObserverPresenceQuery // TypeDefIndex: 27329
{

	// Fields
	public ulong targetId; // 0x10
	public object sourceGame; // 0x18
	public Action cancelTimeout; // 0x20

	// Methods

	// RVA: 0x4D8A254 Offset: 0x4D8A254 VA: 0x4D8A254
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ObserverGroupRequestResult // TypeDefIndex: 27330
{

	// Fields
	public ulong matchId; // 0x10
	public UIModelTeamReserve.ReserveStatus status; // 0x18
	public float sentTime; // 0x1C
	public ulong groupId; // 0x20
	public UIModelTeamReserve.EObserverGroupRequestType type; // 0x28
	public bool coolDownEnded; // 0x2C

	// Methods

	// RVA: 0x4D8A25C Offset: 0x4D8A25C VA: 0x4D8A25C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ObserverGroupInviteRequest // TypeDefIndex: 27331
{

	// Fields
	public object sourceGame; // 0x10
	public ulong matchId; // 0x18
	public string requestId; // 0x20
	public ulong groupId; // 0x28
	public Action cancelTimeout; // 0x30

	// Methods

	// RVA: 0x4D8A264 Offset: 0x4D8A264 VA: 0x4D8A264
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27332
{

	// Fields
	public static readonly UIModelTeamReserve.<>c <>9; // 0x0
	public static Predicate<GroupMemberInfo> <>9__92_0; // 0x8

	// Methods

	// RVA: 0x4D8A26C Offset: 0x4D8A26C VA: 0x4D8A26C
	private static void .cctor() { }

	// RVA: 0x4D8A2D0 Offset: 0x4D8A2D0 VA: 0x4D8A2D0
	public void .ctor() { }

	// RVA: 0x4D8A2D8 Offset: 0x4D8A2D8 VA: 0x4D8A2D8
	internal bool <IsObserverGroupMember>b__92_0(GroupMemberInfo member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass101_0 // TypeDefIndex: 27333
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x4D8A34C Offset: 0x4D8A34C VA: 0x4D8A34C
	public void .ctor() { }

	// RVA: 0x4D8A354 Offset: 0x4D8A354 VA: 0x4D8A354
	internal bool <ClearReserveById>b__0(GroupReservationShowInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass102_0 // TypeDefIndex: 27334
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x4D8A378 Offset: 0x4D8A378 VA: 0x4D8A378
	public void .ctor() { }

	// RVA: 0x4D8A380 Offset: 0x4D8A380 VA: 0x4D8A380
	internal bool <GetFriendAccountInfoById>b__0(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 27335
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public ulong id; // 0x18
	public float clickTime; // 0x20
	public UIModelTeamReserve.ObserverPresenceQuery query; // 0x28
	public BaseGame game; // 0x30
	public uint delayCallId; // 0x38

	// Methods

	// RVA: 0x4D8A3A4 Offset: 0x4D8A3A4 VA: 0x4D8A3A4
	public void .ctor() { }

	// RVA: 0x4D8A3AC Offset: 0x4D8A3AC VA: 0x4D8A3AC
	internal void <RequestObserverGroupAction>b__0() { }

	// RVA: 0x4D8A528 Offset: 0x4D8A528 VA: 0x4D8A528
	internal void <RequestObserverGroupAction>b__1() { }

	// RVA: 0x4D8A5F8 Offset: 0x4D8A5F8 VA: 0x4D8A5F8
	internal void <RequestObserverGroupAction>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 27336
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public ulong id; // 0x18
	public UIModelMapOpeningInfo modelMap; // 0x20
	public MapModeData map; // 0x28
	public MHDHIJFMCHE groupMode; // 0x30
	public UIModelGroup modelGroup; // 0x38

	// Methods

	// RVA: 0x4D8A61C Offset: 0x4D8A61C VA: 0x4D8A61C
	public void .ctor() { }

	// RVA: 0x4D8A624 Offset: 0x4D8A624 VA: 0x4D8A624
	internal bool <CreateObserverReservationGroup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass125_0 // TypeDefIndex: 27337
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public UIModelCustomRoom modelRoom; // 0x18
	public UIModelGroup modelGroup; // 0x20

	// Methods

	// RVA: 0x4D8A8B8 Offset: 0x4D8A8B8 VA: 0x4D8A8B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass125_1 // TypeDefIndex: 27338
{

	// Fields
	public FriendAccountInfo tempInfo; // 0x10
	public UIModelTeamReserve.<>c__DisplayClass125_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x4D8A8C0 Offset: 0x4D8A8C0 VA: 0x4D8A8C0
	public void .ctor() { }

	// RVA: 0x4D8A8C8 Offset: 0x4D8A8C8 VA: 0x4D8A8C8
	internal void <ProcessReserveContentForBeReserved>b__0() { }

	// RVA: 0x4D8ABB8 Offset: 0x4D8ABB8 VA: 0x4D8ABB8
	internal void <ProcessReserveContentForBeReserved>b__1() { }

	// RVA: 0x4D8AEA8 Offset: 0x4D8AEA8 VA: 0x4D8AEA8
	internal void <ProcessReserveContentForBeReserved>b__2() { }

	// RVA: 0x4D8B194 Offset: 0x4D8B194 VA: 0x4D8B194
	internal void <ProcessReserveContentForBeReserved>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass128_0 // TypeDefIndex: 27339
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public Action action; // 0x18
	public bool isRoomConcerned; // 0x20
	public ulong accountId; // 0x28

	// Methods

	// RVA: 0x4D8B3F0 Offset: 0x4D8B3F0 VA: 0x4D8B3F0
	public void .ctor() { }

	// RVA: 0x4D8B3F8 Offset: 0x4D8B3F8 VA: 0x4D8B3F8
	internal void <ShowQuitGroupHint>b__0() { }

	// RVA: 0x4D8B44C Offset: 0x4D8B44C VA: 0x4D8B44C
	internal void <ShowQuitGroupHint>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 27340
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public UIModelCustomRoom modelRoom; // 0x18

	// Methods

	// RVA: 0x4D8B530 Offset: 0x4D8B530 VA: 0x4D8B530
	public void .ctor() { }

	// RVA: 0x4D8B538 Offset: 0x4D8B538 VA: 0x4D8B538
	internal void <RepopReserveForRoom>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 27341
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public ulong inviterId; // 0x18

	// Methods

	// RVA: 0x4D8B82C Offset: 0x4D8B82C VA: 0x4D8B82C
	public void .ctor() { }

	// RVA: 0x4D8B834 Offset: 0x4D8B834 VA: 0x4D8B834
	internal void <OnMixGroupInviteNtfInGame>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 27342
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public ulong requesterId; // 0x18

	// Methods

	// RVA: 0x4D8B858 Offset: 0x4D8B858 VA: 0x4D8B858
	public void .ctor() { }

	// RVA: 0x4D8B860 Offset: 0x4D8B860 VA: 0x4D8B860
	internal void <OnMixGroupJoinNtfInGame>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 27343
{

	// Fields
	public ulong id; // 0x10
	public UIModelTeamReserve <>4__this; // 0x18

	// Methods

	// RVA: 0x4D8B884 Offset: 0x4D8B884 VA: 0x4D8B884
	public void .ctor() { }

	// RVA: 0x4D8B88C Offset: 0x4D8B88C VA: 0x4D8B88C
	internal void <NotifyReservationSend>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 27344
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public ulong id; // 0x18
	public UIModelTeamReserve.ObserverGroupRequestResult result; // 0x20

	// Methods

	// RVA: 0x4D8B8B8 Offset: 0x4D8B8B8 VA: 0x4D8B8B8
	public void .ctor() { }

	// RVA: 0x4D8B8C0 Offset: 0x4D8B8C0 VA: 0x4D8B8C0
	internal void <MarkObserverGroupRequestSent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 27345
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public ulong id; // 0x18
	public UIModelTeamReserve.ObserverGroupJoinRequest request; // 0x20
	public BaseGame game; // 0x28
	public uint delayCallId; // 0x30
	public ulong groupId; // 0x38
	public UIModelGroup modelGroup; // 0x40

	// Methods

	// RVA: 0x4D8BA38 Offset: 0x4D8BA38 VA: 0x4D8BA38
	public void .ctor() { }

	// RVA: 0x4D8BA40 Offset: 0x4D8BA40 VA: 0x4D8BA40
	internal void <SendObserverGroupJoin>b__0() { }

	// RVA: 0x4D8BA74 Offset: 0x4D8BA74 VA: 0x4D8BA74
	internal void <SendObserverGroupJoin>b__1() { }

	// RVA: 0x4D8BA98 Offset: 0x4D8BA98 VA: 0x4D8BA98
	internal void <SendObserverGroupJoin>b__2() { }

	// RVA: 0x4D8BAFC Offset: 0x4D8BAFC VA: 0x4D8BAFC
	internal bool <SendObserverGroupJoin>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass92_0 // TypeDefIndex: 27346
{

	// Fields
	public ulong id; // 0x10

	// Methods

	// RVA: 0x4D8BD84 Offset: 0x4D8BD84 VA: 0x4D8BD84
	public void .ctor() { }

	// RVA: 0x4D8BD8C Offset: 0x4D8BD8C VA: 0x4D8BD8C
	internal bool <IsObserverGroupMember>b__1(GroupMemberInfo member) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 27347
{

	// Fields
	public UIModelTeamReserve <>4__this; // 0x10
	public ulong id; // 0x18
	public UIModelTeamReserve.ObserverGroupInviteRequest request; // 0x20
	public BaseGame game; // 0x28
	public uint delayCallId; // 0x30

	// Methods

	// RVA: 0x4D8BDB0 Offset: 0x4D8BDB0 VA: 0x4D8BDB0
	public void .ctor() { }

	// RVA: 0x4D8BDB8 Offset: 0x4D8BDB8 VA: 0x4D8BDB8
	internal void <SetObserverGroupInviteTimeout>b__0() { }

	// RVA: 0x4D8BDEC Offset: 0x4D8BDEC VA: 0x4D8BDEC
	internal void <SetObserverGroupInviteTimeout>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass98_0 // TypeDefIndex: 27348
{

	// Fields
	public bool sent; // 0x10
	public UIModelTeamReserve <>4__this; // 0x18
	public ulong id; // 0x20
	public UIModelTeamReserve.ObserverGroupInviteRequest request; // 0x28

	// Methods

	// RVA: 0x4D8BE10 Offset: 0x4D8BE10 VA: 0x4D8BE10
	public void .ctor() { }

	// RVA: 0x4D8BE18 Offset: 0x4D8BE18 VA: 0x4D8BE18
	internal void <SendObserverGroupInviteProtocol>b__0() { }
}
