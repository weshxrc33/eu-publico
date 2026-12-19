// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPrime : UIBaseModel // TypeDefIndex: 26803
{

	// Fields
	private CSGetPrimeDescsRes m_PrimeDescRes; // 0x20
	private Dictionary<uint, List<uint>> m_DicLevelToSortedPrivileges; // 0x28
	private Dictionary<uint, List<uint>> m_DicLevelToAllPrivilegeIDs; // 0x30
	private Dictionary<uint, uint> m_DictPrimePriIdToLowestLevel; // 0x38
	private Dictionary<uint, int> m_DicLevelToPoints; // 0x40
	private Dictionary<uint, PrimePrivilegeDesc> m_DicPrivilegeToDescs; // 0x48
	private Dictionary<uint, PrimeCDNDesc> m_DicPrivilegeToCDNDescs; // 0x50
	private Dictionary<uint, PrimeLeaderboardDesc> m_DicLeaderBoardTypeToOpenSettingDescs; // 0x58
	private List<PrimeFestivalDesc> m_FestivalDescs; // 0x60
	private Dictionary<uint, PrimeFestivalAwardDesc> m_DicFestivalToAwardDescs; // 0x68
	private PrimeEventDesc m_CurrentPrimeEventDesc; // 0x70
	private CSGetPrimeAccountInfoRes m_PrimeAccountInfoRes; // 0x78
	private uint m_CurrentSetShareRemainTimes; // 0x80
	private CSGetPrimeFestivalAccountInfoRes m_PrimeFestivalAccountInfoRes; // 0x88
	private bool m_IsPrimeOpen; // 0x90
	private uint m_MaxPrimeLevel; // 0x94
	private List<uint> m_PrimeHiddenListUI; // 0x98
	private PrimeLevelTips m_CurrentShowingLevelTips; // 0xA0
	public bool PrimeLeaderBoardOpen; // 0xA4
	private PrimeFestivalPopupData m_PrimeTodayFestivalInfo; // 0xA8
	private List<PrimePiggyBankDesc> m_PiggyBankDescs; // 0xB0
	private PrimePiggyBankInfo m_PiggyBankCurInfo; // 0xB8
	private PrimePiggyBankInfo m_PiggyBankLastInfo; // 0xC0
	private readonly List<PiggyBankNodeData> m_PiggyBankCurNodes; // 0xC8
	private readonly List<PrimePiggyBankDesc> m_TmpClaimedTierNodes; // 0xD0
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0xD8
	private bool m_PiggyBankInfoDirty; // 0xE0
	private uint m_PiggyBankProgressShownSpend; // 0xE4
	private int m_PiggyBankJarShownTier; // 0xE8
	private bool m_PiggyBankThresholdRedDot; // 0xEC
	private bool m_PrimeLevelNeedRedDot; // 0xED
	private bool m_PiggyBankLastTabRedDotViewd; // 0xEE
	private int m_LastPrimePoints; // 0xF0
	private bool m_NeedShowPrimePointsChange; // 0xF4
	private uint m_LastPrimeLevel; // 0xF8
	private bool m_NeedShowPrimePrimeLevelChange; // 0xFC
	private Dictionary<uint, string> m_DicPrimeCDNNameToUrl; // 0x100
	public static uint PrimeStoreItemMAXPurchaseTimes; // 0x0
	private uint m_SetShareID; // 0x108
	private bool m_DoublePointsActivityTipsExpired; // 0x10C
	private bool m_IsPrimeAccountInfoRequested; // 0x10D
	public const uint PropID_GetPrimeAccountInfo = 2;
	public const uint PropID_PrimeTips = 4;
	public const uint PropID_GetPrimeFestivalAccountInfo = 8;
	public const uint PropID_SetBirthday = 16;
	public const uint PropID_PrimeLevelChange = 32;
	public const uint PropID_PrimeFestivalReceived = 64;
	public const uint PropID_PrimePrivilegeIdListChange = 128;
	public const uint PropID_PiggyBankInfo = 256;
	public const uint PropID_PiggyBankClaim = 512;
	public const uint PropID_PiggyBankSpendChange = 1024;
	public const uint PropID_PiggyBankUnlock = 2048;
	public const uint PropID_PiggyBankNodeUnlock = 8192;
	public const string PRIME_SETSHARE_GROUPINFO_GUIDE = "PrimeSetShareGroupInfoGuide";
	public const int PRIME_SETSHARE_LIMIT_TIMES = 10;
	public const uint PRIME_SETSHARE_CHATITEM_NORMALBANNER_COLOR = 285170597;
	public const uint PRIME_SETSHARE_CHATITEM_COLORBG_COLOR = 285154332;
	public const uint PRIME_SETSHARE_CHATITEM_CORNER_COLOR = 285173188;
	private SortedDictionary<uint, PrimeSetShareActionState> m_SetShareActionState; // 0x110
	[CompilerGenerated]
	private bool <PiggyBankSecondConfirmNoShow>k__BackingField; // 0x118
	public const int PIGGYBANK_JAR_TIER_COUNT = 5;
	private string PRIME_PIGGYBANK_GEM_EXPIRE_TIP_DAILY; // 0x120
	private string PRIME_PIGGYBANK_UNLOCK_TIP_SHOWN_WEEK; // 0x128
	private string PRIME_PIGGYBANK_JAR_OPEN_TIP_SHOWN_MONTH; // 0x130
	private string PRIME_PIGGYBANK_UNLOCK_ANIM_SHOWN_LEVEL; // 0x138
	private const int PIGGYBANK_GEM_EXPIRE_TIP_DAYS = 7;
	private Dictionary<int, string> s_MonthNameLocKeys; // 0x140
	private const string DIAMOND_ICON_SPRITE = "UI_Icon_bigdiamond";
	private const string PRIME_GEMS_BIG_ICON_SPRITE = "UI_Icon_bigDiamondtime01";
	private const string DIAMOND_INLINE_ICON_SPRITE = "UI_Icon_Diamond04";
	private const string MIXED_GEMS_ICON_SPRITE = "UI_Icon_Diamondtime02";
	private string PRIME_REACHTOP; // 0x148
	private string PREVIOUS_PRIME_MONTHLY_RANK; // 0x150
	private string PREVIOUS_PRIME_YEARLY_RANK; // 0x158
	private string PREVIOUS_PRIME_TOTALY_RANK; // 0x160
	private string PRIME_LEVEL; // 0x168
	private string PRIME_HISTORY_MAX_LEVELEL; // 0x170
	private string PRIME_LAST_CHARGE_MONTHID; // 0x178
	private string PRIME_LAST_SHOW_LEVEL_DOWN_MONTHID; // 0x180
	private string PRIME_LAST_SHOW_WILL_LEVEL_DOWN_MONTHID; // 0x188
	private string PRIME_LAST_SHOW_NEED_RECOVER_MONTHID; // 0x190
	private string PRIME_POINTS; // 0x198
	private string PRIME_LAST_POINTS; // 0x1A0
	private string PRIME_DOUBLE_POINTS_ACTIVITY_LAST_SHOW_GEMS; // 0x1A8
	private string PRIME_PIGGYBANK_DEPOSIT_RECEIVED_SHOWN_MONTH; // 0x1B0
	private string PRIME_PIGGYBANK_DEPOSIT_RECEIVED_PENDING_MONTH; // 0x1B8
	private string PRIME_DOUBLE_POINTS_ACTIVITY_LAST_SHOW_EVENT_ID; // 0x1C0
	private string PRIME_DOUBLE_POINTS_ACTIVITY_TIPS_CLICKED; // 0x1C8
	private string PRIME_DOUBLE_POINTS_ACTIVITY_TIPS_CLICKED_EVENT_ID; // 0x1D0
	private string PRIME_INTRODUCTION; // 0x1D8
	private UILabel m_OriginalPrimeLabelInfo; // 0x1E0
	private GameObject m_OriginalPrimeObj; // 0x1E8
	private Nullable<bool> m_InitPrimeOriginalLabelSuccess; // 0x1F0
	private PrimeStoreDesc m_CurrentStoreInfo; // 0x1F8
	private List<PrimeStoreItemDesc> m_CurrentStoreItemInfo; // 0x200
	private List<PrimeStoreItemDesc> m_CurrentStoreGiftItemInfo; // 0x208
	private string PRIMELASTLOGINLEVEL; // 0x210

	// Properties
	public bool IsPrimeAccountInfoRequested { get; }
	public PrimeLevelTips CurrentShowingLevelTips { get; }
	public bool HasGetPrimeDesc { get; }
	public bool HasGetPrimeInfo { get; }
	public bool HasGetPrimeFestivalAccount { get; }
	public bool HasPiggyBankInfo { get; }
	public bool HasPiggyBankCurMonthTab { get; }
	public bool HasPiggyBankLastMonthTab { get; }
	public bool HasPiggyBankTab { get; }
	public bool HasPiggyBankLastMonth { get; }
	public PrimePiggyBankInfo PiggyBankCurInfo { get; }
	public PrimePiggyBankInfo PiggyBankLastInfo { get; }
	public List<PiggyBankNodeData> PiggyBankCurNodes { get; }
	public bool PiggyBankSecondConfirmNoShow { get; set; }
	public PrimeStoreDesc CurrentStoreInfo { get; }
	public List<PrimeStoreItemDesc> CurrentStoreItemInfo { get; }
	public List<PrimeStoreItemDesc> CurrentStoreGiftItemInfo { get; }

	// Methods

	// RVA: 0x4BB0394 Offset: 0x4BB0394 VA: 0x4BB0394
	public bool get_IsPrimeAccountInfoRequested() { }

	// RVA: 0x4BB03EC Offset: 0x4BB03EC VA: 0x4BB03EC
	public PrimeLevelTips get_CurrentShowingLevelTips() { }

	// RVA: 0x4BB0444 Offset: 0x4BB0444 VA: 0x4BB0444
	public bool get_HasGetPrimeDesc() { }

	// RVA: 0x4BB04AC Offset: 0x4BB04AC VA: 0x4BB04AC
	public bool get_HasGetPrimeInfo() { }

	// RVA: 0x4BB050C Offset: 0x4BB050C VA: 0x4BB050C
	public bool get_HasGetPrimeFestivalAccount() { }

	// RVA: 0x4BB0574 Offset: 0x4BB0574 VA: 0x4BB0574 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BB05D4 Offset: 0x4BB05D4 VA: 0x4BB05D4 Slot: 4
	public override void Init() { }

	// RVA: 0x4BB0638 Offset: 0x4BB0638 VA: 0x4BB0638 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BB0920 Offset: 0x4BB0920 VA: 0x4BB0920
	public void ProcessPrimeDescs(CSGetPrimeDescsRes desc) { }

	// RVA: 0x4BB131C Offset: 0x4BB131C VA: 0x4BB131C
	private Dictionary<uint, List<uint>> ConvertPrimeLevelsToDictionary(List<PrimeLevelDesc> listprime_level) { }

	// RVA: 0x4BB39F4 Offset: 0x4BB39F4 VA: 0x4BB39F4
	private void AddPrivilege(List<KeyValuePair<uint, uint>> privileges, PrimePrivilege privilege, uint value) { }

	// RVA: 0x4BB3158 Offset: 0x4BB3158 VA: 0x4BB3158
	private void ConvertPrimeCDNToDictionary(ClientPrimeSettingDesc desc) { }

	// RVA: 0x4BB1950 Offset: 0x4BB1950 VA: 0x4BB1950
	private void InitLevelToAllPriIDList(List<PrimeLevelDesc> listprime_level) { }

	// RVA: 0x4BB2958 Offset: 0x4BB2958 VA: 0x4BB2958
	private void InitPrimePriIdToLowestLevelDict(List<PrimeLevelDesc> listprime_level) { }

	// RVA: 0x4BB3B5C Offset: 0x4BB3B5C VA: 0x4BB3B5C
	private void RefreshLowestLevelPrimePriInfo(uint level, uint primePri, bool show) { }

	// RVA: 0x4BB3C74 Offset: 0x4BB3C74 VA: 0x4BB3C74
	public uint GetSpecificPrimePriLowestLevel(PrimePrivilege privilege) { }

	// RVA: 0x4BB3D38 Offset: 0x4BB3D38 VA: 0x4BB3D38
	public void RequestPrimeAccountInfo(HttpManager.EHttpChannel channel = 0, bool checkFestivalReward = true) { }

	// RVA: 0x4BB3F48 Offset: 0x4BB3F48 VA: 0x4BB3F48
	public void RequestPrimeFestivalAccountInfo() { }

	// RVA: 0x4BB4148 Offset: 0x4BB4148 VA: 0x4BB4148
	public void RequestSetBirthday(uint month, uint day) { }

	// RVA: 0x4BB4388 Offset: 0x4BB4388 VA: 0x4BB4388
	private void RefreshPrivilegeIdList() { }

	// RVA: 0x4BB48A0 Offset: 0x4BB48A0 VA: 0x4BB48A0
	public void RefreshPrimeHiddenListAfterEquipAvatarFrame(uint equipAvatarFrameID, bool isPrime) { }

	// RVA: 0x4BB4DD0 Offset: 0x4BB4DD0 VA: 0x4BB4DD0
	private void ForceEquipPrimeAvatarFrame() { }

	// RVA: 0x4BB50F8 Offset: 0x4BB50F8 VA: 0x4BB50F8
	public void RequestUpdatePrimePrivilegeSetting() { }

	// RVA: 0x4BB53D8 Offset: 0x4BB53D8 VA: 0x4BB53D8
	public void RequestOfferSetShare(ulong shareeAccountID) { }

	// RVA: 0x4BB5D24 Offset: 0x4BB5D24 VA: 0x4BB5D24
	public uint GetSetShareID() { }

	// RVA: 0x4BB5D84 Offset: 0x4BB5D84 VA: 0x4BB5D84
	public bool GetSetShareActionState(uint setShareID) { }

	// RVA: 0x4BB5E80 Offset: 0x4BB5E80 VA: 0x4BB5E80
	public void ChangeSetShareActionState(uint setShareID, bool state = false, ulong actionAccountID = 0) { }

	// RVA: 0x4BB6060 Offset: 0x4BB6060 VA: 0x4BB6060
	public void RequestAcceptOfferSetShare(ulong sharerAccountID, uint setShareID) { }

	// RVA: 0x4BB6224 Offset: 0x4BB6224 VA: 0x4BB6224
	public void RequestApplySetShare(ulong sharerAccountID) { }

	// RVA: 0x4BB5B6C Offset: 0x4BB5B6C VA: 0x4BB5B6C
	public void RequestApprovalApplySetShare(ulong shareeAccountID, uint setShareID) { }

	// RVA: 0x4BB69B4 Offset: 0x4BB69B4 VA: 0x4BB69B4
	public void RequestTakeOffSetShare(int source) { }

	// RVA: 0x4BB6BB8 Offset: 0x4BB6BB8 VA: 0x4BB6BB8
	public ulong GetSetShareActionTimeStamp(uint setShareID) { }

	// RVA: 0x4BB6CA0 Offset: 0x4BB6CA0 VA: 0x4BB6CA0
	public void SendSetShareFakeChatMessage(ulong shareeAccountID, ulong sharerAccountID, EPrimeSetShareState state, uint setShareID) { }

	// RVA: 0x4BB71BC Offset: 0x4BB71BC VA: 0x4BB71BC
	public void UpdateAccountInfo(PrimePointsChangeNtf ntf) { }

	// RVA: 0x4BB8420 Offset: 0x4BB8420 VA: 0x4BB8420
	public void UpdateTodayFestival(PrimeFestivalAward festivals, bool isImmediateReward = false) { }

	// RVA: 0x4BB8748 Offset: 0x4BB8748 VA: 0x4BB8748
	public bool get_HasPiggyBankInfo() { }

	// RVA: 0x4BB87C0 Offset: 0x4BB87C0 VA: 0x4BB87C0
	private bool HasPiggyBankDescForMonth(uint tMonth) { }

	// RVA: 0x4BB88C0 Offset: 0x4BB88C0 VA: 0x4BB88C0
	private uint GetPiggyBankCurTabTMonth() { }

	// RVA: 0x4BB8A74 Offset: 0x4BB8A74 VA: 0x4BB8A74
	private uint GetPiggyBankLastTabTMonth() { }

	// RVA: 0x4BB8B38 Offset: 0x4BB8B38 VA: 0x4BB8B38
	public bool get_HasPiggyBankCurMonthTab() { }

	// RVA: 0x4BB8B9C Offset: 0x4BB8B9C VA: 0x4BB8B9C
	public bool get_HasPiggyBankLastMonthTab() { }

	// RVA: 0x4BB8CE4 Offset: 0x4BB8CE4 VA: 0x4BB8CE4
	public bool get_HasPiggyBankTab() { }

	// RVA: 0x4BB8C5C Offset: 0x4BB8C5C VA: 0x4BB8C5C
	public bool get_HasPiggyBankLastMonth() { }

	// RVA: 0x4BB8D9C Offset: 0x4BB8D9C VA: 0x4BB8D9C
	public PrimePiggyBankInfo get_PiggyBankCurInfo() { }

	// RVA: 0x4BB8DFC Offset: 0x4BB8DFC VA: 0x4BB8DFC
	public PrimePiggyBankInfo get_PiggyBankLastInfo() { }

	// RVA: 0x4BB8E54 Offset: 0x4BB8E54 VA: 0x4BB8E54
	public List<PiggyBankNodeData> get_PiggyBankCurNodes() { }

	[CompilerGenerated]
	// RVA: 0x4BB8EB4 Offset: 0x4BB8EB4 VA: 0x4BB8EB4
	public bool get_PiggyBankSecondConfirmNoShow() { }

	[CompilerGenerated]
	// RVA: 0x4BB8EBC Offset: 0x4BB8EBC VA: 0x4BB8EBC
	public void set_PiggyBankSecondConfirmNoShow(bool value) { }

	// RVA: 0x4BB8EC4 Offset: 0x4BB8EC4 VA: 0x4BB8EC4
	public int GetPiggyBankCurAllReward() { }

	// RVA: 0x4BB8FA4 Offset: 0x4BB8FA4 VA: 0x4BB8FA4
	public bool IsPiggyBankCurFull() { }

	// RVA: 0x4BB9034 Offset: 0x4BB9034 VA: 0x4BB9034
	public int GetPiggyBankCurClaimedTier() { }

	// RVA: 0x4BB9118 Offset: 0x4BB9118 VA: 0x4BB9118
	public int GetPiggyBankClaimedTier(PrimePiggyBankInfo info) { }

	// RVA: 0x4BB944C Offset: 0x4BB944C VA: 0x4BB944C
	public bool HasPiggyBankClaimableNode() { }

	// RVA: 0x4BB9530 Offset: 0x4BB9530 VA: 0x4BB9530
	public PiggyBankNodeData GetPiggyBankFirstLockedByLevelNode() { }

	// RVA: 0x4BB9630 Offset: 0x4BB9630 VA: 0x4BB9630
	public bool IsPiggyBankLastUnlocked() { }

	// RVA: 0x4BB96B0 Offset: 0x4BB96B0 VA: 0x4BB96B0
	public bool IsPiggyBankLastExpired() { }

	// RVA: 0x4BB9730 Offset: 0x4BB9730 VA: 0x4BB9730
	public bool IsPiggyBankLastPendingClaim() { }

	// RVA: 0x4BB97A8 Offset: 0x4BB97A8 VA: 0x4BB97A8
	public bool HasUnclaimedPrimeGemsLast() { }

	// RVA: 0x4BB9874 Offset: 0x4BB9874 VA: 0x4BB9874
	public bool IsGemCostFullyCoveredByPrimeGems(uint gemCost) { }

	// RVA: 0x4BB995C Offset: 0x4BB995C VA: 0x4BB995C
	public bool HasWalletPrimeGems() { }

	// RVA: 0x4BB9A14 Offset: 0x4BB9A14 VA: 0x4BB9A14
	public bool ShouldShowPiggyBankGemExpireTip() { }

	// RVA: 0x4BB9C60 Offset: 0x4BB9C60 VA: 0x4BB9C60
	public bool ShouldShowPiggyBankUnlockTip() { }

	// RVA: 0x4BB9F18 Offset: 0x4BB9F18 VA: 0x4BB9F18
	public bool ShouldShowPiggyBankJarOpenTip() { }

	// RVA: 0x4BBA0AC Offset: 0x4BBA0AC VA: 0x4BBA0AC
	public string GetPiggyBankGemExpireTipText() { }

	// RVA: 0x4BBA41C Offset: 0x4BBA41C VA: 0x4BBA41C
	private int GetPrimeGemsDaysLeft() { }

	// RVA: 0x4BBA544 Offset: 0x4BBA544 VA: 0x4BBA544
	public string GetPiggyBankUnlockTipText() { }

	// RVA: 0x4BBA718 Offset: 0x4BBA718 VA: 0x4BBA718
	public string GetPiggyBankJarOpenTipText() { }

	// RVA: 0x4BBA7BC Offset: 0x4BBA7BC VA: 0x4BBA7BC
	public void MarkPiggyBankGemExpireTipShown() { }

	// RVA: 0x4BBA870 Offset: 0x4BBA870 VA: 0x4BBA870
	public void MarkPiggyBankUnlockTipShown() { }

	// RVA: 0x4BBA994 Offset: 0x4BBA994 VA: 0x4BBA994
	public void MarkPiggyBankJarOpenTipShown() { }

	// RVA: 0x4BBAB10 Offset: 0x4BBAB10 VA: 0x4BBAB10
	public HashSet<uint> GetPiggyBankLevelUnlockedNodeIds() { }

	// RVA: 0x4BBAEA8 Offset: 0x4BBAEA8 VA: 0x4BBAEA8
	public void MarkPiggyBankUnlockAnimShown() { }

	// RVA: 0x4BB9B84 Offset: 0x4BB9B84 VA: 0x4BB9B84
	private string GetPiggyBankGemExpireTipDailyKey() { }

	// RVA: 0x4BB9D9C Offset: 0x4BB9D9C VA: 0x4BB9D9C
	private int GetCurrentWeekId() { }

	// RVA: 0x4BBB03C Offset: 0x4BBB03C VA: 0x4BBB03C
	public string GetMonthNameLoc(int month) { }

	// RVA: 0x4BBB148 Offset: 0x4BBB148 VA: 0x4BBB148
	private static uint Yyyymm2TMonth(uint yyyymm) { }

	// RVA: 0x4BBB1B4 Offset: 0x4BBB1B4 VA: 0x4BBB1B4
	private static int TMonthToMonth(uint tMonth) { }

	// RVA: 0x4BBB228 Offset: 0x4BBB228 VA: 0x4BBB228
	public string GetMonthNameLocByTMonth(uint tMonth) { }

	// RVA: 0x4BBB340 Offset: 0x4BBB340 VA: 0x4BBB340
	public string GetNextMonthNameLocByTMonth(uint tMonth) { }

	// RVA: 0x4BBB470 Offset: 0x4BBB470 VA: 0x4BBB470
	public string GetPrevMonthNameLocByTime(long unixSeconds) { }

	// RVA: 0x4BBB57C Offset: 0x4BBB57C VA: 0x4BBB57C
	public string FormatExpireTime(long expireUnixSeconds) { }

	// RVA: 0x4BBB664 Offset: 0x4BBB664 VA: 0x4BBB664
	public bool IsBRregion() { }

	// RVA: 0x4BBB71C Offset: 0x4BBB71C VA: 0x4BBB71C
	public ResourceID GetDiamondIconRes() { }

	// RVA: 0x4BBB830 Offset: 0x4BBB830 VA: 0x4BBB830
	public ResourceID GetPrimeGemsBigIconRes() { }

	// RVA: 0x4BBB93C Offset: 0x4BBB93C VA: 0x4BBB93C
	public ResourceID GetDiamondInlineIconRes() { }

	// RVA: 0x4BBBA50 Offset: 0x4BBBA50 VA: 0x4BBBA50
	public string GetDiamondIconSpriteName() { }

	// RVA: 0x4BBBAD0 Offset: 0x4BBBAD0 VA: 0x4BBBAD0
	public string GetPrimeGemsBigIconSpriteName() { }

	// RVA: 0x4BBBB50 Offset: 0x4BBBB50 VA: 0x4BBBB50
	public string GetMixedGemsIconSpriteName() { }

	// RVA: 0x4BBBBD0 Offset: 0x4BBBBD0 VA: 0x4BBBBD0
	public string GetPiggyBankCurMonthLabel() { }

	// RVA: 0x4BBBC7C Offset: 0x4BBBC7C VA: 0x4BBBC7C
	public string GetPiggyBankNextMonthLabel() { }

	// RVA: 0x4BBA674 Offset: 0x4BBA674 VA: 0x4BBA674
	public string GetPiggyBankLastMonthLabel() { }

	// RVA: 0x4BBBD28 Offset: 0x4BBBD28 VA: 0x4BBBD28
	public int GetPiggyBankLastExpireDaysLeft() { }

	// RVA: 0x4BBBE40 Offset: 0x4BBBE40 VA: 0x4BBBE40
	public string GetPiggyBankLastExpireText() { }

	// RVA: 0x4BBBEEC Offset: 0x4BBBEEC VA: 0x4BBBEEC
	public bool NeedShowPiggyBankDepositReceived() { }

	// RVA: 0x4BBC230 Offset: 0x4BBC230 VA: 0x4BBC230
	public void MarkPiggyBankDepositReceivedShown() { }

	// RVA: 0x4BBC494 Offset: 0x4BBC494 VA: 0x4BBC494
	public void TryPopPiggyBankDepositReceivedOnLastMonthPage() { }

	// RVA: 0x4BBC114 Offset: 0x4BBC114 VA: 0x4BBC114
	private int GetCachedPiggyBankDepositReceivedShownMonth() { }

	// RVA: 0x4BBC5C0 Offset: 0x4BBC5C0 VA: 0x4BBC5C0
	private void SetCachedPiggyBankDepositReceivedPendingMonth(int month) { }

	// RVA: 0x4BBBFF8 Offset: 0x4BBBFF8 VA: 0x4BBBFF8
	private int GetCachedPiggyBankDepositReceivedPendingMonth() { }

	// RVA: 0x4BBC378 Offset: 0x4BBC378 VA: 0x4BBC378
	private void ClearCachedPiggyBankDepositReceivedPendingMonth() { }

	// RVA: 0x4BB7EB8 Offset: 0x4BB7EB8 VA: 0x4BB7EB8
	private void ApplyPiggyBankUnlockInfo(PrimePiggyBankUnlockInfo info) { }

	// RVA: 0x4BB3800 Offset: 0x4BB3800 VA: 0x4BB3800
	private void ProcessPiggyBankDescs(CSGetPrimeDescsRes desc) { }

	// RVA: 0x4BBC828 Offset: 0x4BBC828 VA: 0x4BBC828
	private void BuildPiggyBankCurNodes() { }

	// RVA: 0x4BBCBA4 Offset: 0x4BBCBA4 VA: 0x4BBCBA4
	private void RefreshPiggyBankCurNodeStates() { }

	// RVA: 0x4BB8154 Offset: 0x4BB8154 VA: 0x4BB8154
	private void RefreshPiggyBankCurNodesOnLevelChange(uint oldLevel) { }

	// RVA: 0x4BBCDC8 Offset: 0x4BBCDC8 VA: 0x4BBCDC8
	private bool PiggyBankReceivedContains(uint[] receivedIds, uint id) { }

	// RVA: 0x4BBCE78 Offset: 0x4BBCE78 VA: 0x4BBCE78
	private PiggyBankNodeData FindPiggyBankNode(int index) { }

	// RVA: 0x4BBCF80 Offset: 0x4BBCF80 VA: 0x4BBCF80
	public void RequestClaimPiggyBank(int nodeIndex) { }

	// RVA: 0x4BBD220 Offset: 0x4BBD220 VA: 0x4BBD220
	public bool IsPiggyBankInfoDirty() { }

	// RVA: 0x4BBD280 Offset: 0x4BBD280 VA: 0x4BBD280
	public bool IsPiggyBankMonthStale() { }

	// RVA: 0x4BB8974 Offset: 0x4BB8974 VA: 0x4BB8974
	private static uint GetCurrentPiggyBankTMonth() { }

	// RVA: 0x4BBD388 Offset: 0x4BBD388 VA: 0x4BBD388
	public void RequestPiggyBankInfo() { }

	// RVA: 0x4BBD574 Offset: 0x4BBD574 VA: 0x4BBD574
	public void OnGemsSpent(int spentGems) { }

	// RVA: 0x4BBD658 Offset: 0x4BBD658 VA: 0x4BBD658
	private bool CrossedPiggyBankThreshold(uint before, uint after) { }

	// RVA: 0x4BBD760 Offset: 0x4BBD760 VA: 0x4BBD760
	private void RefreshLobbyPrimeTips() { }

	// RVA: 0x4BBC6F0 Offset: 0x4BBC6F0 VA: 0x4BBC6F0
	private void RefreshPiggyBankTips() { }

	// RVA: 0x4BBD810 Offset: 0x4BBD810 VA: 0x4BBD810
	private int GetPiggyBankClaimableCount() { }

	// RVA: 0x4BBD8EC Offset: 0x4BBD8EC VA: 0x4BBD8EC
	public void MarkPiggyBankLastTabViewed() { }

	// RVA: 0x4BBD9A4 Offset: 0x4BBD9A4 VA: 0x4BBD9A4
	private void ClearPiggyBankThresholdRedDot() { }

	// RVA: 0x4BBDA20 Offset: 0x4BBDA20 VA: 0x4BBDA20
	public uint GetPiggyBankProgressShownSpend() { }

	// RVA: 0x4BBDA80 Offset: 0x4BBDA80 VA: 0x4BBDA80
	public void SetPiggyBankProgressShownSpend(uint spend) { }

	// RVA: 0x4BBDAE8 Offset: 0x4BBDAE8 VA: 0x4BBDAE8
	public int GetPiggyBankJarShownTier() { }

	// RVA: 0x4BBDB48 Offset: 0x4BBDB48 VA: 0x4BBDB48
	public void SetPiggyBankJarShownTier(int tier) { }

	// RVA: 0x4BBDBB0 Offset: 0x4BBDBB0 VA: 0x4BBDBB0
	public string GetPrimeIconSpriteName(int level) { }

	// RVA: 0x4BBDDEC Offset: 0x4BBDDEC VA: 0x4BBDDEC
	public bool GetMemberInfoHasPrivilege(GroupMemberInfo info, PrimePrivilege privilege) { }

	// RVA: 0x4BBDEBC Offset: 0x4BBDEBC VA: 0x4BBDEBC
	public static void GetMemberDisplayClothesAndAvatar(GroupMemberInfo member, out uint[] clothes, out uint avatarID) { }

	// RVA: 0x4BBDF98 Offset: 0x4BBDF98 VA: 0x4BBDF98
	public static bool IsSameClothAndAvatarAsMember(GroupMemberInfo myInfo, GroupMemberInfo target) { }

	// RVA: 0x4BBE264 Offset: 0x4BBE264 VA: 0x4BBE264
	public EPrimeSetShareState CalcSetShareState(GroupMemberInfo myInfo, GroupMemberInfo target) { }

	// RVA: 0x4BBE508 Offset: 0x4BBE508 VA: 0x4BBE508
	public bool CheckPrimeOpen() { }

	// RVA: 0x4BBE560 Offset: 0x4BBE560 VA: 0x4BBE560
	public PrimeState GetPrimeState() { }

	// RVA: 0x4BBE5E4 Offset: 0x4BBE5E4 VA: 0x4BBE5E4
	public ResourceID GetPrimeAvatarFrame() { }

	// RVA: 0x4BBE70C Offset: 0x4BBE70C VA: 0x4BBE70C
	public ResourceID GetPrimeCollectioSprite(PrimePrivilege privilege, uint playerPrimeLevel = 0) { }

	// RVA: 0x4BBE8A8 Offset: 0x4BBE8A8 VA: 0x4BBE8A8
	public bool IsPrime() { }

	// RVA: 0x4BBE9AC Offset: 0x4BBE9AC VA: 0x4BBE9AC
	public bool IsLevelDownPrime() { }

	// RVA: 0x4BBAE38 Offset: 0x4BBAE38 VA: 0x4BBAE38
	public uint GetCurrentPrimeLevel() { }

	// RVA: 0x4BBEA80 Offset: 0x4BBEA80 VA: 0x4BBEA80
	public uint GetLastPrimeLevel() { }

	// RVA: 0x4BBEAE0 Offset: 0x4BBEAE0 VA: 0x4BBEAE0
	public bool NeedShowPrimePrimeLevelChange() { }

	// RVA: 0x4BBEB40 Offset: 0x4BBEB40 VA: 0x4BBEB40
	public void ResetNeedShowPrimeLevelChangeFlag() { }

	// RVA: 0x4BBEBA0 Offset: 0x4BBEBA0 VA: 0x4BBEBA0
	public int GetCurrentPrimePoints() { }

	// RVA: 0x4BBEC10 Offset: 0x4BBEC10 VA: 0x4BBEC10
	public int GetLastPrimePoints() { }

	// RVA: 0x4BBEC68 Offset: 0x4BBEC68 VA: 0x4BBEC68
	public bool NeedShowPrimePointsChange() { }

	// RVA: 0x4BBECC8 Offset: 0x4BBECC8 VA: 0x4BBECC8
	public void ResetNeedShowPrimePointsChangeFlag() { }

	// RVA: 0x4BBEF00 Offset: 0x4BBEF00 VA: 0x4BBEF00
	public uint GetHistoryMaxPrimelevel() { }

	// RVA: 0x4BB6B60 Offset: 0x4BB6B60 VA: 0x4BB6B60
	public uint GetSetShareShareeRemainTimes() { }

	// RVA: 0x4BBEF70 Offset: 0x4BBEF70 VA: 0x4BBEF70
	public void UpdateSetShareRemainTimes(uint remainTimes) { }

	// RVA: 0x4BBEFD0 Offset: 0x4BBEFD0 VA: 0x4BBEFD0
	public uint GetPrimeMaxLevel() { }

	// RVA: 0x4BBF028 Offset: 0x4BBF028 VA: 0x4BBF028
	public List<uint> GetPrivilegesHiddenList() { }

	// RVA: 0x4BBF104 Offset: 0x4BBF104 VA: 0x4BBF104
	public void SyncHiddenList() { }

	// RVA: 0x4BBF16C Offset: 0x4BBF16C VA: 0x4BBF16C
	public List<uint> GetPrivilegesHiddenListUI() { }

	// RVA: 0x4BBF1C4 Offset: 0x4BBF1C4 VA: 0x4BBF1C4
	public bool IsPrivilegeHiddenDirty() { }

	// RVA: 0x4BBF2DC Offset: 0x4BBF2DC VA: 0x4BBF2DC
	public int GetLevelNeedPoints(uint level) { }

	// RVA: 0x4BBF3CC Offset: 0x4BBF3CC VA: 0x4BBF3CC
	public List<uint> GetSortedPrivilegesByLevel(uint level) { }

	// RVA: 0x4BB4784 Offset: 0x4BB4784 VA: 0x4BB4784
	public List<uint> GetAllSortedPrivilegesByLevel(uint level) { }

	// RVA: 0x4BBF518 Offset: 0x4BBF518 VA: 0x4BBF518
	public PrimePrivilegeDesc GetPrivilegeDesc(uint privilegeId) { }

	// RVA: 0x4BBF5D4 Offset: 0x4BBF5D4 VA: 0x4BBF5D4
	public PrimeCDNDesc GetPrivilegeCDNDesc(uint privilegeId) { }

	// RVA: 0x4BBF690 Offset: 0x4BBF690 VA: 0x4BBF690
	public List<uint> GetSortedIntroductionPrivilegeIds() { }

	// RVA: 0x4BBFC5C Offset: 0x4BBFC5C VA: 0x4BBFC5C
	public uint GetPrimeLeaderBoardPointsLimit(uint leaderBoardType) { }

	// RVA: 0x4BBFD40 Offset: 0x4BBFD40 VA: 0x4BBFD40
	public uint GetPrimeFriendLeaderBoardPointsLimit(uint leaderBoardType) { }

	// RVA: 0x4BB4F5C Offset: 0x4BB4F5C VA: 0x4BB4F5C
	public bool HasPrimePrivilege(PrimePrivilege primePrivilege) { }

	// RVA: 0x4BB7488 Offset: 0x4BB7488 VA: 0x4BB7488
	public bool CheckMyPrimePriShowState(PrimePrivilege pri, bool useCache = false) { }

	// RVA: 0x4BBFF54 Offset: 0x4BBFF54 VA: 0x4BBFF54
	public string GetPrimeCDNUrl(PrimeCDNKey key) { }

	// RVA: 0x4BC0018 Offset: 0x4BC0018 VA: 0x4BC0018
	public uint GetPrimeTodayBestMonthlyRank() { }

	// RVA: 0x4BC0210 Offset: 0x4BC0210 VA: 0x4BC0210
	public void SetPrimeTodayBestMonthlyRank(uint rank) { }

	// RVA: 0x4BC03F8 Offset: 0x4BC03F8 VA: 0x4BC03F8
	public uint GetLastPrimeRank(UIPrimeLeaderBoardController.TimeFilter timeFilter) { }

	// RVA: 0x4BC0710 Offset: 0x4BC0710 VA: 0x4BC0710
	public void SetLastPrimeRank(UIPrimeLeaderBoardController.TimeFilter timeFilter, uint rank) { }

	// RVA: 0x4BC0624 Offset: 0x4BC0624 VA: 0x4BC0624
	private string GetPrimeRankKey(UIPrimeLeaderBoardController.TimeFilter timeFilter) { }

	// RVA: 0x4BB775C Offset: 0x4BB775C VA: 0x4BB775C
	public void CheckNeedShowPrimeTips() { }

	// RVA: 0x4BC1308 Offset: 0x4BC1308 VA: 0x4BC1308
	public bool CheckInWillLeveDown() { }

	// RVA: 0x4BC14BC Offset: 0x4BC14BC VA: 0x4BC14BC
	public bool CurrentPrimeLevelChanged() { }

	// RVA: 0x4BC1528 Offset: 0x4BC1528 VA: 0x4BC1528
	public bool CheckNeedNavToDoublePointsActivityTab() { }

	// RVA: 0x4BC0C8C Offset: 0x4BC0C8C VA: 0x4BC0C8C
	public void SetCachedPrimeHistoryMaxLevel(uint level) { }

	// RVA: 0x4BC104C Offset: 0x4BC104C VA: 0x4BC104C
	public void SetCachedPrimeLevel(uint level) { }

	// RVA: 0x4BBED2C Offset: 0x4BBED2C VA: 0x4BBED2C
	public void SetCachedPrimeLastPoints() { }

	// RVA: 0x4BC0B24 Offset: 0x4BC0B24 VA: 0x4BC0B24
	public void UpdateCachedLastChargeMonthId() { }

	// RVA: 0x4BC163C Offset: 0x4BC163C VA: 0x4BC163C
	public void UpdateCachedLastShowLevelDownMonthId() { }

	// RVA: 0x4BC17DC Offset: 0x4BC17DC VA: 0x4BC17DC
	public void UpdateCachedLastShowWillLevelDownMonthId() { }

	// RVA: 0x4BC117C Offset: 0x4BC117C VA: 0x4BC117C
	public void UpdateCachedPrimePoints() { }

	// RVA: 0x4BC197C Offset: 0x4BC197C VA: 0x4BC197C
	public void UpdateCachedPrimeEventGems() { }

	// RVA: 0x4BC1BD8 Offset: 0x4BC1BD8 VA: 0x4BC1BD8
	public int GetCachedPrimeEventGems() { }

	// RVA: 0x4BC1DF0 Offset: 0x4BC1DF0 VA: 0x4BC1DF0
	public int GetCachedPrimeEventPoints() { }

	// RVA: 0x4BC1EB8 Offset: 0x4BC1EB8 VA: 0x4BC1EB8
	public bool HasPrimeEventGemsChanged() { }

	// RVA: 0x4BC1F48 Offset: 0x4BC1F48 VA: 0x4BC1F48
	private bool GetHasShowedIntroductionInPlayerPrefs() { }

	// RVA: 0x4BC206C Offset: 0x4BC206C VA: 0x4BC206C
	private bool GetHasShowedIntroductionInBackend() { }

	// RVA: 0x4BC0AB0 Offset: 0x4BC0AB0 VA: 0x4BC0AB0
	public bool GetHasShowedIntroduction() { }

	// RVA: 0x4BC211C Offset: 0x4BC211C VA: 0x4BC211C
	public void SyncPrimeIntroductionShownStateToBackendIfNeeded() { }

	// RVA: 0x4BC2230 Offset: 0x4BC2230 VA: 0x4BC2230
	public void SetHasShowedIntroduction() { }

	// RVA: 0x4BC0940 Offset: 0x4BC0940 VA: 0x4BC0940
	public int GetMonthIdByDateTime(DateTime dt) { }

	// RVA: 0x4BC0DBC Offset: 0x4BC0DBC VA: 0x4BC0DBC
	public double GetDaysToNextMonthFirst4AM(DateTime dt) { }

	// RVA: 0x4BC23C8 Offset: 0x4BC23C8 VA: 0x4BC23C8
	public int GetNotChargeInterval() { }

	// RVA: 0x4BC24FC Offset: 0x4BC24FC VA: 0x4BC24FC
	public PrimeFestivalPopupData GetPrimeUnPopupFestivalInfo() { }

	// RVA: 0x4BC2554 Offset: 0x4BC2554 VA: 0x4BC2554
	public void SetTodayFestivalClaimed() { }

	// RVA: 0x4BC25B4 Offset: 0x4BC25B4 VA: 0x4BC25B4
	public List<PrimeFestivalDesc> GetPrimeFestivalDesc() { }

	// RVA: 0x4BC2614 Offset: 0x4BC2614 VA: 0x4BC2614
	public PrimeFestivalDesc GetPrimeFestivalDescByFestivalId(uint festivalId) { }

	// RVA: 0x4BC2740 Offset: 0x4BC2740 VA: 0x4BC2740
	public List<BaseItemInfo> GetFestivalAwardByFestivalId(uint festivalId) { }

	// RVA: 0x4BC2AA4 Offset: 0x4BC2AA4 VA: 0x4BC2AA4
	public bool GetReceivedByFestivalId(uint festivalId) { }

	// RVA: 0x4BC2C68 Offset: 0x4BC2C68 VA: 0x4BC2C68
	public bool HasSetBirthday() { }

	// RVA: 0x4BC2CF0 Offset: 0x4BC2CF0 VA: 0x4BC2CF0
	public uint GetMyBirthdayMonth() { }

	// RVA: 0x4BC2D68 Offset: 0x4BC2D68 VA: 0x4BC2D68
	public uint GetMyBirthdayDay() { }

	// RVA: 0x4BC2DE0 Offset: 0x4BC2DE0 VA: 0x4BC2DE0
	private void InitOriginalPrimeLabelState() { }

	[IDTag(1)]
	// RVA: 0x4BC30EC Offset: 0x4BC30EC VA: 0x4BC30EC
	public void InitOriginalPrimeLableShowState(UILabel label, PrimePrivilegeDetail primeDetail, bool defaultShow = true) { }

	[IDTag(3)]
	// RVA: 0x4BC357C Offset: 0x4BC357C VA: 0x4BC357C
	public void InitOriginalPrimeLableShowState(UILabel label, PrimePrivilegeDetail primeDetail, bool defaultShow = true) { }

	[IDTag(2)]
	// RVA: 0x4BC3720 Offset: 0x4BC3720 VA: 0x4BC3720
	public void InitOriginalPrimeLableShowState(UILabel label, BadgeInfoInGame primeDetail, bool defaultShow = true) { }

	[IDTag(5)]
	// RVA: 0x4BC3860 Offset: 0x4BC3860 VA: 0x4BC3860
	public void InitOriginalPrimeLableShowState(UILabel label, List<uint> primeIDList, bool defaultShow = true) { }

	[IDTag(4)]
	// RVA: 0x4BC39E4 Offset: 0x4BC39E4 VA: 0x4BC39E4
	public void InitOriginalPrimeLableShowState(UILabel label) { }

	[IDTag(0)]
	// RVA: 0x4BC32A0 Offset: 0x4BC32A0 VA: 0x4BC32A0
	public void InitOriginalPrimeLableShowState(UILabel label, bool isPrime) { }

	[IDTag(0)]
	// RVA: 0x4BC317C Offset: 0x4BC317C VA: 0x4BC317C
	public bool CheckPlayerShowPrimeNamePri(PrimePrivilegeDetail detail) { }

	[IDTag(3)]
	// RVA: 0x4BC360C Offset: 0x4BC360C VA: 0x4BC360C
	public bool CheckPlayerShowPrimeNamePri(PrimePrivilegeDetail detail) { }

	[IDTag(2)]
	// RVA: 0x4BC37B0 Offset: 0x4BC37B0 VA: 0x4BC37B0
	public bool CheckPlayerShowPrimeNamePri(BadgeInfoInGame detail) { }

	[IDTag(1)]
	// RVA: 0x4BC38F8 Offset: 0x4BC38F8 VA: 0x4BC38F8
	public bool CheckPlayerShowPrimeNamePri(List<uint> primeIDList) { }

	// RVA: 0x4BC3A64 Offset: 0x4BC3A64 VA: 0x4BC3A64
	public PrimeStoreDesc get_CurrentStoreInfo() { }

	// RVA: 0x4BC3AC4 Offset: 0x4BC3AC4 VA: 0x4BC3AC4
	public List<PrimeStoreItemDesc> get_CurrentStoreItemInfo() { }

	// RVA: 0x4BC3B24 Offset: 0x4BC3B24 VA: 0x4BC3B24
	public List<PrimeStoreItemDesc> get_CurrentStoreGiftItemInfo() { }

	// RVA: 0x4BC3B84 Offset: 0x4BC3B84 VA: 0x4BC3B84
	public void ProcessPrimeStoreInfo(CSGetPrimeStoreRes primeStoreInfo) { }

	// RVA: 0x4BC3C1C Offset: 0x4BC3C1C VA: 0x4BC3C1C
	public bool CheckNeedReReqForPrimeShop() { }

	// RVA: 0x4BC3CA0 Offset: 0x4BC3CA0 VA: 0x4BC3CA0
	public PrimeStoreItemDesc GetPrimeStoreDescByCommodityId(uint uniqueId) { }

	// RVA: 0x4BC3E58 Offset: 0x4BC3E58 VA: 0x4BC3E58
	public PrimeStoreItemDesc GetGiftStoreDescByCommodityId(uint uniqueId) { }

	// RVA: 0x4BC4010 Offset: 0x4BC4010 VA: 0x4BC4010
	public bool CheckShowStorePrimeTab() { }

	// RVA: 0x4BC40C0 Offset: 0x4BC40C0 VA: 0x4BC40C0
	public bool CheckShowGiftStorePrimeTab() { }

	// RVA: 0x4BC4170 Offset: 0x4BC4170 VA: 0x4BC4170
	public GiftItem GetGiftItemByPrimeStoreItemDecs(PrimeStoreItemDesc itemDesc) { }

	// RVA: 0x4BC427C Offset: 0x4BC427C VA: 0x4BC427C
	public bool CheckCurrentGachaIsInPrimeState(ClientChestType clientChestDesc) { }

	// RVA: 0x4BC4380 Offset: 0x4BC4380 VA: 0x4BC4380
	public bool CheckCurrentDrawShopIsInPrimeState(UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x4BBFE24 Offset: 0x4BBFE24 VA: 0x4BBFE24
	private int GetLastLoginPlayerPrefsPlayerPrimeLevelID() { }

	// RVA: 0x4BB7620 Offset: 0x4BB7620 VA: 0x4BB7620
	private void SetLoginPlayerPrefsUtilPriState() { }

	// RVA: 0x4BB6764 Offset: 0x4BB6764 VA: 0x4BB6764
	public bool GetSetShareGroupInfoGuideShowState() { }

	// RVA: 0x4BB688C Offset: 0x4BB688C VA: 0x4BB688C
	public void SetGuideSetShareGroupInfo() { }

	// RVA: 0x4BB2F44 Offset: 0x4BB2F44 VA: 0x4BB2F44
	public PrimeEventDesc RefreshCurrentPrimeEventDesc() { }

	// RVA: 0x4BC1B78 Offset: 0x4BC1B78 VA: 0x4BC1B78
	private bool CheckCurrentPrimeEventDescValid() { }

	// RVA: 0x4BC44C8 Offset: 0x4BC44C8 VA: 0x4BC44C8
	public bool CheckCurrentPrimeAccountInfoResValid() { }

	// RVA: 0x4BC0F5C Offset: 0x4BC0F5C VA: 0x4BC0F5C
	public bool CheckDoublePointsActivityOpen() { }

	// RVA: 0x4BC4528 Offset: 0x4BC4528 VA: 0x4BC4528
	public long GetDoublePointsActivityEndTime() { }

	// RVA: 0x4BC45D8 Offset: 0x4BC45D8 VA: 0x4BC45D8
	public bool CheckDoublePointsActivityTipsClicked() { }

	// RVA: 0x4BC47B0 Offset: 0x4BC47B0 VA: 0x4BC47B0
	public void SetDoublePointsActivityTipsClicked() { }

	// RVA: 0x4BC4938 Offset: 0x4BC4938 VA: 0x4BC4938
	public bool CheckDoublePointsActivityContainerFull() { }

	// RVA: 0x4BC4A08 Offset: 0x4BC4A08 VA: 0x4BC4A08
	public bool CheckDoublePointsActivityContainerCachedFull() { }

	// RVA: 0x4BC4AD8 Offset: 0x4BC4AD8 VA: 0x4BC4AD8
	public int GetEarnedPointsCount() { }

	// RVA: 0x4BC4BA4 Offset: 0x4BC4BA4 VA: 0x4BC4BA4
	public int GetMaxEarnedPointsCount() { }

	// RVA: 0x4BC4C58 Offset: 0x4BC4C58 VA: 0x4BC4C58
	public bool CheckDoublePointsActivityTipsExpired() { }

	// RVA: 0x4BC4CB0 Offset: 0x4BC4CB0 VA: 0x4BC4CB0
	public void SetDoublePointsActivityTipsExpired() { }

	// RVA: 0x4BC4D0C Offset: 0x4BC4D0C VA: 0x4BC4D0C
	public uint GetDoublePointsActivityEventRate() { }

	// RVA: 0x4BC4DB4 Offset: 0x4BC4DB4 VA: 0x4BC4DB4
	public void TestPrimeDoublePointsActivity(int start = 0, int end = 500) { }

	// RVA: 0x4BC511C Offset: 0x4BC511C VA: 0x4BC511C
	public void .ctor() { }

	// RVA: 0x4BC5A50 Offset: 0x4BC5A50 VA: 0x4BC5A50
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x4BC5AA0 Offset: 0x4BC5AA0 VA: 0x4BC5AA0
	private void <RequestPrimeAccountInfo>b__79_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BC5DE0 Offset: 0x4BC5DE0 VA: 0x4BC5DE0
	private void <RequestPrimeFestivalAccountInfo>b__80_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BC5EC4 Offset: 0x4BC5EC4 VA: 0x4BC5EC4
	private void <RequestUpdatePrimePrivilegeSetting>b__85_1(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4BC6114 Offset: 0x4BC6114 VA: 0x4BC6114
	private void <RequestPiggyBankInfo>b__196_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BC62E8 Offset: 0x4BC62E8 VA: 0x4BC62E8
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4BC62F0 Offset: 0x4BC62F0 VA: 0x4BC62F0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26798
{

	// Fields
	public static readonly UIModelPrime.<>c <>9; // 0x0
	public static Comparison<KeyValuePair<uint, uint>> <>9__72_0; // 0x8
	public static Converter<KeyValuePair<uint, uint>, uint> <>9__72_1; // 0x10
	public static Converter<uint, EPrime.PrivilegeID> <>9__85_0; // 0x18
	public static Converter<EPrime.PrivilegeID, uint> <>9__85_2; // 0x20
	public static Comparison<PrimePiggyBankDesc> <>9__126_0; // 0x28
	public static Comparison<PiggyBankNodeData> <>9__187_0; // 0x30
	public static Comparison<PrimePrivilegeDesc> <>9__240_0; // 0x38

	// Methods

	// RVA: 0x4BDB648 Offset: 0x4BDB648 VA: 0x4BDB648
	private static void .cctor() { }

	// RVA: 0x4BDB6AC Offset: 0x4BDB6AC VA: 0x4BDB6AC
	public void .ctor() { }

	// RVA: 0x4BDB6B4 Offset: 0x4BDB6B4 VA: 0x4BDB6B4
	internal int <ConvertPrimeLevelsToDictionary>b__72_0(KeyValuePair<uint, uint> x, KeyValuePair<uint, uint> y) { }

	// RVA: 0x4BDB71C Offset: 0x4BDB71C VA: 0x4BDB71C
	internal uint <ConvertPrimeLevelsToDictionary>b__72_1(KeyValuePair<uint, uint> p) { }

	// RVA: 0x4BDB75C Offset: 0x4BDB75C VA: 0x4BDB75C
	internal EPrime.PrivilegeID <RequestUpdatePrimePrivilegeSetting>b__85_0(uint id) { }

	// RVA: 0x4BDB764 Offset: 0x4BDB764 VA: 0x4BDB764
	internal uint <RequestUpdatePrimePrivilegeSetting>b__85_2(EPrime.PrivilegeID id) { }

	// RVA: 0x4BDB76C Offset: 0x4BDB76C VA: 0x4BDB76C
	internal int <GetPiggyBankClaimedTier>b__126_0(PrimePiggyBankDesc a, PrimePiggyBankDesc b) { }

	// RVA: 0x4BDB798 Offset: 0x4BDB798 VA: 0x4BDB798
	internal int <BuildPiggyBankCurNodes>b__187_0(PiggyBankNodeData a, PiggyBankNodeData b) { }

	// RVA: 0x4BDB7C4 Offset: 0x4BDB7C4 VA: 0x4BDB7C4
	internal int <GetSortedIntroductionPrivilegeIds>b__240_0(PrimePrivilegeDesc x, PrimePrivilegeDesc y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass192_0 // TypeDefIndex: 26799
{

	// Fields
	public UIModelPrime <>4__this; // 0x10
	public string cmd; // 0x18
	public int rewardDiamond; // 0x20

	// Methods

	// RVA: 0x4BDB7F0 Offset: 0x4BDB7F0 VA: 0x4BDB7F0
	public void .ctor() { }

	// RVA: 0x4BDB7F8 Offset: 0x4BDB7F8 VA: 0x4BDB7F8
	internal void <RequestClaimPiggyBank>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass296_0 // TypeDefIndex: 26800
{

	// Fields
	public uint festivalId; // 0x10

	// Methods

	// RVA: 0x4BDB9B8 Offset: 0x4BDB9B8 VA: 0x4BDB9B8
	public void .ctor() { }

	// RVA: 0x4BDB9C0 Offset: 0x4BDB9C0 VA: 0x4BDB9C0
	internal bool <GetPrimeFestivalDescByFestivalId>b__0(PrimeFestivalDesc festival) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 26801
{

	// Fields
	public UIModelPrime <>4__this; // 0x10
	public uint month; // 0x18
	public uint day; // 0x1C

	// Methods

	// RVA: 0x4BDB9E4 Offset: 0x4BDB9E4 VA: 0x4BDB9E4
	public void .ctor() { }

	// RVA: 0x4BDB9EC Offset: 0x4BDB9EC VA: 0x4BDB9EC
	internal void <RequestSetBirthday>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass86_0 // TypeDefIndex: 26802
{

	// Fields
	public ulong shareeAccountID; // 0x10

	// Methods

	// RVA: 0x4BDBAF8 Offset: 0x4BDBAF8 VA: 0x4BDBAF8
	public void .ctor() { }

	// RVA: 0x4BDBB00 Offset: 0x4BDBB00 VA: 0x4BDBB00
	internal bool <RequestOfferSetShare>b__0(GroupMemberInfo memberInfo) { }
}
