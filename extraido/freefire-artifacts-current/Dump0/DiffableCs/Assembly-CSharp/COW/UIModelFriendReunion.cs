// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelFriendReunion : UIBaseModel // TypeDefIndex: 25896
{

	// Fields
	public const int PropID_FriendReunionReady = 1;
	public const int PropID_GetFriendReunionDesc = 2;
	public const int PropID_GetFriendReunionInfo = 4;
	public const int PropID_CallBackValidFriends = 8;
	public const int PropID_FriendReunionRedTipsUpdate = 16;
	public const int PropID_HideRemindTips = 32;
	public const int PropID_ClaimCallbackProgressAward = 64;
	public const int PropID_InviterSendFriendCallback = 128;
	public const int PropID_InviteeAcceptFriendCallbackInvite = 256;
	public const int PropID_OnCallbackPointUpdate = 512;
	public const int PropID_OnInviteeReceiveCallBackInvite = 1024;
	public const int PropID_OnInviteeFriendTaskInfoUpdate = 2048;
	public const int PropID_OnInviterAcceptFriendCallbackInviteUpdate = 4096;
	private const byte ALL_STEP_READY = 14;
	private byte m_ReadyFlag; // 0x1C
	private uint m_ReunionPlayerLevelLimit; // 0x20
	private CallbackOpenInfoDesc m_FriendReunionOpenInfo; // 0x28
	private List<CallbackTaskDesc> m_ListFriendReunionTaskDesc; // 0x30
	private PlayerCallbackInfo m_SelfInfo; // 0x38
	private List<ReturnerCallbackInfo> m_ListInvitedReturnerInfo; // 0x40
	private CallbackPointDesc m_CallbackPointDesc; // 0x48
	private CSGetPlayerCallbackInfoRes m_CallBackInfo; // 0x50
	private readonly Dictionary<uint, List<CallbackProcessDesc>> m_CallBackIDToProcessDescsDic; // 0x58
	private readonly Dictionary<uint, int> m_DicTaskIDToType; // 0x60
	private readonly List<FriendCallData> m_InviterRecallFriendDatas; // 0x68
	private readonly List<CallBackFriendData> m_InviterTeamFriendDatas; // 0x70
	private readonly List<FriendAccountInfo> m_CallBackValidFriendInfos; // 0x78
	private ulong m_AddFriendIDCache; // 0x80
	private long m_ReturnPlayerTimeSecs; // 0x88
	private bool m_FriendReunionInActivityOpen; // 0x90
	private bool m_IsFriendReunionActivityShow; // 0x91
	private bool m_IsCallBackValidFriendsReady; // 0x92
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x98
	private WaitingResponseHandlerWithRequest m_WaitingHandlerResponseWithRequest; // 0xA0
	public static string PROGRESS_KEY; // 0x0
	public static float ONLYONE_EASYLISTWIDTH; // 0x8
	public static float RECALL_EASYLISTWIDTH; // 0xC
	public static float TEAM_EASYLISTWIDTH; // 0x10
	public static float ITEM_WIDTH_OFFSET; // 0x14
	public static float QUICK_BTN_OFFSET; // 0x18
	public static float TEAM_SSCORE_OFFSET; // 0x1C
	public static float TEAM_SSCORE_OFFSET_BIGTYPE; // 0x20
	private List<float> m_ProgressBarVal; // 0xA8

	// Properties
	private byte ReadyFlag { get; set; }
	public uint CallBackID { get; }
	public bool IsCallBackOpen { get; }
	public bool IsFriendReunionExpire { get; }
	public bool IsFriendReunionOpen { get; }
	public bool IsPlayerCallBack { get; }
	public bool IsUserLevelMatchReunionPlayerLevelLimit { get; }
	public uint ReunionPlayerLevelLimit { get; }
	public bool FriendReunionInActivityOpen { get; set; }
	public long FriendReunionStartTimestamp { get; }
	public long FriendReunionEndTimestamp { get; }
	public List<FriendCallData> InviterRecallFriendDatas { get; }
	public List<CallBackFriendData> InviterTeamFriendDatas { get; }
	public bool IsFriendReunionActivityShow { get; set; }

	// Methods

	// RVA: 0x4832A28 Offset: 0x4832A28 VA: 0x4832A28
	private byte get_ReadyFlag() { }

	// RVA: 0x4832A80 Offset: 0x4832A80 VA: 0x4832A80
	private void set_ReadyFlag(byte value) { }

	// RVA: 0x4832DC0 Offset: 0x4832DC0 VA: 0x4832DC0
	public uint get_CallBackID() { }

	// RVA: 0x4832E30 Offset: 0x4832E30 VA: 0x4832E30
	public bool get_IsCallBackOpen() { }

	// RVA: 0x4832F10 Offset: 0x4832F10 VA: 0x4832F10
	public bool get_IsFriendReunionExpire() { }

	// RVA: 0x4832FD8 Offset: 0x4832FD8 VA: 0x4832FD8
	public bool get_IsFriendReunionOpen() { }

	// RVA: 0x483304C Offset: 0x483304C VA: 0x483304C
	public bool get_IsPlayerCallBack() { }

	// RVA: 0x48330B0 Offset: 0x48330B0 VA: 0x48330B0
	public bool get_IsUserLevelMatchReunionPlayerLevelLimit() { }

	// RVA: 0x483316C Offset: 0x483316C VA: 0x483316C
	public uint get_ReunionPlayerLevelLimit() { }

	// RVA: 0x48331C4 Offset: 0x48331C4 VA: 0x48331C4
	public void set_FriendReunionInActivityOpen(bool value) { }

	// RVA: 0x4833224 Offset: 0x4833224 VA: 0x4833224
	public bool get_FriendReunionInActivityOpen() { }

	// RVA: 0x483327C Offset: 0x483327C VA: 0x483327C
	public long get_FriendReunionStartTimestamp() { }

	// RVA: 0x48332EC Offset: 0x48332EC VA: 0x48332EC
	public long get_FriendReunionEndTimestamp() { }

	// RVA: 0x483335C Offset: 0x483335C VA: 0x483335C
	public List<FriendCallData> get_InviterRecallFriendDatas() { }

	// RVA: 0x48333BC Offset: 0x48333BC VA: 0x48333BC
	public List<CallBackFriendData> get_InviterTeamFriendDatas() { }

	// RVA: 0x483341C Offset: 0x483341C VA: 0x483341C
	public bool get_IsFriendReunionActivityShow() { }

	// RVA: 0x4833474 Offset: 0x4833474 VA: 0x4833474
	public void set_IsFriendReunionActivityShow(bool value) { }

	// RVA: 0x48334D4 Offset: 0x48334D4 VA: 0x48334D4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4833534 Offset: 0x4833534 VA: 0x4833534 Slot: 4
	public override void Init() { }

	// RVA: 0x48335A8 Offset: 0x48335A8 VA: 0x48335A8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4833844 Offset: 0x4833844 VA: 0x4833844
	private UIModelFriendReunion.EFriendStatusType GetFriendStatusType(BaseProfileInfo info) { }

	// RVA: 0x4833968 Offset: 0x4833968 VA: 0x4833968
	private UIModelFriendReunion.EFriendStatusType GetFriendStatusTypeInGroup(BaseProfileInfo info) { }

	// RVA: 0x4832CE0 Offset: 0x4832CE0 VA: 0x4832CE0
	public void ProcessFriendReunionFakingActivityData() { }

	// RVA: 0x4833D84 Offset: 0x4833D84 VA: 0x4833D84
	public CallbackTaskInfo GetSelfTaskInfoByTaskID(uint taskID) { }

	// RVA: 0x4833EC8 Offset: 0x4833EC8 VA: 0x4833EC8
	public bool HasSetInviterID() { }

	// RVA: 0x4833F40 Offset: 0x4833F40 VA: 0x4833F40
	public UIModelFriendReunion.BtnOperateType GetBtnOperateState(CallbackTaskInfo info) { }

	// RVA: 0x4834068 Offset: 0x4834068 VA: 0x4834068
	public bool HasInvitedReturners() { }

	// RVA: 0x48343EC Offset: 0x48343EC VA: 0x48343EC
	public string GetTaskTitle(CallbackTaskDesc DescData) { }

	// RVA: 0x483461C Offset: 0x483461C VA: 0x483461C
	public List<CallbackProcessDesc> GetCallBackProgressItemDatas() { }

	// RVA: 0x48348E4 Offset: 0x48348E4 VA: 0x48348E4
	public int GetCurCallBackScore() { }

	// RVA: 0x48349D8 Offset: 0x48349D8 VA: 0x48349D8
	public string GetActivityStartEndTime() { }

	// RVA: 0x4834B24 Offset: 0x4834B24 VA: 0x4834B24
	public int GetCallBackScore() { }

	// RVA: 0x4834C18 Offset: 0x4834C18 VA: 0x4834C18
	public int GetGameScore() { }

	// RVA: 0x4834D0C Offset: 0x4834D0C VA: 0x4834D0C
	public int GetGameScoreMax() { }

	// RVA: 0x4834E04 Offset: 0x4834E04 VA: 0x4834E04
	private int GetPlayMaxTimes() { }

	// RVA: 0x48342C8 Offset: 0x48342C8 VA: 0x48342C8
	public bool CheckFriendIsCalledBack(ulong accountID) { }

	// RVA: 0x4834EF8 Offset: 0x4834EF8 VA: 0x4834EF8
	public bool ReachMaxInTeamScore(ulong accountID) { }

	// RVA: 0x4835178 Offset: 0x4835178 VA: 0x4835178
	public List<CallbackTaskDesc> GetCallBackTaskDescs() { }

	// RVA: 0x48351D8 Offset: 0x48351D8 VA: 0x48351D8
	public bool IsSuccessBind() { }

	// RVA: 0x4835264 Offset: 0x4835264 VA: 0x4835264
	public ulong GetBindFriendAccountID() { }

	// RVA: 0x48352DC Offset: 0x48352DC VA: 0x48352DC
	public CallbackRequest GetRequestSenderData(ulong accountID) { }

	// RVA: 0x4835558 Offset: 0x4835558 VA: 0x4835558
	public bool CheckProgressAwardIsClaimed(uint processID) { }

	// RVA: 0x48356D8 Offset: 0x48356D8 VA: 0x48356D8
	public bool CheckProgressValReached(int progressVal) { }

	// RVA: 0x483574C Offset: 0x483574C VA: 0x483574C
	public bool IsReunionInviterShow() { }

	// RVA: 0x4835D40 Offset: 0x4835D40 VA: 0x4835D40
	public bool IsReunionInviteeShow() { }

	// RVA: 0x48357C0 Offset: 0x48357C0 VA: 0x48357C0
	public bool CheckHasInviterRecallFriends() { }

	// RVA: 0x4836090 Offset: 0x4836090 VA: 0x4836090
	public void SetInviterRecallFriends() { }

	// RVA: 0x483678C Offset: 0x483678C VA: 0x483678C
	public void SetInviterTeamFriends() { }

	// RVA: 0x4836C10 Offset: 0x4836C10 VA: 0x4836C10
	public void RefreshCallBackFriendData(CallBackFriendData data) { }

	// RVA: 0x4836D50 Offset: 0x4836D50 VA: 0x4836D50
	public void ProcessReturnPlayerConfigDesc(ReturnPlayerConfigDesc returnPlayerConfigDesc) { }

	// RVA: 0x4836DB8 Offset: 0x4836DB8 VA: 0x4836DB8
	public float GetCurProgressStageRate() { }

	// RVA: 0x4837174 Offset: 0x4837174 VA: 0x4837174
	public int GetFriendReunionInviteeRedTips() { }

	// RVA: 0x4837424 Offset: 0x4837424 VA: 0x4837424
	public int GetFriendReunionInviterRedTips() { }

	// RVA: 0x4837724 Offset: 0x4837724 VA: 0x4837724
	public void NotifyUpdateRedTipsInActivityTab() { }

	// RVA: 0x48377C8 Offset: 0x48377C8 VA: 0x48377C8
	public void OnUpdateCallBackValidFriends(ulong[] account_ids) { }

	// RVA: 0x4837A34 Offset: 0x4837A34 VA: 0x4837A34
	public void OnCallbackAcceptInviteUpdate(CallbackAcceptInviteNtf callbackUpAcceptInviteNtf) { }

	// RVA: 0x4837E84 Offset: 0x4837E84 VA: 0x4837E84
	public void OnCallbackPointUpdate(CallbackPointUpdateNtf callbackUpPointValue) { }

	// RVA: 0x4838370 Offset: 0x4838370 VA: 0x4838370
	public void OnReceiveCallBackInvite(FriendCallbackInviteNtf callbackUpInvite) { }

	// RVA: 0x483868C Offset: 0x483868C VA: 0x483868C
	public void OnInviteeTaskProgressChange(CallbackTaskUpdateNtf updateValue) { }

	// RVA: 0x4838AC0 Offset: 0x4838AC0 VA: 0x4838AC0
	public void RequestCallBackValidFriendInfos() { }

	// RVA: 0x4838FC8 Offset: 0x4838FC8 VA: 0x4838FC8
	public HttpRequest RequestFriendReunionDesc(bool force = false, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x48396CC Offset: 0x48396CC VA: 0x48396CC
	private void SetCallbackProcessDesc(CSGetReturnPlayerSettingDescRes info) { }

	// RVA: 0x4839308 Offset: 0x4839308 VA: 0x4839308
	public HttpRequest RequestFriendReunionInfo(bool force = false, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4838C28 Offset: 0x4838C28 VA: 0x4838C28
	public void RequestCallBackValidFriends() { }

	// RVA: 0x4839CCC Offset: 0x4839CCC VA: 0x4839CCC
	private void ProcessInfoType() { }

	// RVA: 0x4839EB0 Offset: 0x4839EB0 VA: 0x4839EB0
	public void RequestClaimProgressAward(uint processID) { }

	// RVA: 0x483A278 Offset: 0x483A278 VA: 0x483A278
	public void RequestRecallFriends(List<ulong> accountIDs) { }

	// RVA: 0x483A684 Offset: 0x483A684 VA: 0x483A684
	public void RequestAcceptFriendCallbackInvite(ulong inviterID) { }

	// RVA: 0x483A9A4 Offset: 0x483A9A4 VA: 0x483A9A4
	public void RequestAward(uint taskID) { }

	// RVA: 0x483AC74 Offset: 0x483AC74 VA: 0x483AC74
	public void .ctor() { }

	// RVA: 0x483B158 Offset: 0x483B158 VA: 0x483B158
	private static void .cctor() { }

	// RVA: 0x483B1F0 Offset: 0x483B1F0 VA: 0x483B1F0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x483B1F8 Offset: 0x483B1F8 VA: 0x483B1F8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BtnOperateType // TypeDefIndex: 25876
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriendReunion.BtnOperateType None = 0;
	public const UIModelFriendReunion.BtnOperateType LevelLimit = 1;
	public const UIModelFriendReunion.BtnOperateType Goto = 2;
	public const UIModelFriendReunion.BtnOperateType FinishedWithNoInviterID = 3;
	public const UIModelFriendReunion.BtnOperateType CanClaim = 4;
	public const UIModelFriendReunion.BtnOperateType Claimed = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFriendStatusType // TypeDefIndex: 25877
{

	// Fields
	public int value__; // 0x0
	public const UIModelFriendReunion.EFriendStatusType None = 0;
	public const UIModelFriendReunion.EFriendStatusType CanInvite = 1;
	public const UIModelFriendReunion.EFriendStatusType CanJoinGroup = 2;
	public const UIModelFriendReunion.EFriendStatusType CanInviteAndJoin = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25878
{

	// Fields
	public static readonly UIModelFriendReunion.<>c <>9; // 0x0
	public static Comparison<CallbackProcessDesc> <>9__120_0; // 0x8

	// Methods

	// RVA: 0x483B200 Offset: 0x483B200 VA: 0x483B200
	private static void .cctor() { }

	// RVA: 0x483B264 Offset: 0x483B264 VA: 0x483B264
	public void .ctor() { }

	// RVA: 0x483B26C Offset: 0x483B26C VA: 0x483B26C
	internal int <SetCallbackProcessDesc>b__120_0(CallbackProcessDesc x, CallbackProcessDesc y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 25879
{

	// Fields
	public FriendAccountInfo friend; // 0x10

	// Methods

	// RVA: 0x4836080 Offset: 0x4836080 VA: 0x4836080
	public void .ctor() { }

	// RVA: 0x483B298 Offset: 0x483B298 VA: 0x483B298
	internal bool <IsReunionInviteeShow>b__0(CallbackRequest x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass104_0 // TypeDefIndex: 25880
{

	// Fields
	public FriendAccountInfo friend; // 0x10

	// Methods

	// RVA: 0x4836088 Offset: 0x4836088 VA: 0x4836088
	public void .ctor() { }

	// RVA: 0x483B2C8 Offset: 0x483B2C8 VA: 0x483B2C8
	internal bool <CheckHasInviterRecallFriends>b__0(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 25881
{

	// Fields
	public FriendAccountInfo friend; // 0x10

	// Methods

	// RVA: 0x4836784 Offset: 0x4836784 VA: 0x4836784
	public void .ctor() { }

	// RVA: 0x483B2F8 Offset: 0x483B2F8 VA: 0x483B2F8
	internal bool <SetInviterRecallFriends>b__0(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass113_0 // TypeDefIndex: 25882
{

	// Fields
	public ulong accountIDNeedRemove; // 0x10

	// Methods

	// RVA: 0x4837A2C Offset: 0x4837A2C VA: 0x4837A2C
	public void .ctor() { }

	// RVA: 0x483B328 Offset: 0x483B328 VA: 0x483B328
	internal bool <OnUpdateCallBackValidFriends>b__0(FriendAccountInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass114_0 // TypeDefIndex: 25883
{

	// Fields
	public CallbackAcceptInviteNtf callbackUpAcceptInviteNtf; // 0x10

	// Methods

	// RVA: 0x4837E7C Offset: 0x4837E7C VA: 0x4837E7C
	public void .ctor() { }

	// RVA: 0x483B34C Offset: 0x483B34C VA: 0x483B34C
	internal bool <OnCallbackAcceptInviteUpdate>b__0(ReturnerCallbackInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass115_0 // TypeDefIndex: 25884
{

	// Fields
	public ReturnerGamePlayedInfo returnerInfo; // 0x10

	// Methods

	// RVA: 0x4838328 Offset: 0x4838328 VA: 0x4838328
	public void .ctor() { }

	// RVA: 0x483B37C Offset: 0x483B37C VA: 0x483B37C
	internal bool <OnCallbackPointUpdate>b__0(ReturnerCallbackInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 25885
{

	// Fields
	public FriendCallbackInviteNtf callbackUpInvite; // 0x10

	// Methods

	// RVA: 0x4838684 Offset: 0x4838684 VA: 0x4838684
	public void .ctor() { }

	// RVA: 0x483B3AC Offset: 0x483B3AC VA: 0x483B3AC
	internal bool <OnReceiveCallBackInvite>b__0(CallbackRequest x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass119_0 // TypeDefIndex: 25886
{

	// Fields
	public UIModelFriendReunion <>4__this; // 0x10
	public string cmd; // 0x18
	public HttpManager.EHttpChannel channel; // 0x20

	// Methods

	// RVA: 0x4839300 Offset: 0x4839300 VA: 0x4839300
	public void .ctor() { }

	// RVA: 0x483B3DC Offset: 0x483B3DC VA: 0x483B3DC
	internal void <RequestFriendReunionDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass121_0 // TypeDefIndex: 25887
{

	// Fields
	public UIModelFriendReunion <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4839CBC Offset: 0x4839CBC VA: 0x4839CBC
	public void .ctor() { }

	// RVA: 0x483B93C Offset: 0x483B93C VA: 0x483B93C
	internal void <RequestFriendReunionInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass122_0 // TypeDefIndex: 25888
{

	// Fields
	public UIModelFriendReunion <>4__this; // 0x10
	public string cmd; // 0x18
	public List<FriendAccountInfo> list; // 0x20

	// Methods

	// RVA: 0x4839CC4 Offset: 0x4839CC4 VA: 0x4839CC4
	public void .ctor() { }

	// RVA: 0x483BAC8 Offset: 0x483BAC8 VA: 0x483BAC8
	internal void <RequestCallBackValidFriends>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass124_0 // TypeDefIndex: 25889
{

	// Fields
	public UIModelFriendReunion <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x483A270 Offset: 0x483A270 VA: 0x483A270
	public void .ctor() { }

	// RVA: 0x483BE54 Offset: 0x483BE54 VA: 0x483BE54
	internal void <RequestClaimProgressAward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass124_1 // TypeDefIndex: 25890
{

	// Fields
	public CSClaimCallbackProcessRewardRes info; // 0x10

	// Methods

	// RVA: 0x483C2D4 Offset: 0x483C2D4 VA: 0x483C2D4
	public void .ctor() { }

	// RVA: 0x483C2DC Offset: 0x483C2DC VA: 0x483C2DC
	internal bool <RequestClaimProgressAward>b__1(uint x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass125_0 // TypeDefIndex: 25891
{

	// Fields
	public UIModelFriendReunion <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x483A67C Offset: 0x483A67C VA: 0x483A67C
	public void .ctor() { }

	// RVA: 0x483C300 Offset: 0x483C300 VA: 0x483C300
	internal void <RequestRecallFriends>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass125_1 // TypeDefIndex: 25892
{

	// Fields
	public ulong receiverID; // 0x10

	// Methods

	// RVA: 0x483C7F4 Offset: 0x483C7F4 VA: 0x483C7F4
	public void .ctor() { }

	// RVA: 0x483C7FC Offset: 0x483C7FC VA: 0x483C7FC
	internal bool <RequestRecallFriends>b__1(CallbackRequest x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 25893
{

	// Fields
	public UIModelFriendReunion <>4__this; // 0x10
	public string cmd; // 0x18
	public ulong inviterID; // 0x20

	// Methods

	// RVA: 0x483A99C Offset: 0x483A99C VA: 0x483A99C
	public void .ctor() { }

	// RVA: 0x483C820 Offset: 0x483C820 VA: 0x483C820
	internal void <RequestAcceptFriendCallbackInvite>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass127_0 // TypeDefIndex: 25894
{

	// Fields
	public UIModelFriendReunion <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x483AC6C Offset: 0x483AC6C VA: 0x483AC6C
	public void .ctor() { }

	// RVA: 0x483C8E4 Offset: 0x483C8E4 VA: 0x483C8E4
	internal void <RequestAward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 25895
{

	// Fields
	public uint taskID; // 0x10

	// Methods

	// RVA: 0x4833EC0 Offset: 0x4833EC0 VA: 0x4833EC0
	public void .ctor() { }

	// RVA: 0x483C9F4 Offset: 0x483C9F4 VA: 0x483C9F4
	internal bool <GetSelfTaskInfoByTaskID>b__0(CallbackTaskInfo x) { }
}
