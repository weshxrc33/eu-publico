// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonRewardWndManager : SingletonModule<CommonRewardWndManager> // TypeDefIndex: 18474
{

	// Fields
	public const int MAX_ITEM_SHOWED_PER_POPUP = 5;
	public const int MAX_ITEM_SHOWED_PER_POPUP_DOUBLE_ROW = 10;
	private Queue<RewardWndCfg> m_RewardWndCfgQueue; // 0x18
	private RewardWndCfg m_CurrentRewardWndCfg; // 0x20

	// Methods

	// RVA: 0x278CC9C Offset: 0x278CC9C VA: 0x278CC9C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x278CCF8 Offset: 0x278CCF8 VA: 0x278CCF8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x278CD98 Offset: 0x278CD98 VA: 0x278CD98
	public void ShowOptionalTaskRewardView(List<BaseItemInfo> rewardList, Dictionary<ulong, uint> itemActivityIds, uint rowId, string title = "T_37_LQ_ACTIVITY_EXCHANGETITLE", Action<uint> selectAction) { }

	// RVA: 0x278D5B8 Offset: 0x278D5B8 VA: 0x278D5B8
	public void ShowOptionalBundleView(OptionalRewardWndCfg cfg) { }

	// RVA: 0x278D9A0 Offset: 0x278D9A0 VA: 0x278D9A0
	public void ShowHippoCrisisStoreView(HippoCrisisStoreWndCfg cfg) { }

	// RVA: 0x278DE0C Offset: 0x278DE0C VA: 0x278DE0C
	public void ShowLadderRankUpView(OptionalRewardRankInfoWndCfg cfg) { }

	// RVA: 0x278ED48 Offset: 0x278ED48 VA: 0x278ED48
	public void ShowUnlockMatchRewardView(UnlockMatchRewardWndCfg cfg) { }

	// RVA: 0x278F2A8 Offset: 0x278F2A8 VA: 0x278F2A8
	public void ShowLevelUpReward(List<CommonRewardItemInfo> list, uint newLevel, Action closeAction) { }

	// RVA: 0x278E3A4 Offset: 0x278E3A4 VA: 0x278E3A4
	public bool ShowWeaponPermanentView(RewardWndCfg cfg, bool needSendFinish = false, bool hideDeltaTime = true, bool notShowPermanentInNextWnd = false, bool showFull = false) { }

	// RVA: 0x278F5AC Offset: 0x278F5AC VA: 0x278F5AC
	public UICommonRewardWndController ShowRewardsView(RewardWndCfg cfg, bool inGameOpen = false) { }

	// RVA: 0x2791248 Offset: 0x2791248 VA: 0x2791248
	public List<CommonRewardItemInfo> CreateBeforeOpenBundleList(RewardWndCfg cfg, Dictionary<uint, ItemTagInfo> sourceTags) { }

	// RVA: 0x2791ABC Offset: 0x2791ABC VA: 0x2791ABC
	public bool TrySetGachaStyleAutoOpenRewards(RewardWndCfg cfg, List<ExchangedAward> rewardsBeforeOpen, List<ExchangedAward> rewardsAfterOpen, List<ItemTagInfo> launchTagItems) { }

	// RVA: 0x2792E54 Offset: 0x2792E54 VA: 0x2792E54
	private static int FindMatchingNormalRewardIndex(ExchangedAward sourceReward, List<ExchangedAward> normalActualRewards, bool[] usedNormalActualRewards) { }

	// RVA: 0x2790EA4 Offset: 0x2790EA4 VA: 0x2790EA4
	private UICommonRewardWndController ShowCommonRewardWnd(RewardWndCfg cfg, bool showWeaponPermanent) { }

	// RVA: 0x2793010 Offset: 0x2793010 VA: 0x2793010
	public bool ShowRewardsViewByBigEvent(ExchangeChangeData exchangeChangeData, UICommonRewardWndController.WndStyleEnum wndStyleEnum, Action closeAction, string customTipText = "") { }

	// RVA: 0x2793254 Offset: 0x2793254 VA: 0x2793254
	public void ShowRewardsViewWithRewardList(List<CommonRewardItemInfo> rewardInfoList, UICommonRewardWndController.WndStyleEnum style = 0, ERewardFeatureType featureType = 0, Action closeAction, bool useSkipReward = false, bool invokeCloseActionAfterAllWndClose = false, bool keepRewardListOrder = false) { }

	[IDTag(0)]
	// RVA: 0x27933B0 Offset: 0x27933B0 VA: 0x27933B0
	public bool ShowRewardsViewWithAutoOpenData(ExchangeChangeData exchangeChangeData, UICommonRewardWndController.WndStyleEnum style = 0, ERewardFeatureType featureType = 0, Action closeAction, bool useSkipReward = false, bool protectBPCards = false, bool enableSparkPetRewardEquip = false) { }

	[IDTag(2)]
	// RVA: 0x2793558 Offset: 0x2793558 VA: 0x2793558
	public bool ShowRewardsViewWithAutoOpenData(List<ExchangedAward> exchangedAwardsList, AwardData awardData, UICommonRewardWndController.WndStyleEnum style = 0, ERewardFeatureType featureType = 0, Action closeAction, bool useSkipReward = false) { }

	[IDTag(1)]
	// RVA: 0x27936FC Offset: 0x27936FC VA: 0x27936FC
	public bool ShowRewardsViewWithAutoOpenData(AutoOpenIntegrationData autoOpenIntegrationData, UICommonRewardWndController.WndStyleEnum style = 0, ERewardFeatureType featureType = 0, Action closeAction, bool useSkipReward = false) { }

	// RVA: 0x2793834 Offset: 0x2793834 VA: 0x2793834
	public void ShowRewardsViewWithRewardListOnly(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x2790D48 Offset: 0x2790D48 VA: 0x2790D48
	private void SortRewardItemInfoList(RewardWndCfg cfg) { }

	// RVA: 0x27938F4 Offset: 0x27938F4 VA: 0x27938F4
	private int CompareCommonRewardItemInfo(CommonRewardItemInfo a, CommonRewardItemInfo b) { }

	// RVA: 0x2793ABC Offset: 0x2793ABC VA: 0x2793ABC
	public void SetWeaponPermanentDataForGacha(RewardWndCfg cfg, List<CommonRewardItemInfo> commonRewardItemInfos) { }

	// RVA: 0x27941AC Offset: 0x27941AC VA: 0x27941AC
	public bool CheckPermanentFull(RewardWndCfg cfg) { }

	// RVA: 0x2790058 Offset: 0x2790058 VA: 0x2790058
	private bool ProcessPermanentValue(RewardWndCfg cfg, bool keepPermanentBeforeVal = false) { }

	// RVA: 0x27911E0 Offset: 0x27911E0 VA: 0x27911E0
	private bool HasOtherWndAfterRewardsShow(RewardWndCfg cfg) { }

	// RVA: 0x279439C Offset: 0x279439C VA: 0x279439C
	private int CompareOptionalBundleItemInfo(CommonRewardItemInfo a, CommonRewardItemInfo b) { }

	// RVA: 0x278D3A4 Offset: 0x278D3A4 VA: 0x278D3A4
	private bool CanNotShowRewardWnd(bool inGameOpen = false) { }

	// RVA: 0x2794510 Offset: 0x2794510 VA: 0x2794510
	public bool CanNotShowRewardWndExternal(bool inGameOpen = false) { }

	// RVA: 0x2794574 Offset: 0x2794574 VA: 0x2794574
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18461
{

	// Fields
	public static readonly CommonRewardWndManager.<>c <>9; // 0x0
	public static Action <>9__12_0; // 0x8
	public static Predicate<ExchangedAward> <>9__15_0; // 0x10
	public static Predicate<ExchangedAward> <>9__15_1; // 0x18

	// Methods

	// RVA: 0x279461C Offset: 0x279461C VA: 0x279461C
	private static void .cctor() { }

	// RVA: 0x2794680 Offset: 0x2794680 VA: 0x2794680
	public void .ctor() { }

	// RVA: 0x2794688 Offset: 0x2794688 VA: 0x2794688
	internal void <ShowWeaponPermanentView>b__12_0() { }

	// RVA: 0x27946FC Offset: 0x27946FC VA: 0x27946FC
	internal bool <TrySetGachaStyleAutoOpenRewards>b__15_0(ExchangedAward reward) { }

	// RVA: 0x2794708 Offset: 0x2794708 VA: 0x2794708
	internal bool <TrySetGachaStyleAutoOpenRewards>b__15_1(ExchangedAward reward) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 18462
{

	// Fields
	public UnlockMatchRewardWndCfg cfg; // 0x10
	public CommonRewardWndManager <>4__this; // 0x18

	// Methods

	// RVA: 0x278F2A0 Offset: 0x278F2A0 VA: 0x278F2A0
	public void .ctor() { }

	// RVA: 0x2794714 Offset: 0x2794714 VA: 0x2794714
	internal void <ShowUnlockMatchRewardView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 18463
{

	// Fields
	public RewardWndCfg cfg; // 0x10

	// Methods

	// RVA: 0x2790050 Offset: 0x2790050 VA: 0x2790050
	public void .ctor() { }

	// RVA: 0x2794760 Offset: 0x2794760 VA: 0x2794760
	internal void <ShowWeaponPermanentView>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_1 // TypeDefIndex: 18464
{

	// Fields
	public Action deferredCloseAction; // 0x10

	// Methods

	// RVA: 0x2790E94 Offset: 0x2790E94 VA: 0x2790E94
	public void .ctor() { }

	// RVA: 0x279483C Offset: 0x279483C VA: 0x279483C
	internal void <ShowWeaponPermanentView>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 18465
{

	// Fields
	public RewardWndCfg cfg; // 0x10
	public CommonRewardWndManager <>4__this; // 0x18

	// Methods

	// RVA: 0x2790E9C Offset: 0x2790E9C VA: 0x2790E9C
	public void .ctor() { }

	// RVA: 0x2794860 Offset: 0x2794860 VA: 0x2794860
	internal void <ShowRewardsView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 18466
{

	// Fields
	public uint beforeOpenItemId; // 0x10

	// Methods

	// RVA: 0x2793000 Offset: 0x2793000 VA: 0x2793000
	public void .ctor() { }

	// RVA: 0x279497C Offset: 0x279497C VA: 0x279497C
	internal bool <TrySetGachaStyleAutoOpenRewards>b__2(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 18467
{

	// Fields
	public ExchangedAward sourceOpenedReward; // 0x10

	// Methods

	// RVA: 0x2793008 Offset: 0x2793008 VA: 0x2793008
	public void .ctor() { }

	// RVA: 0x27949A0 Offset: 0x27949A0 VA: 0x27949A0
	internal bool <TrySetGachaStyleAutoOpenRewards>b__3(ItemTagInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 18468
{

	// Fields
	public BaseItemInfo itemInfo; // 0x10

	// Methods

	// RVA: 0x279419C Offset: 0x279419C VA: 0x279419C
	public void .ctor() { }

	// RVA: 0x27949D0 Offset: 0x27949D0 VA: 0x27949D0
	internal bool <SetWeaponPermanentDataForGacha>b__0(CommonRewardItemInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_1 // TypeDefIndex: 18469
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x27941A4 Offset: 0x27941A4 VA: 0x27941A4
	public void .ctor() { }

	// RVA: 0x2794A08 Offset: 0x2794A08 VA: 0x2794A08
	internal bool <SetWeaponPermanentDataForGacha>b__1(CommonRewardItemInfo a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 18470
{

	// Fields
	public UICommonRewardWndController ctrl; // 0x10
	public uint rowId; // 0x18
	public Dictionary<ulong, uint> itemActivityIds; // 0x20
	public Action<uint> selectAction; // 0x28

	// Methods

	// RVA: 0x278D39C Offset: 0x278D39C VA: 0x278D39C
	public void .ctor() { }

	// RVA: 0x2794A38 Offset: 0x2794A38 VA: 0x2794A38
	internal void <ShowOptionalTaskRewardView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 18471
{

	// Fields
	public OptionalRewardWndCfg cfg; // 0x10

	// Methods

	// RVA: 0x278D998 Offset: 0x278D998 VA: 0x278D998
	public void .ctor() { }

	// RVA: 0x2794BEC Offset: 0x2794BEC VA: 0x2794BEC
	internal void <ShowOptionalBundleView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 18472
{

	// Fields
	public HippoCrisisStoreWndCfg cfg; // 0x10

	// Methods

	// RVA: 0x278DE04 Offset: 0x278DE04 VA: 0x278DE04
	public void .ctor() { }

	// RVA: 0x2794C1C Offset: 0x2794C1C VA: 0x2794C1C
	internal void <ShowHippoCrisisStoreView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 18473
{

	// Fields
	public OptionalRewardRankInfoWndCfg cfg; // 0x10
	public CommonRewardWndManager <>4__this; // 0x18

	// Methods

	// RVA: 0x278E39C Offset: 0x278E39C VA: 0x278E39C
	public void .ctor() { }

	// RVA: 0x2794C4C Offset: 0x2794C4C VA: 0x2794C4C
	internal void <ShowLadderRankUpView>b__0() { }
}
