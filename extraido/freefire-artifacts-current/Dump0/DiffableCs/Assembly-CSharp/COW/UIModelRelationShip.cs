// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRelationShip : UIBaseModel // TypeDefIndex: 26919
{

	// Fields
	public const uint PropID_RelationshipInfoReady = 1;
	public const uint PropID_UpdateRelationshipInviteState = 2;
	public const uint PropID_UpdateRelationshipApplications = 4;
	public const uint PropID_UpdateApplicationMsgInfoState = 8;
	public const uint PropID_ClaimRelationshipRewards = 16;
	public const uint PropID_UpdateIntimacyChange = 32;
	public const uint PropID_UpdateRelationshipVisible = 64;
	public const uint PropID_RelationshipIntimacyInfoReady = 128;
	private const string SHOW_CELEBERATE_CONNECT_WITH_FRIEND = "Congratulation_{0}";
	private bool m_RelationshipDicReady; // 0x1C
	private Dictionary<uint, List<RelationshipInfo>> m_RelationshipDic; // 0x20
	private bool m_IntimacyAwardInfoDicReady; // 0x28
	private Dictionary<ulong, SpecificIntimacyRankAwardInfo> m_IntimacyAwardInfoDic; // 0x30
	private Dictionary<uint, Dictionary<uint, IntimacyAwardDesc>> m_IntimacyAwardDescDic; // 0x38
	private bool m_ApplicationsListReady; // 0x40
	private List<RelationshipMessageInfo> m_ApplicationsList; // 0x48
	private uint m_AwardSkillShareNeedLv; // 0x50
	private uint m_IntimacyRankMax; // 0x54
	private const string BR_FRIEND_SPECIAL_FRIEND_MAX_COUNT_OTHERS = "BR_FRIEND_SPECIAL_FRIEND_MAX_COUNT_OTHERS";
	private List<ulong> m_RecommendSpecialFriendList; // 0x58
	private ulong LastRequestRecommendSpecialFriendListTs; // 0x60
	private Dictionary<uint, List<FriendAccountInfo>> m_FriendRelationFilterDic; // 0x68
	private bool m_HasRequestRecommendSpecialFriendList; // 0x70
	private Dictionary<uint, bool> m_ClaimIntimacyAwardIsSendingDic; // 0x78
	private Queue<BarrageData> m_LobbyBarrageListCloseFriendOnLine; // 0x80
	private Queue<BarrageData> m_LobbyBarrageListCloseFriendChat; // 0x88
	private const string RecordLastPlayGameFriendString = "LastPlayGameFriend";
	private const int RecordLastPlayGameFriendCount = 3;
	private List<ulong> m_LastPlayGameFriends; // 0x90

	// Properties
	public bool RelationshipDicReady { get; }
	public bool AwardSkillShareCanReceive { get; }
	public List<ulong> LastPlayGameFriends { get; }

	// Methods

	// RVA: 0x4C3A704 Offset: 0x4C3A704 VA: 0x4C3A704
	public bool get_RelationshipDicReady() { }

	// RVA: 0x4C3A764 Offset: 0x4C3A764 VA: 0x4C3A764
	public bool get_AwardSkillShareCanReceive() { }

	// RVA: 0x4C3AF9C Offset: 0x4C3AF9C VA: 0x4C3AF9C
	public RelationshipInfo GetRelationshipInfoAlreadyBe(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3B2AC Offset: 0x4C3B2AC VA: 0x4C3B2AC
	public RelationshipInfo GetRelationshipInfo(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3B4C0 Offset: 0x4C3B4C0 VA: 0x4C3B4C0
	public RelationshipInfo GetCloseFriendRelation() { }

	// RVA: 0x4C3B8C0 Offset: 0x4C3B8C0 VA: 0x4C3B8C0
	public void SetCurrentAllNotifyMsgRead() { }

	// RVA: 0x4C3BC64 Offset: 0x4C3BC64 VA: 0x4C3BC64
	public void DeclineAndReadCurrentAllMsg() { }

	// RVA: 0x4C3BAAC Offset: 0x4C3BAAC VA: 0x4C3BAAC
	public void CheckNewRelationshipMsg() { }

	// RVA: 0x4C3BE08 Offset: 0x4C3BE08 VA: 0x4C3BE08
	private void UpdateLobbyBtnFriendHintTipNum() { }

	// RVA: 0x4C3BEF4 Offset: 0x4C3BEF4 VA: 0x4C3BEF4
	public bool RelationshipInfoVisible(EFriend.RelationType relationType) { }

	// RVA: 0x4C3C104 Offset: 0x4C3C104 VA: 0x4C3C104
	public List<RelationshipMessageInfo> GetRelationshipApplications() { }

	// RVA: 0x4C3C3D8 Offset: 0x4C3C3D8 VA: 0x4C3C3D8
	public bool HasRelationshipDismissApplication(EFriend.RelationType relationType) { }

	// RVA: 0x4C3C57C Offset: 0x4C3C57C VA: 0x4C3C57C
	public ulong GetRelationshipDismissApplicationReqTime(EFriend.RelationType relationType) { }

	// RVA: 0x4C3C728 Offset: 0x4C3C728 VA: 0x4C3C728
	public SpecificIntimacyRankAwardInfo GetIntimacyRewardInfo(ulong relationshipID) { }

	// RVA: 0x4C3B578 Offset: 0x4C3B578 VA: 0x4C3B578
	public List<RelationshipInfo> GetCurrentRelationInfoAlreadyBe(EFriend.RelationType relationType) { }

	// RVA: 0x4C3C048 Offset: 0x4C3C048 VA: 0x4C3C048
	public List<RelationshipInfo> GetCurrentRelationInfo(EFriend.RelationType relationType) { }

	// RVA: 0x4C3C7EC Offset: 0x4C3C7EC VA: 0x4C3C7EC
	public List<FriendAccountInfo> GetRelationshipCandidateList(EFriend.RelationType relationType) { }

	// RVA: 0x4C3CFC8 Offset: 0x4C3CFC8 VA: 0x4C3CFC8
	public Dictionary<uint, IntimacyAwardDesc> GetIntimacyAwardsDesc(EFriend.RelationType relationType) { }

	// RVA: 0x4C3AD94 Offset: 0x4C3AD94 VA: 0x4C3AD94
	public IntimacyRankAwardInfo GetIntimacyAwardsInfo(ulong friendID, uint rank) { }

	// RVA: 0x4C3D0D4 Offset: 0x4C3D0D4 VA: 0x4C3D0D4
	public int GetNewIntimacyMax(EFriend.RelationType relationType) { }

	// RVA: 0x4C3A990 Offset: 0x4C3A990 VA: 0x4C3A990
	public IntimacyRankInfoData GetIntimacyRankInfoByIntimacy(EFriend.RelationType relationType, uint intimacy) { }

	// RVA: 0x4C3D340 Offset: 0x4C3D340 VA: 0x4C3D340
	public EFriend.RelationType GetRelationship(ulong FriendID) { }

	// RVA: 0x4C3D890 Offset: 0x4C3D890 VA: 0x4C3D890
	public List<ulong> GetRelationshipFriendIDsInLocationData(EFriend.RelationType relationType) { }

	// RVA: 0x4C3DB2C Offset: 0x4C3DB2C VA: 0x4C3DB2C
	public void SetRelationshipFriendIDsInLocationData(EFriend.RelationType relationType) { }

	// RVA: 0x4C3DE28 Offset: 0x4C3DE28 VA: 0x4C3DE28
	public uint GetRelationshipRank(ulong FriendID, EFriend.RelationType relationType) { }

	// RVA: 0x4C3DF48 Offset: 0x4C3DF48 VA: 0x4C3DF48
	public bool CheckIsHadRelation(RelationshipInfo relationshipInfo) { }

	// RVA: 0x4C3DFDC Offset: 0x4C3DFDC VA: 0x4C3DFDC
	public uint GetIntimacyLevelMax(EFriend.RelationType relationType) { }

	// RVA: 0x4C3CC24 Offset: 0x4C3CC24 VA: 0x4C3CC24
	private bool CheckRelationshipStateIsConnect(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3E268 Offset: 0x4C3E268 VA: 0x4C3E268
	private RelationshipMessageInfo GetSepcialFriendApplication(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3E468 Offset: 0x4C3E468 VA: 0x4C3E468
	public void ProcessServerData(CSGetAllFriendDescRes desc) { }

	// RVA: 0x4C3E5DC Offset: 0x4C3E5DC VA: 0x4C3E5DC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C3E63C Offset: 0x4C3E63C VA: 0x4C3E63C Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4C3E8B8 Offset: 0x4C3E8B8 VA: 0x4C3E8B8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C3EAC0 Offset: 0x4C3EAC0 VA: 0x4C3EAC0
	public void RequestAuthInspect(bool visible) { }

	// RVA: 0x4C3ED18 Offset: 0x4C3ED18 VA: 0x4C3ED18
	public void RequestClaimIntimacyAward(ulong friendID, uint rankLevel, EFriend.RelationType relationType) { }

	// RVA: 0x4C39874 Offset: 0x4C39874 VA: 0x4C39874
	public void RequestIntimacyRankAwardsInfo(bool force = false) { }

	// RVA: 0x4C3F010 Offset: 0x4C3F010 VA: 0x4C3F010
	public void RequestCreateSpecialRelation(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3F318 Offset: 0x4C3F318 VA: 0x4C3F318
	public void RequestDismissSpecialRelation(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3F67C Offset: 0x4C3F67C VA: 0x4C3F67C
	public void RequestRelationShipInvitationInfos(bool force = false) { }

	// RVA: 0x4C39C18 Offset: 0x4C39C18 VA: 0x4C39C18
	public void RequestAllRelationshipStateInfo(bool isFirstLogin, bool force = false, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x4C3F8A8 Offset: 0x4C3F8A8 VA: 0x4C3F8A8
	public void RequestConfirmCreateSpecialRelation(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3FB04 Offset: 0x4C3FB04 VA: 0x4C3FB04
	public void RequestConfirmDismissSpecialRelation(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C3FD5C Offset: 0x4C3FD5C VA: 0x4C3FD5C
	public void DeleteMessageInfo(RelationshipMessageInfo msg) { }

	// RVA: 0x4C3FEF8 Offset: 0x4C3FEF8 VA: 0x4C3FEF8
	public bool GetBarrageIsOpen() { }

	// RVA: 0x4C402B4 Offset: 0x4C402B4 VA: 0x4C402B4
	public bool TryGetBarrageDataCloseFriendOnLine(out BarrageData lobbyBarrageData) { }

	// RVA: 0x4C403B4 Offset: 0x4C403B4 VA: 0x4C403B4
	public bool IsHasBarrageData() { }

	// RVA: 0x4C40468 Offset: 0x4C40468 VA: 0x4C40468
	public bool TryGetBarrageDataCloseFriendChat(out BarrageData lobbyBarrageData) { }

	// RVA: 0x4C4055C Offset: 0x4C4055C VA: 0x4C4055C
	public void RequestDeclineCreateSpecialFriend(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C407B8 Offset: 0x4C407B8 VA: 0x4C407B8
	public void RequestDeclineDissmissSpecialFriend(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C40A10 Offset: 0x4C40A10 VA: 0x4C40A10
	public void RequestCallbackDismissSpecialFriend(EFriend.RelationType relationType, ulong accountID) { }

	// RVA: 0x4C40C64 Offset: 0x4C40C64 VA: 0x4C40C64
	public void RequestRecommendSpecialFriendList() { }

	// RVA: 0x4C40EE0 Offset: 0x4C40EE0 VA: 0x4C40EE0
	public void OnProcessMessage(MessageInfo info) { }

	// RVA: 0x4C41138 Offset: 0x4C41138 VA: 0x4C41138
	public void OnReceiveRelationshipMsgInfo(RelatedFriendRequestNtf receiveMsg, UIRelationshipMsgType msgType) { }

	// RVA: 0x4C4185C Offset: 0x4C4185C VA: 0x4C4185C
	public void OnReceiveIntimacyChange(ulong friendID, EFriend.RelationType relationType, uint changeValue) { }

	// RVA: 0x4C41C00 Offset: 0x4C41C00 VA: 0x4C41C00
	public List<ulong> get_LastPlayGameFriends() { }

	// RVA: 0x4C41CCC Offset: 0x4C41CCC VA: 0x4C41CCC
	public void AddLastPlayGameFriend(MatchStats stats) { }

	// RVA: 0x4C3E6A4 Offset: 0x4C3E6A4 VA: 0x4C3E6A4
	public void InitLastPlayGameFriend() { }

	// RVA: 0x4C422A4 Offset: 0x4C422A4 VA: 0x4C422A4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4C42580 Offset: 0x4C42580 VA: 0x4C42580
	private void <RequestIntimacyRankAwardsInfo>b__61_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4C42A40 Offset: 0x4C42A40 VA: 0x4C42A40
	private void <RequestDismissSpecialRelation>b__63_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4C42A80 Offset: 0x4C42A80 VA: 0x4C42A80
	private void <RequestRelationShipInvitationInfos>b__64_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4C42D54 Offset: 0x4C42D54 VA: 0x4C42D54
	private void <RequestAllRelationshipStateInfo>b__65_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4C431A0 Offset: 0x4C431A0 VA: 0x4C431A0
	private void <RequestRecommendSpecialFriendList>b__78_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4C43274 Offset: 0x4C43274 VA: 0x4C43274
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4C4327C Offset: 0x4C4327C VA: 0x4C4327C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 26911
{

	// Fields
	public UIModelRelationShip <>4__this; // 0x10
	public bool visible; // 0x18

	// Methods

	// RVA: 0x4C3ED10 Offset: 0x4C3ED10 VA: 0x4C3ED10
	public void .ctor() { }

	// RVA: 0x4C43284 Offset: 0x4C43284 VA: 0x4C43284
	internal void <RequestAuthInspect>b__0(HttpErrorCode errorCode, object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 26912
{

	// Fields
	public UIModelRelationShip <>4__this; // 0x10
	public uint rankLevel; // 0x18
	public ulong friendID; // 0x20
	public CSClaimIntimacyAwardReq req; // 0x28
	public EFriend.RelationType relationType; // 0x30

	// Methods

	// RVA: 0x4C3F008 Offset: 0x4C3F008 VA: 0x4C3F008
	public void .ctor() { }

	// RVA: 0x4C43490 Offset: 0x4C43490 VA: 0x4C43490
	internal void <RequestClaimIntimacyAward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 26913
{

	// Fields
	public ulong accountID; // 0x10
	public EFriend.RelationType relationType; // 0x18
	public RelationshipInfo currentRelationshipInfo; // 0x20
	public List<RelationshipInfo> accountInfoList; // 0x28
	public UIModelRelationShip <>4__this; // 0x30
	public Predicate<FriendAccountInfo> <>9__1; // 0x38

	// Methods

	// RVA: 0x4C3F310 Offset: 0x4C3F310 VA: 0x4C3F310
	public void .ctor() { }

	// RVA: 0x4C438F4 Offset: 0x4C438F4 VA: 0x4C438F4
	internal void <RequestCreateSpecialRelation>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4C43EA4 Offset: 0x4C43EA4 VA: 0x4C43EA4
	internal bool <RequestCreateSpecialRelation>b__1(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 26914
{

	// Fields
	public EFriend.RelationType relationType; // 0x10
	public UIModelRelationShip <>4__this; // 0x18
	public ulong accountID; // 0x20

	// Methods

	// RVA: 0x4C3FAFC Offset: 0x4C3FAFC VA: 0x4C3FAFC
	public void .ctor() { }

	// RVA: 0x4C43EC8 Offset: 0x4C43EC8 VA: 0x4C43EC8
	internal void <RequestConfirmCreateSpecialRelation>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 26915
{

	// Fields
	public UIModelRelationShip <>4__this; // 0x10
	public EFriend.RelationType relationType; // 0x18
	public ulong accountID; // 0x20

	// Methods

	// RVA: 0x4C3FD54 Offset: 0x4C3FD54 VA: 0x4C3FD54
	public void .ctor() { }

	// RVA: 0x4C44410 Offset: 0x4C44410 VA: 0x4C44410
	internal void <RequestConfirmDismissSpecialRelation>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass75_0 // TypeDefIndex: 26916
{

	// Fields
	public UIModelRelationShip <>4__this; // 0x10
	public EFriend.RelationType relationType; // 0x18
	public ulong accountID; // 0x20

	// Methods

	// RVA: 0x4C407B0 Offset: 0x4C407B0 VA: 0x4C407B0
	public void .ctor() { }

	// RVA: 0x4C447D4 Offset: 0x4C447D4 VA: 0x4C447D4
	internal void <RequestDeclineCreateSpecialFriend>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass76_0 // TypeDefIndex: 26917
{

	// Fields
	public UIModelRelationShip <>4__this; // 0x10
	public EFriend.RelationType relationType; // 0x18
	public ulong accountID; // 0x20

	// Methods

	// RVA: 0x4C40A08 Offset: 0x4C40A08 VA: 0x4C40A08
	public void .ctor() { }

	// RVA: 0x4C448FC Offset: 0x4C448FC VA: 0x4C448FC
	internal void <RequestDeclineDissmissSpecialFriend>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 26918
{

	// Fields
	public UIModelRelationShip <>4__this; // 0x10
	public EFriend.RelationType relationType; // 0x18
	public ulong accountID; // 0x20

	// Methods

	// RVA: 0x4C40C5C Offset: 0x4C40C5C VA: 0x4C40C5C
	public void .ctor() { }

	// RVA: 0x4C44AC4 Offset: 0x4C44AC4 VA: 0x4C44AC4
	internal void <RequestCallbackDismissSpecialFriend>b__0(HttpErrorCode errorCode, object res) { }
}
