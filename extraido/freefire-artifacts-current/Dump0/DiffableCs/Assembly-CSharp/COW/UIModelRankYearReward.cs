// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRankYearReward : UIBaseModel // TypeDefIndex: 26889
{

	// Fields
	public const uint PropID_PlayerRankYearInfoUpdated = 1;
	public const uint PropID_AllRankYearDescUpdated = 2;
	private const string WeeklyLimitTipShownKeyFmt = "RankYearWeeklyLimitTipShown_{0}";
	private const int BigRewardRefreshHour = 4;
	private bool m_IsRequestingRankYearInfo; // 0x1C
	private bool m_IsRequestingRankYearAllDesc; // 0x1D
	private bool m_IsOpeningRankYearChests; // 0x1E
	private bool m_DebugForceOpen2027; // 0x1F
	private CSGetRankYearInfoRes m_PlayerRankYearInfo; // 0x20
	private CSGetRankYearAllDescRes m_AllRankYearDesc; // 0x28
	private CSOpenRankYearChestsRes m_PendingGrandRewardResult; // 0x30
	private bool m_IsPendingGrandRewardAutoOpened; // 0x38
	private bool m_IsWaitingInfoForGrandReward; // 0x39
	private bool m_IsWaitingDescForGrandReward; // 0x3A
	private int m_ActiveChestOpenWndCount; // 0x3C
	[CompilerGenerated]
	private uint <SmallChestGainedDelta>k__BackingField; // 0x40
	[CompilerGenerated]
	private ERankYearInfoUpdateSource <PendingSmallChestTipsSource>k__BackingField; // 0x44

	// Properties
	public uint SmallChestGainedDelta { get; set; }
	public ERankYearInfoUpdateSource PendingSmallChestTipsSource { get; set; }
	public bool HasPendingSmallChestTips { get; }
	public CSGetRankYearInfoRes PlayerRankYearInfo { get; }
	public CSGetRankYearAllDescRes AllRankYearDesc { get; }
	public uint ChestOpenCountPerRequest { get; }
	public uint NextChestOpenCount { get; }
	public bool IsChestOpenInProgress { get; }
	public bool IsWeeklyLimitTipShown { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4C26E84 Offset: 0x4C26E84 VA: 0x4C26E84
	public uint get_SmallChestGainedDelta() { }

	[CompilerGenerated]
	// RVA: 0x4C26E8C Offset: 0x4C26E8C VA: 0x4C26E8C
	private void set_SmallChestGainedDelta(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4C26E94 Offset: 0x4C26E94 VA: 0x4C26E94
	public ERankYearInfoUpdateSource get_PendingSmallChestTipsSource() { }

	[CompilerGenerated]
	// RVA: 0x4C26E9C Offset: 0x4C26E9C VA: 0x4C26E9C
	private void set_PendingSmallChestTipsSource(ERankYearInfoUpdateSource value) { }

	// RVA: 0x4C26EA4 Offset: 0x4C26EA4 VA: 0x4C26EA4
	public bool get_HasPendingSmallChestTips() { }

	// RVA: 0x4C26F04 Offset: 0x4C26F04 VA: 0x4C26F04
	public CSGetRankYearInfoRes get_PlayerRankYearInfo() { }

	// RVA: 0x4C26F5C Offset: 0x4C26F5C VA: 0x4C26F5C
	public CSGetRankYearAllDescRes get_AllRankYearDesc() { }

	// RVA: 0x4C26FBC Offset: 0x4C26FBC VA: 0x4C26FBC
	public uint get_ChestOpenCountPerRequest() { }

	// RVA: 0x4C27144 Offset: 0x4C27144 VA: 0x4C27144
	public uint get_NextChestOpenCount() { }

	// RVA: 0x4C27290 Offset: 0x4C27290 VA: 0x4C27290
	public bool get_IsChestOpenInProgress() { }

	// RVA: 0x4C27320 Offset: 0x4C27320 VA: 0x4C27320
	public bool get_IsWeeklyLimitTipShown() { }

	// RVA: 0x4C274D8 Offset: 0x4C274D8 VA: 0x4C274D8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4C27538 Offset: 0x4C27538 VA: 0x4C27538 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4C275F4 Offset: 0x4C275F4 VA: 0x4C275F4
	public bool IsRankYearChest2027Open() { }

	// RVA: 0x4C276A0 Offset: 0x4C276A0 VA: 0x4C276A0
	public bool IsLadderMatchChangeSkin2027Open() { }

	// RVA: 0x4C2774C Offset: 0x4C2774C VA: 0x4C2774C
	public void SetDebugForceOpen(bool forceOpen) { }

	// RVA: 0x4C277AC Offset: 0x4C277AC VA: 0x4C277AC
	public void RequestRankYearInfo(bool forceRefresh = false, ERankYearInfoUpdateSource updateSource = 0) { }

	// RVA: 0x4C27C24 Offset: 0x4C27C24 VA: 0x4C27C24
	public void RequestRankYearAllDesc(bool forceRefresh = false) { }

	// RVA: 0x4C27F5C Offset: 0x4C27F5C VA: 0x4C27F5C
	public void ConsumeSmallChestTips() { }

	// RVA: 0x4C28160 Offset: 0x4C28160 VA: 0x4C28160
	public void OpenRankYearChests() { }

	// RVA: 0x4C284CC Offset: 0x4C284CC VA: 0x4C284CC
	public bool ShowAutoOpenedChests(RankYearAutoOpenedDetail detail) { }

	// RVA: 0x4C2888C Offset: 0x4C2888C VA: 0x4C2888C
	public void ApplyOpenRankYearChestsResult(CSOpenRankYearChestsRes result, bool isAutoOpened = false) { }

	// RVA: 0x4C27038 Offset: 0x4C27038 VA: 0x4C27038
	public RankYearChestConfigDesc GetCurrentYearChestConfig() { }

	// RVA: 0x4C28E60 Offset: 0x4C28E60 VA: 0x4C28E60
	public bool IsWeeklyChestLimitReached() { }

	// RVA: 0x4C28EF0 Offset: 0x4C28EF0 VA: 0x4C28EF0
	public bool IsChestLimitReached() { }

	// RVA: 0x4C28F88 Offset: 0x4C28F88 VA: 0x4C28F88
	public void MarkWeeklyLimitTipShown() { }

	// RVA: 0x4C29054 Offset: 0x4C29054 VA: 0x4C29054
	public bool IsBigRewardObtained(uint itemId) { }

	// RVA: 0x4C290F8 Offset: 0x4C290F8 VA: 0x4C290F8
	public List<BaseItemInfo> GetSeasonYearBigRewardList(bool sortByQuality = true) { }

	// RVA: 0x4C29A48 Offset: 0x4C29A48 VA: 0x4C29A48
	public List<BaseItemInfo> GetCurrentMonthMiddleRewardList(bool sortByQuality = true, bool sortByPoolItemId = false) { }

	// RVA: 0x4C29EDC Offset: 0x4C29EDC VA: 0x4C29EDC
	public List<BaseItemInfo> GetCurrentMonthSmallRewardList(bool sortByQuality = true, bool sortByPoolItemId = false) { }

	// RVA: 0x4C298EC Offset: 0x4C298EC VA: 0x4C298EC
	public void SortRewardItemListByQuality(List<BaseItemInfo> rewardItemList) { }

	// RVA: 0x4C29D54 Offset: 0x4C29D54 VA: 0x4C29D54
	private void SortRewardItemListByPoolItemId(List<BaseItemInfo> rewardItemList, uint[] poolItemIds) { }

	// RVA: 0x4C2A00C Offset: 0x4C2A00C VA: 0x4C2A00C
	private void RefreshPendingSmallChestTips(ERankYearInfoUpdateSource updateSource) { }

	// RVA: 0x4C2A0A4 Offset: 0x4C2A0A4 VA: 0x4C2A0A4
	private void RefreshWeeklyLimitTipShown() { }

	// RVA: 0x4C273D8 Offset: 0x4C273D8 VA: 0x4C273D8
	private string GetWeeklyLimitTipShownKey() { }

	// RVA: 0x4C27B78 Offset: 0x4C27B78 VA: 0x4C27B78
	private void TryApplyPendingGrandRewardResult() { }

	// RVA: 0x4C287A0 Offset: 0x4C287A0 VA: 0x4C287A0
	private void PresentOpenResult(CSOpenRankYearChestsRes result, bool isAutoOpened) { }

	// RVA: 0x4C28BCC Offset: 0x4C28BCC VA: 0x4C28BCC
	private void ShowRankYearChestOpenWnd(CSOpenRankYearChestsRes result, bool isAutoOpened) { }

	// RVA: 0x4C2A1D4 Offset: 0x4C2A1D4 VA: 0x4C2A1D4
	private void OnChestOpenWndClosed() { }

	// RVA: 0x4C29B78 Offset: 0x4C29B78 VA: 0x4C29B78
	private RankYearChestRewardConfigDesc GetCurrentMonthRewardConfig() { }

	// RVA: 0x4C292C0 Offset: 0x4C292C0 VA: 0x4C292C0
	private RankYearChestRewardPoolConfigDesc GetRewardPool(uint poolId) { }

	// RVA: 0x4C294C8 Offset: 0x4C294C8 VA: 0x4C294C8
	private void AppendRewardItemList(RankYearChestRewardPoolConfigDesc rewardPool, List<BaseItemInfo> target, HashSet<uint> dedupeIds) { }

	// RVA: 0x4C2A238 Offset: 0x4C2A238 VA: 0x4C2A238
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4C2A240 Offset: 0x4C2A240 VA: 0x4C2A240
	private void <RequestRankYearAllDesc>b__43_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4C2A68C Offset: 0x4C2A68C VA: 0x4C2A68C
	private void <OpenRankYearChests>b__45_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4C2A87C Offset: 0x4C2A87C VA: 0x4C2A87C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26887
{

	// Fields
	public static readonly UIModelRankYearReward.<>c <>9; // 0x0
	public static Comparison<BaseItemInfo> <>9__56_0; // 0x8

	// Methods

	// RVA: 0x4C2A884 Offset: 0x4C2A884 VA: 0x4C2A884
	private static void .cctor() { }

	// RVA: 0x4C2A8E8 Offset: 0x4C2A8E8 VA: 0x4C2A8E8
	public void .ctor() { }

	// RVA: 0x4C2A8F0 Offset: 0x4C2A8F0 VA: 0x4C2A8F0
	internal int <SortRewardItemListByQuality>b__56_0(BaseItemInfo left, BaseItemInfo right) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 26888
{

	// Fields
	public UIModelRankYearReward <>4__this; // 0x10
	public ERankYearInfoUpdateSource updateSource; // 0x18

	// Methods

	// RVA: 0x4C27B70 Offset: 0x4C27B70 VA: 0x4C27B70
	public void .ctor() { }

	// RVA: 0x4C2A9C0 Offset: 0x4C2A9C0 VA: 0x4C2A9C0
	internal void <RequestRankYearInfo>b__0(HttpErrorCode errorCode, object res) { }
}
