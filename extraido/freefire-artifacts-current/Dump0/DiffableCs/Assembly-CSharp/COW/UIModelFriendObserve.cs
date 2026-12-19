// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelFriendObserve : UIBaseModel // TypeDefIndex: 25875
{

	// Fields
	private uint m_CurWaitingTag; // 0x1C
	private ulong m_CurWaitingAccountID; // 0x20
	private uint m_CurMatchMode; // 0x28
	private uint m_CurGameMode; // 0x2C
	private ulong m_CurRoomId; // 0x30
	private string m_CurWorkshopCode; // 0x38
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x40
	public const string FRIENDSPECTATEREDTIPKEY = "FriendSpectateRedTip_Key";
	private Dictionary<uint, SpectateRankLimitDesc> m_SpectateRankLimitDescDic; // 0x48
	private uint m_ObserverRewardLimitPerPlayer; // 0x50
	private uint m_ObserverRewardLimitPerDay; // 0x54
	private uint m_RecvRewardLimitPerDay; // 0x58
	private Dictionary<uint, SpectateCurrencyRewardDesc> m_ObserverRewardDescDic; // 0x60
	private const int InGameObserverSkinParam_LikedIcon = 0;
	private const int InGameObserverSkinParam_LikeVFX = 1;
	private const int InGameObserverSkinParam_LikeSound = 2;
	private RegionActivityData m_InGameObserverSkinData; // 0x68
	public bool NeedUpdateWalletAfterReward; // 0x70
	public bool NeedUpdateWalletAfterGetReward; // 0x71

	// Properties
	public ResourceID LikedIconRes { get; }
	public ResourceID LikeVFXRes { get; }
	public ResourceID LikeSoundRes { get; }
	public uint ObserverRewardLimitPerPlayer { get; }
	public uint ObserverRewardLimitPerDay { get; }
	public uint RecvRewardLimitPerDay { get; }
	public uint CurWaitingTag { get; }
	public string CurWorkshopCode { get; }

	// Methods

	// RVA: 0x4830440 Offset: 0x4830440 VA: 0x4830440
	public ResourceID get_LikedIconRes() { }

	// RVA: 0x483058C Offset: 0x483058C VA: 0x483058C
	public ResourceID get_LikeVFXRes() { }

	// RVA: 0x48305F0 Offset: 0x48305F0 VA: 0x48305F0
	public ResourceID get_LikeSoundRes() { }

	// RVA: 0x4830654 Offset: 0x4830654 VA: 0x4830654
	public uint get_ObserverRewardLimitPerPlayer() { }

	// RVA: 0x48306AC Offset: 0x48306AC VA: 0x48306AC
	public uint get_ObserverRewardLimitPerDay() { }

	// RVA: 0x4830704 Offset: 0x4830704 VA: 0x4830704
	public uint get_RecvRewardLimitPerDay() { }

	// RVA: 0x483075C Offset: 0x483075C VA: 0x483075C
	public uint get_CurWaitingTag() { }

	// RVA: 0x48307BC Offset: 0x48307BC VA: 0x48307BC
	public string get_CurWorkshopCode() { }

	// RVA: 0x483081C Offset: 0x483081C VA: 0x483081C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x483087C Offset: 0x483087C VA: 0x483087C Slot: 4
	public override void Init() { }

	// RVA: 0x48308F0 Offset: 0x48308F0 VA: 0x48308F0 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4830A1C Offset: 0x4830A1C VA: 0x4830A1C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4830B80 Offset: 0x4830B80 VA: 0x4830B80
	public void ResetInGameObserverSkin() { }

	// RVA: 0x4830BE8 Offset: 0x4830BE8 VA: 0x4830BE8
	public void ProcessInGameObserverSkinActivity(RegionActivityData data) { }

	// RVA: 0x483049C Offset: 0x483049C VA: 0x483049C
	private ResourceID ParseInGameObserverSkinRes(int paramIndex) { }

	// RVA: 0x4830C50 Offset: 0x4830C50 VA: 0x4830C50
	public void UpdateCurWaitingTagAndAccountId(uint tag, ulong accoutID, uint matchMode, uint gameMode, ulong roomId = 0, string workshopCode) { }

	// RVA: 0x4830D2C Offset: 0x4830D2C VA: 0x4830D2C
	public void ProcessTagOptioanlPatchDownloadFinished(ResErrorCode errorCode, uint tag) { }

	// RVA: 0x4831090 Offset: 0x4831090 VA: 0x4831090
	public void ProcessOptionalDownloadPause(uint tag) { }

	// RVA: 0x483125C Offset: 0x483125C VA: 0x483125C
	public void ProcessOptionalDownloadPauseByTask(uint taskId, uint tag = 0) { }

	// RVA: 0x4830DC4 Offset: 0x4830DC4 VA: 0x4830DC4
	public void ProcessAfterObservsMapDownLoad(bool isAfterMapDownLoad) { }

	// RVA: 0x48313C4 Offset: 0x48313C4 VA: 0x48313C4
	public bool CanCurPlayerStateObserveExceptInGroup() { }

	// RVA: 0x4831558 Offset: 0x4831558 VA: 0x4831558
	private bool IsMatchMaking() { }

	// RVA: 0x48309B0 Offset: 0x48309B0 VA: 0x48309B0
	public void ClearWaitingData() { }

	// RVA: 0x4831654 Offset: 0x4831654 VA: 0x4831654
	public void RequestSetSetDisableFriendSpectateInfo(bool isHide) { }

	// RVA: 0x48318D0 Offset: 0x48318D0 VA: 0x48318D0
	public void ProcessObserverRewardLimitDesc(SpectateCurrencySettingDesc observerRewardLimitDesc) { }

	// RVA: 0x4831940 Offset: 0x4831940 VA: 0x4831940
	public void ProcessObserverRewardDesc(List<SpectateCurrencyRewardDesc> observerRewardDesc) { }

	// RVA: 0x4831B68 Offset: 0x4831B68 VA: 0x4831B68
	public void ProcessSpectateRankLimitDescs(List<SpectateRankLimitDesc> spectateRankLimitDescs) { }

	// RVA: 0x4831DD4 Offset: 0x4831DD4 VA: 0x4831DD4
	public uint GetSpectateRankLimitKey(uint matchMode, uint rank) { }

	// RVA: 0x4831E8C Offset: 0x4831E8C VA: 0x4831E8C
	public SpectateCurrencyRewardDesc GetObserverRewardDescById(uint rewardID) { }

	// RVA: 0x4831F48 Offset: 0x4831F48 VA: 0x4831F48
	public SpectateCurrencyRewardDesc GetObserverRewardCoinDesc() { }

	// RVA: 0x4832150 Offset: 0x4832150 VA: 0x4832150
	public bool CheckMeetSpectateRankLimit(uint matchMode, uint rank, ref uint levelLimit, ref string limitRankName) { }

	// RVA: 0x4832448 Offset: 0x4832448 VA: 0x4832448
	public void OnLocalPlayerLeaveTeamTrySpectate(uint leaveType) { }

	// RVA: 0x483265C Offset: 0x483265C VA: 0x483265C
	public void EventLogUGCShowMapDownload(uint tag) { }

	// RVA: 0x48327F4 Offset: 0x48327F4 VA: 0x48327F4
	public void .ctor() { }

	// RVA: 0x4832914 Offset: 0x4832914 VA: 0x4832914
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x483291C Offset: 0x483291C VA: 0x483291C
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4832924 Offset: 0x4832924 VA: 0x4832924
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 25874
{

	// Fields
	public UIModelFriendObserve <>4__this; // 0x10
	public string cmd; // 0x18
	public bool isHide; // 0x20

	// Methods

	// RVA: 0x48318C8 Offset: 0x48318C8 VA: 0x48318C8
	public void .ctor() { }

	// RVA: 0x483292C Offset: 0x483292C VA: 0x483292C
	internal void <RequestSetSetDisableFriendSpectateInfo>b__0(HttpErrorCode errorCode, object res) { }
}
