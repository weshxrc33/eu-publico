// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCraftlandProfile : UIBaseModel // TypeDefIndex: 25739
{

	// Fields
	public const uint PropID_FollowListChanged = 1;
	public const uint PropID_FollowedStatsChanged = 2;
	public const uint PropID_RedPointChanged = 4;
	public const uint PropID_ConfigChanged = 8;
	public const uint PropID_OperationCDChanged = 16;
	public const uint PropID_PinDataChanged = 32;
	public const uint PropID_WorkshopCreatorStatsChanged = 64;
	public const uint PropID_BioChanged = 128;
	public const uint PropID_ClaimCreatorRewardChanged = 256;
	public const uint PropID_FollowedCreatorListRedPointChanged = 1024;
	public const ulong DefaultOpCDSeconds = 5;
	public const ulong SelfWorkshopCreatorStatsOpCDSeconds = 300;
	public const ulong ClaimCreatorRewardOpCDSeconds = 1;
	public const int DefaultBioMaxLength = 40;
	private const string CRAFTLAND_STAT_CACHE_KEY_PREFIX = "ProfileCraftlandStat_";
	private const string CREATOR_LEVEL_UP_POPUP_SHOWN_KEY_PREFIX = "CraftlandCreatorLevelUpPopupShown_";
	private const string FOLLOWED_CREATOR_LIST_VIEWED_AT_KEY_PREFIX = "CraftlandFollowedCreatorListViewedAt_";
	private int m_RemainingFollowCapacity; // 0x1C
	private ulong m_RemainingFollowCapacityUpdateAt; // 0x20
	private const ulong RemainingFollowCapacityValidSeconds = 300;
	private readonly Dictionary<ulong, WorkshopAuthorInfo> m_AuthorInfoCache; // 0x28
	private readonly Dictionary<ulong, long> m_LastSeenCreatorUpdateAt; // 0x30
	private readonly Dictionary<uint, ulong> m_LastOpTime; // 0x38
	private readonly List<AccountInfoBasic> m_Follows; // 0x40
	private readonly List<ulong> m_FollowsPinnedCreators; // 0x48
	private readonly Dictionary<ulong, WorkshopCreatorStats> m_FollowedCreatorStats; // 0x50
	private readonly Dictionary<string, int> m_ProfileStatDeltaResult; // 0x58
	private readonly Dictionary<string, ulong> m_ProfileStatBaselineRuntime; // 0x60
	private List<WorkshopCreatorPrivilegeWarp> m_CreatorPrivilegeInfos; // 0x68
	private CSVAsyncDataMap<uint, WorkShopCreatorLevel> m_WorkShopCreatorLevelMap; // 0x70
	private uint m_WorkshopCreatorMaxLevel; // 0x78
	private List<WorkShopCreatorLevel> m_WorkShopCreatorLevelList; // 0x80
	private bool m_HasFetchedFollows; // 0x88
	private CraftlandCreatorStats m_WorkShopCreatorStats; // 0x90

	// Properties
	public List<WorkShopCreatorLevel> WorkShopCreatorLevelList { get; }
	public CraftlandCreatorStats WorkShopCreatorStats { get; }

	// Methods

	// RVA: 0x47A80F8 Offset: 0x47A80F8 VA: 0x47A80F8
	public List<WorkShopCreatorLevel> get_WorkShopCreatorLevelList() { }

	// RVA: 0x47A8158 Offset: 0x47A8158 VA: 0x47A8158
	public CraftlandCreatorStats get_WorkShopCreatorStats() { }

	// RVA: 0x47A81B0 Offset: 0x47A81B0 VA: 0x47A81B0
	public void RemoveMapFromPinnedMaps(string longShareCode) { }

	// RVA: 0x47A82A4 Offset: 0x47A82A4 VA: 0x47A82A4
	public int GetWorkshopDraftCountLimit() { }

	// RVA: 0x47A83E4 Offset: 0x47A83E4 VA: 0x47A83E4
	public string GetWorkshopDraftCountLimitTips() { }

	// RVA: 0x47A86E0 Offset: 0x47A86E0 VA: 0x47A86E0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47A8740 Offset: 0x47A8740 VA: 0x47A8740 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x47A89B4 Offset: 0x47A89B4 VA: 0x47A89B4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47A8C38 Offset: 0x47A8C38 VA: 0x47A8C38 Slot: 13
	public override void ClearCache() { }

	// RVA: 0x47A8CA4 Offset: 0x47A8CA4 VA: 0x47A8CA4
	public void ClearProfileStatDeltaResult() { }

	// RVA: 0x47A8D34 Offset: 0x47A8D34 VA: 0x47A8D34 Slot: 4
	public override void Init() { }

	// RVA: 0x47A861C Offset: 0x47A861C VA: 0x47A861C
	public WorkShopCreatorLevel GetWorkshopCreatorInfoByLv(uint level) { }

	// RVA: 0x47A8320 Offset: 0x47A8320 VA: 0x47A8320
	public WorkShopCreatorLevel GetCurrentWorkshopCreatorInfo() { }

	// RVA: 0x47A91F8 Offset: 0x47A91F8 VA: 0x47A91F8
	public WorkShopCreatorLevel GetNextWorkshopCreatorInfo() { }

	// RVA: 0x47A85B0 Offset: 0x47A85B0 VA: 0x47A85B0
	public uint GetCurrentWorkshopCreatorLv() { }

	// RVA: 0x47A92C0 Offset: 0x47A92C0 VA: 0x47A92C0
	public bool CheckShowCreatorLevelUpPopup(ref uint lastPopupLevel) { }

	// RVA: 0x47A9578 Offset: 0x47A9578 VA: 0x47A9578
	public void MarkCreatorLevelUpPopupShown(uint level) { }

	// RVA: 0x47A9764 Offset: 0x47A9764 VA: 0x47A9764
	public bool HasUnclaimedLevelAward() { }

	// RVA: 0x47A9920 Offset: 0x47A9920 VA: 0x47A9920
	public bool CanClaimAwardedLevel(uint level) { }

	// RVA: 0x47A9A7C Offset: 0x47A9A7C VA: 0x47A9A7C
	public bool RequestFollow(ulong creatorId, EUGCFollowScene scene = 0) { }

	// RVA: 0x47AA2DC Offset: 0x47AA2DC VA: 0x47AA2DC
	public bool RequestUnfollow(ulong creatorId, EUGCFollowScene scene = 0) { }

	// RVA: 0x47AA744 Offset: 0x47AA744 VA: 0x47AA744
	public bool RequestPinCreator(ulong creatorId) { }

	// RVA: 0x47AAC04 Offset: 0x47AAC04 VA: 0x47AAC04
	public bool RequestUnpinCreator(ulong creatorId) { }

	// RVA: 0x47AAF80 Offset: 0x47AAF80 VA: 0x47AAF80
	public void RequestGetFollows(bool force = false) { }

	// RVA: 0x47AB1C4 Offset: 0x47AB1C4 VA: 0x47AB1C4
	public List<AccountInfoBasic> GetFollowList() { }

	// RVA: 0x47AAAEC Offset: 0x47AAAEC VA: 0x47AAAEC
	public bool TryGetPinnedCreatorIndex(ulong AuthorId, out int index) { }

	// RVA: 0x47A87B8 Offset: 0x47A87B8 VA: 0x47A87B8
	public void RequestGetFollowedCreatorStats() { }

	// RVA: 0x47AB224 Offset: 0x47AB224 VA: 0x47AB224
	public bool TryGetFollowedCreatorStats(ulong creatorId, out WorkshopCreatorStats stats) { }

	// RVA: 0x47AB2F8 Offset: 0x47AB2F8 VA: 0x47AB2F8
	public Dictionary<ulong, WorkshopCreatorStats> GetFollowedCreatorStats() { }

	// RVA: 0x47AB358 Offset: 0x47AB358 VA: 0x47AB358
	public void UpdateFollowedCreatorListViewedAt() { }

	// RVA: 0x47AB5AC Offset: 0x47AB5AC VA: 0x47AB5AC
	public bool IsNeedShowFollowedCreatorListRedPoint() { }

	// RVA: 0x47AB87C Offset: 0x47AB87C VA: 0x47AB87C
	public bool RequestEditCreatorBio(ulong creatorId, string currentBio, string targetBio, WorkshopAuthorInfo authorInfo, out string message) { }

	// RVA: 0x47AC08C Offset: 0x47AC08C VA: 0x47AC08C
	public List<WorkshopCreatorPrivilegeWarp> GetCreatorPrivilegesForPlatform(uint currentLevel, uint nextLevel) { }

	// RVA: 0x47AC558 Offset: 0x47AC558 VA: 0x47AC558
	private string GenWorkshopPrivilegeValueTips(int currentValue, int nextValue) { }

	// RVA: 0x47AC704 Offset: 0x47AC704 VA: 0x47AC704
	public List<WorkshopCreatorPrivilegeWarp> GetCreatorPrivilegesForUI() { }

	// RVA: 0x47AC970 Offset: 0x47AC970 VA: 0x47AC970
	public void RequestUpdateCreatedMapPins(List<string> currentCodes, WorkshopAuthorInfo authorInfo) { }

	// RVA: 0x47ACE68 Offset: 0x47ACE68 VA: 0x47ACE68
	public bool RequestClaimCreatorReward(ulong creatorId, uint level) { }

	// RVA: 0x47AD420 Offset: 0x47AD420 VA: 0x47AD420
	public void RequestUpdateCreatorPrivilegeSwitches(bool disableNameColor) { }

	// RVA: 0x47AD7AC Offset: 0x47AD7AC VA: 0x47AD7AC
	public int GetProfileStatDelta(ulong authorId, string statName) { }

	// RVA: 0x47ADB20 Offset: 0x47ADB20 VA: 0x47ADB20
	public void EnsureProfileStatDeltaIfMissing(ulong authorId, string statName, ulong currentValue) { }

	// RVA: 0x47ABD34 Offset: 0x47ABD34 VA: 0x47ABD34
	private bool ValidateBioForSubmit(string currentBio, string targetBio, out string errorCodeOrKey) { }

	// RVA: 0x47AA088 Offset: 0x47AA088 VA: 0x47AA088
	private bool TryBeginOperation(ECraftlandProfileOperation op, ulong duration, out ulong remainSeconds) { }

	// RVA: 0x47AE080 Offset: 0x47AE080 VA: 0x47AE080
	private void SetFollows(List<AccountInfoBasic> follows, List<ulong> pinnedCreatorIds) { }

	// RVA: 0x47AA65C Offset: 0x47AA65C VA: 0x47AA65C
	public bool IsFollowing(ulong creatorId) { }

	// RVA: 0x47A9E74 Offset: 0x47A9E74 VA: 0x47A9E74
	private bool CanFollow(ulong creatorId, out string reason) { }

	// RVA: 0x47AE728 Offset: 0x47AE728 VA: 0x47AE728
	private void UpdateRemainingFollowCapacity(int value) { }

	// RVA: 0x47AE2C8 Offset: 0x47AE2C8 VA: 0x47AE2C8
	private bool IsRemainingFollowCapacityValid() { }

	// RVA: 0x47AE390 Offset: 0x47AE390 VA: 0x47AE390
	private void InvalidateRemainingFollowCapacity() { }

	// RVA: 0x47AE3F8 Offset: 0x47AE3F8 VA: 0x47AE3F8
	private void ShowPinLimitDialog() { }

	// RVA: 0x47AE7E0 Offset: 0x47AE7E0 VA: 0x47AE7E0
	private void ApplyFollowSuccess(CSFollowRes res) { }

	// RVA: 0x47AEAD8 Offset: 0x47AEAD8 VA: 0x47AEAD8
	private void ApplyUnfollowSuccess(ulong creatorId) { }

	// RVA: 0x47AEE60 Offset: 0x47AEE60 VA: 0x47AEE60
	private void ApplyPinCreatorSuccess(ulong creatorId) { }

	// RVA: 0x47AF03C Offset: 0x47AF03C VA: 0x47AF03C
	private void ApplyUnpinCreatorSuccess(ulong creatorId) { }

	// RVA: 0x47AD244 Offset: 0x47AD244 VA: 0x47AD244
	private bool CanClaimCreatorReward(CraftlandCreatorStats stats, uint level) { }

	// RVA: 0x47AF210 Offset: 0x47AF210 VA: 0x47AF210
	private void ApplyClaimCreatorRewardSuccess(ulong creatorId, uint level) { }

	// RVA: 0x47AF404 Offset: 0x47AF404 VA: 0x47AF404
	public void RequestSelfWorkshopCreatorStats() { }

	// RVA: 0x47AF5F8 Offset: 0x47AF5F8 VA: 0x47AF5F8
	public void UpdateWorkshopCreatorStats(WorkshopCreatorStats stats) { }

	// RVA: 0x47AF870 Offset: 0x47AF870 VA: 0x47AF870
	private void RecalculateProfileStatDeltaByRequest(CSGetWorkshopCreatorStatsRes data) { }

	// RVA: 0x47AF98C Offset: 0x47AF98C VA: 0x47AF98C
	private void RecalculateSingleProfileStatDelta(ulong viewerAccountId, ulong authorId, string statName, ulong currentValue, bool overwriteExisting) { }

	// RVA: 0x47A93E0 Offset: 0x47A93E0 VA: 0x47A93E0
	private static ulong GetCacheViewerAccountId() { }

	// RVA: 0x47ABFCC Offset: 0x47ABFCC VA: 0x47ABFCC
	private string NormalizeText(string value) { }

	// RVA: 0x47A8A2C Offset: 0x47A8A2C VA: 0x47A8A2C
	private void ClearAllCache() { }

	// RVA: 0x47AD8C4 Offset: 0x47AD8C4 VA: 0x47AD8C4
	private string BuildProfileStatKey(ulong viewerAccountId, ulong authorId, string statName) { }

	// RVA: 0x47A9484 Offset: 0x47A9484 VA: 0x47A9484
	private uint GetLastCreatorLevelUpPopupLevel(ulong viewerAccountId) { }

	// RVA: 0x47A9668 Offset: 0x47A9668 VA: 0x47A9668
	private string BuildCreatorLevelUpPopupShownKey(ulong viewerAccountId) { }

	// RVA: 0x47AB4B0 Offset: 0x47AB4B0 VA: 0x47AB4B0
	private string BuildFollowedCreatorListViewedAtKey(ulong viewerAccountId) { }

	// RVA: 0x47ADDBC Offset: 0x47ADDBC VA: 0x47ADDBC
	private int CalcProfileStatDeltaOnly(ulong viewerAccountId, ulong authorId, string statName, ulong currentValue) { }

	// RVA: 0x47AFC94 Offset: 0x47AFC94 VA: 0x47AFC94
	private bool TryGetProfileStatBaseline(string key, out ulong baselineValue) { }

	// RVA: 0x47AFEF8 Offset: 0x47AFEF8 VA: 0x47AFEF8
	private void UpdateFollowedCreatorStats(List<WorkshopCreatorStats> statsList) { }

	// RVA: 0x47ADF38 Offset: 0x47ADF38 VA: 0x47ADF38
	private void UpdateProfileStatBaseline(ulong viewerAccountId, ulong authorId, string statName, ulong baselineValue) { }

	// RVA: 0x47AFE4C Offset: 0x47AFE4C VA: 0x47AFE4C
	private int SafeConvertDiffToInt(ulong currentValue, ulong baselineValue) { }

	// RVA: 0x47B00A4 Offset: 0x47B00A4 VA: 0x47B00A4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x47B036C Offset: 0x47B036C VA: 0x47B036C
	private void <RequestGetFollows>b__59_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47B0490 Offset: 0x47B0490 VA: 0x47B0490
	private void <RequestGetFollowedCreatorStats>b__62_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47B0544 Offset: 0x47B0544 VA: 0x47B0544
	private void <RequestSelfWorkshopCreatorStats>b__91_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x47B05F0 Offset: 0x47B05F0 VA: 0x47B05F0
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x47B05F8 Offset: 0x47B05F8 VA: 0x47B05F8
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x47B0600 Offset: 0x47B0600 VA: 0x47B0600
	public void <>iFixBaseProxy_ClearCache() { }

	// RVA: 0x47B0608 Offset: 0x47B0608 VA: 0x47B0608
	public void <>iFixBaseProxy_Init() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25730
{

	// Fields
	public static readonly UIModelCraftlandProfile.<>c <>9; // 0x0
	public static Comparison<WorkShopCreatorLevel> <>9__46_0; // 0x8
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__72_1; // 0x10
	public static Action <>9__84_0; // 0x18

	// Methods

	// RVA: 0x47B0610 Offset: 0x47B0610 VA: 0x47B0610
	private static void .cctor() { }

	// RVA: 0x47B0674 Offset: 0x47B0674 VA: 0x47B0674
	public void .ctor() { }

	// RVA: 0x47B067C Offset: 0x47B067C VA: 0x47B067C
	internal int <Init>b__46_0(WorkShopCreatorLevel a, WorkShopCreatorLevel b) { }

	// RVA: 0x47B06A8 Offset: 0x47B06A8 VA: 0x47B06A8
	internal CommonRewardItemInfo <RequestClaimCreatorReward>b__72_1(BaseItemInfo item) { }

	// RVA: 0x47B06B4 Offset: 0x47B06B4 VA: 0x47B06B4
	internal void <ShowPinLimitDialog>b__84_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 25731
{

	// Fields
	public UIModelCraftlandProfile <>4__this; // 0x10
	public ulong creatorId; // 0x18

	// Methods

	// RVA: 0x47B0730 Offset: 0x47B0730 VA: 0x47B0730
	public void .ctor() { }

	// RVA: 0x47B0738 Offset: 0x47B0738 VA: 0x47B0738
	internal void <RequestFollow>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 25732
{

	// Fields
	public UIModelCraftlandProfile <>4__this; // 0x10
	public ulong creatorId; // 0x18

	// Methods

	// RVA: 0x47B0C40 Offset: 0x47B0C40 VA: 0x47B0C40
	public void .ctor() { }

	// RVA: 0x47B0C48 Offset: 0x47B0C48 VA: 0x47B0C48
	internal void <RequestUnfollow>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 25733
{

	// Fields
	public UIModelCraftlandProfile <>4__this; // 0x10
	public ulong creatorId; // 0x18

	// Methods

	// RVA: 0x47B0D2C Offset: 0x47B0D2C VA: 0x47B0D2C
	public void .ctor() { }

	// RVA: 0x47B0D34 Offset: 0x47B0D34 VA: 0x47B0D34
	internal void <RequestPinCreator>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass58_0 // TypeDefIndex: 25734
{

	// Fields
	public UIModelCraftlandProfile <>4__this; // 0x10
	public ulong creatorId; // 0x18

	// Methods

	// RVA: 0x47B0E18 Offset: 0x47B0E18 VA: 0x47B0E18
	public void .ctor() { }

	// RVA: 0x47B0E20 Offset: 0x47B0E20 VA: 0x47B0E20
	internal void <RequestUnpinCreator>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 25735
{

	// Fields
	public WorkshopAuthorInfo authorInfo; // 0x10
	public CSEditCreatorBioReq req; // 0x18
	public UIModelCraftlandProfile <>4__this; // 0x20
	public ulong creatorId; // 0x28

	// Methods

	// RVA: 0x47B0F04 Offset: 0x47B0F04 VA: 0x47B0F04
	public void .ctor() { }

	// RVA: 0x47B0F0C Offset: 0x47B0F0C VA: 0x47B0F0C
	internal void <RequestEditCreatorBio>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass71_0 // TypeDefIndex: 25736
{

	// Fields
	public WorkshopAuthorInfo authorInfo; // 0x10
	public List<string> currentCodes; // 0x18
	public UIModelCraftlandProfile <>4__this; // 0x20

	// Methods

	// RVA: 0x47B103C Offset: 0x47B103C VA: 0x47B103C
	public void .ctor() { }

	// RVA: 0x47B1044 Offset: 0x47B1044 VA: 0x47B1044
	internal void <RequestUpdateCreatedMapPins>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass72_0 // TypeDefIndex: 25737
{

	// Fields
	public UIModelCraftlandProfile <>4__this; // 0x10
	public ulong creatorId; // 0x18
	public uint level; // 0x20

	// Methods

	// RVA: 0x47B115C Offset: 0x47B115C VA: 0x47B115C
	public void .ctor() { }

	// RVA: 0x47B1164 Offset: 0x47B1164 VA: 0x47B1164
	internal void <RequestClaimCreatorReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 25738
{

	// Fields
	public bool disableNameColor; // 0x10

	// Methods

	// RVA: 0x47B14D4 Offset: 0x47B14D4 VA: 0x47B14D4
	public void .ctor() { }

	// RVA: 0x47B14DC Offset: 0x47B14DC VA: 0x47B14DC
	internal void <RequestUpdateCreatorPrivilegeSwitches>b__0(HttpErrorCode errorCode, object res) { }
}
