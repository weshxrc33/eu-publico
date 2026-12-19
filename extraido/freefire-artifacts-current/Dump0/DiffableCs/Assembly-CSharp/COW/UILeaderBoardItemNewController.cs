// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILeaderBoardItemNewController : UIEasyListItemController // TypeDefIndex: 22455
{

	// Fields
	private UILeaderBoardItemNewController.RankFormat m_RankFormat; // 0xC8
	private uint m_MaxSize; // 0xCC
	private UILeaderBoardItemNewController.DisplayType m_DisplayType; // 0xD0
	private UILeaderBoardItemNewView m_View; // 0xD8
	private LeaderBoardInfo m_info; // 0xE0
	private WishListLeaderboardItem m_WishListRankingInfo; // 0xE8
	private UIBaseProfileInfoController m_BaseProfileUI; // 0xF0
	private UITeamBaseProfileController m_TeamBaseProfileUI; // 0xF8
	private UIStandardItemMiniController m_WishListRankingItemCtrl; // 0x100
	private UIWidget m_ProfileWidget; // 0x108
	private int m_BGWidth; // 0x110
	private ulong m_AccountID; // 0x118
	private bool m_IsSelf; // 0x120
	private int m_LockRank; // 0x124
	private UILeaderBoardItemNewController.TabType m_TabType; // 0x128
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0x130
	private UIModelLadderMatch m_ModelLadderMatch; // 0x138
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x140
	private UIModelClanWarV2 m_ModelClanWar; // 0x148
	private UIModelClan m_ModelClan; // 0x150
	private UIModelWishList m_ModelWishList; // 0x158
	private UILeaderBoardTitleCommonController m_TitleCommonCtrl; // 0x160
	private bool m_RankPositionFixed; // 0x168
	private Vector3 m_GotoModeWithIconTrans; // 0x16C
	private Vector3 m_GotoModeWithNoIconTrans; // 0x178
	private int m_LeaderBoardType; // 0x184
	private int m_currentReqProp; // 0x188
	private Dictionary<uint, GameObject> m_RankCupIcon; // 0x190
	private Dictionary<uint, string> m_RankBG; // 0x198
	private bool m_CanSelect; // 0x1A0
	private bool m_SelfInLeaderBoard; // 0x1A1
	private bool m_IsPrimeNotInLeaderBoard; // 0x1A2

	// Properties
	public UILeaderBoardItemNewController.TabType CurrentTabType { get; }

	// Methods

	// RVA: 0x3AD500C Offset: 0x3AD500C VA: 0x3AD500C
	public void SetCurrentReqProp(int currentReqProp) { }

	// RVA: 0x3AD5074 Offset: 0x3AD5074 VA: 0x3AD5074
	public UILeaderBoardItemNewController.TabType get_CurrentTabType() { }

	// RVA: 0x3AD50D4 Offset: 0x3AD50D4 VA: 0x3AD50D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AD5180 Offset: 0x3AD5180 VA: 0x3AD5180 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AD5930 Offset: 0x3AD5930 VA: 0x3AD5930
	private void InitWishJumpButton() { }

	// RVA: 0x3AD5E74 Offset: 0x3AD5E74 VA: 0x3AD5E74
	private void OnWishJumpButtonClick() { }

	// RVA: 0x3AD5FBC Offset: 0x3AD5FBC VA: 0x3AD5FBC
	public void SetClosedViewData(LeaderBoardInfo info) { }

	// RVA: 0x3ADAB4C Offset: 0x3ADAB4C VA: 0x3ADAB4C
	public void SetLeaderBoardType(int leaderBoardType) { }

	// RVA: 0x3ADABB4 Offset: 0x3ADABB4 VA: 0x3ADABB4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3AD5A5C Offset: 0x3AD5A5C VA: 0x3AD5A5C
	public void HideAllUIs() { }

	// RVA: 0x3ADBD98 Offset: 0x3ADBD98 VA: 0x3ADBD98
	public void SetMyselTabType(uint tabType) { }

	// RVA: 0x3ADBE00 Offset: 0x3ADBE00 VA: 0x3ADBE00
	private void SetIconView(int lockRank) { }

	// RVA: 0x3ADC144 Offset: 0x3ADC144 VA: 0x3ADC144
	private void LockBtnOnClick() { }

	// RVA: 0x3ADA460 Offset: 0x3ADA460 VA: 0x3ADA460
	public void SetLockContainnerView(bool forceShow = false) { }

	// RVA: 0x3ADC2A4 Offset: 0x3ADC2A4 VA: 0x3ADC2A4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3ADC578 Offset: 0x3ADC578 VA: 0x3ADC578 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x3ADD2C4 Offset: 0x3ADD2C4 VA: 0x3ADD2C4 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3ADCA78 Offset: 0x3ADCA78 VA: 0x3ADCA78
	private Vector2 GetProfileHalfSize(Transform baseProfileTopLeft, float w, float h) { }

	// RVA: 0x3ADCC04 Offset: 0x3ADCC04 VA: 0x3ADCC04
	private Vector3 GetProfileCenterPos(Transform baseProfileTopLeft, Vector2 baseProfileHalfSize, float w, float h) { }

	// RVA: 0x3ADCE04 Offset: 0x3ADCE04 VA: 0x3ADCE04
	private bool IsInProfileRange(Vector3 centerPos, Vector2 size) { }

	// RVA: 0x3ADD344 Offset: 0x3ADD344 VA: 0x3ADD344
	public void HideBriefBoxBtn() { }

	// RVA: 0x3ADD464 Offset: 0x3ADD464 VA: 0x3ADD464
	public void HideBG() { }

	// RVA: 0x3ADD4E4 Offset: 0x3ADD4E4 VA: 0x3ADD4E4
	public void SetIsSelf(bool isSelf) { }

	// RVA: 0x3AD6208 Offset: 0x3AD6208 VA: 0x3AD6208
	private void SetClosedRankUI() { }

	// RVA: 0x3ADB340 Offset: 0x3ADB340 VA: 0x3ADB340
	public void SetRankUI() { }

	// RVA: 0x3ADAF64 Offset: 0x3ADAF64 VA: 0x3ADAF64
	private void SetWishListRanking(WishListLeaderboardItem info) { }

	// RVA: 0x3ADD734 Offset: 0x3ADD734 VA: 0x3ADD734
	private void SetWishListRankingRankUI() { }

	// RVA: 0x3ADDABC Offset: 0x3ADDABC VA: 0x3ADDABC
	private void SetWishListRankingState() { }

	// RVA: 0x3ADD54C Offset: 0x3ADD54C VA: 0x3ADD54C
	private int GetEasylistMaxCount() { }

	// RVA: 0x3AD6338 Offset: 0x3AD6338 VA: 0x3AD6338
	private void SetPersonKills() { }

	// RVA: 0x3AD64A4 Offset: 0x3AD64A4 VA: 0x3AD64A4
	private void SetPersonWins() { }

	// RVA: 0x3AD6610 Offset: 0x3AD6610 VA: 0x3AD6610
	private void SetPersonKD() { }

	// RVA: 0x3AD67CC Offset: 0x3AD67CC VA: 0x3AD67CC
	private void SetCSPersonKills() { }

	// RVA: 0x3AD6948 Offset: 0x3AD6948 VA: 0x3AD6948
	private void SetCSPersonWins() { }

	// RVA: 0x3AD6AC4 Offset: 0x3AD6AC4 VA: 0x3AD6AC4
	private void SetCSPersonKD() { }

	// RVA: 0x3AD6C84 Offset: 0x3AD6C84 VA: 0x3AD6C84
	private void SetPersonBadges() { }

	// RVA: 0x3AD8734 Offset: 0x3AD8734 VA: 0x3AD8734
	private void SetGuildActivityRank() { }

	// RVA: 0x3AD8978 Offset: 0x3AD8978 VA: 0x3AD8978
	private void SetGuildActivityRankGlobal() { }

	// RVA: 0x3AD91AC Offset: 0x3AD91AC VA: 0x3AD91AC
	private void SetGuildWarInfoIndividual() { }

	// RVA: 0x3AD8C74 Offset: 0x3AD8C74 VA: 0x3AD8C74
	private void SetGuildWarInfoGuild() { }

	// RVA: 0x3AD70D0 Offset: 0x3AD70D0 VA: 0x3AD70D0
	private void SetGuildRegionHonor() { }

	// RVA: 0x3AD72C0 Offset: 0x3AD72C0 VA: 0x3AD72C0
	private void SetGuildRegionHonorTotal() { }

	// RVA: 0x3AD74B0 Offset: 0x3AD74B0 VA: 0x3AD74B0
	private void SetGuildGlobalHonor() { }

	// RVA: 0x3ADE0C0 Offset: 0x3ADE0C0 VA: 0x3ADE0C0
	private string TryGetGuildScoreFromInfo() { }

	// RVA: 0x3AD9278 Offset: 0x3AD9278 VA: 0x3AD9278
	private void SetHCRank() { }

	// RVA: 0x3AD93E0 Offset: 0x3AD93E0 VA: 0x3AD93E0
	private void SetHCWorth() { }

	// RVA: 0x3AD9548 Offset: 0x3AD9548 VA: 0x3AD9548
	private void SetHCProfit() { }

	// RVA: 0x3ADE264 Offset: 0x3ADE264 VA: 0x3ADE264
	private void SetSelfGoto(bool withIcon) { }

	// RVA: 0x3ADE3E4 Offset: 0x3ADE3E4 VA: 0x3ADE3E4
	public void SetGoToPrimeBtnShow(bool show) { }

	// RVA: 0x3ADDD0C Offset: 0x3ADDD0C VA: 0x3ADDD0C
	private void SetPersonBaseProfile(Transform attachPoint) { }

	// RVA: 0x3ADE488 Offset: 0x3ADE488 VA: 0x3ADE488
	private void SetAnonymousProfile(Transform attachPoint) { }

	// RVA: 0x3ADDF3C Offset: 0x3ADDF3C VA: 0x3ADDF3C
	private void SetGuildLogo(UISprite logoSprite, UINetworkTexture logoCDN) { }

	[IDTag(0)]
	// RVA: 0x3ADE68C Offset: 0x3ADE68C VA: 0x3ADE68C
	private void SetGuildLogoByInfo(UISprite logoSprite, UINetworkTexture logoCDN, ClanInfo info) { }

	[IDTag(1)]
	// RVA: 0x3ADE960 Offset: 0x3ADE960 VA: 0x3ADE960
	private void SetGuildLogoByInfo(UISprite logoSprite, UINetworkTexture logoCDN, LeaderBoardInfo info) { }

	// RVA: 0x3AD7A5C Offset: 0x3AD7A5C VA: 0x3AD7A5C
	private void SetPVEPassTime() { }

	// RVA: 0x3AD7760 Offset: 0x3AD7760 VA: 0x3AD7760
	private void SetPVEDamage() { }

	// RVA: 0x3AD7E00 Offset: 0x3AD7E00 VA: 0x3AD7E00
	private void SetPVEPassedLevel() { }

	// RVA: 0x3AD814C Offset: 0x3AD814C VA: 0x3AD814C
	private void SetPVETotalScore() { }

	// RVA: 0x3AD8438 Offset: 0x3AD8438 VA: 0x3AD8438
	private void SetPVEHighestScore() { }

	// RVA: 0x3AD9F08 Offset: 0x3AD9F08 VA: 0x3AD9F08
	public void SetPrimePointsMonthly(bool isFromPrimeLeaderboard = false) { }

	// RVA: 0x3AD96B0 Offset: 0x3AD96B0 VA: 0x3AD96B0
	public void SetPrimePointsYearly(bool isFromPrimeLeaderboard = false) { }

	// RVA: 0x3AD9ADC Offset: 0x3AD9ADC VA: 0x3AD9ADC
	public void SetPrimePointsTotally(bool isFromPrimeLeaderboard = false) { }

	// RVA: 0x3ADEC34 Offset: 0x3ADEC34 VA: 0x3ADEC34
	public uint GetLeaderBoardRank() { }

	// RVA: 0x3ADECC4 Offset: 0x3ADECC4 VA: 0x3ADECC4
	private void SetTeamBaseProfile(Transform attachPoint) { }

	// RVA: 0x3ADEEDC Offset: 0x3ADEEDC VA: 0x3ADEEDC
	public void SetRankFormat(UILeaderBoardItemNewController.RankFormat format, uint maxSize) { }

	// RVA: 0x3ADEF58 Offset: 0x3ADEF58 VA: 0x3ADEF58
	public void SetDisplayType(UILeaderBoardItemNewController.DisplayType displayType) { }

	// RVA: 0x3ADEFC0 Offset: 0x3ADEFC0 VA: 0x3ADEFC0
	public void SetItemSelect(bool flag) { }

	// RVA: 0x3ADF028 Offset: 0x3ADF028 VA: 0x3ADF028
	public void SetBGInfo(int bgWidth) { }

	// RVA: 0x3ADF090 Offset: 0x3ADF090 VA: 0x3ADF090
	private void OnClanInfoActivenessClicked() { }

	// RVA: 0x3ADF2B0 Offset: 0x3ADF2B0 VA: 0x3ADF2B0
	private void OnClanInfoClicked() { }

	// RVA: 0x3ADF428 Offset: 0x3ADF428 VA: 0x3ADF428
	private void OnClickGotoMode() { }

	// RVA: 0x3ADF9BC Offset: 0x3ADF9BC VA: 0x3ADF9BC
	private void OnClickPrimeGotoBtn() { }

	// RVA: 0x3ADFA7C Offset: 0x3ADFA7C VA: 0x3ADFA7C
	private void OnScrollToSelfBtnClick() { }

	// RVA: 0x3ADB990 Offset: 0x3ADB990 VA: 0x3ADB990
	public void SetSelfLocationBtnShow() { }

	// RVA: 0x3ADFD58 Offset: 0x3ADFD58 VA: 0x3ADFD58
	public int GetSelfIndex() { }

	// RVA: 0x3ADFDD4 Offset: 0x3ADFDD4 VA: 0x3ADFDD4
	public void CheckBelowStartScore() { }

	// RVA: 0x3ADA334 Offset: 0x3ADA334 VA: 0x3ADA334
	private void FixRankPosition(bool target) { }

	// RVA: 0x3ADCF7C Offset: 0x3ADCF7C VA: 0x3ADCF7C
	private EventLogger.BriefBoxClickData GetBriefBoxClickData(ulong accountId) { }

	// RVA: 0x3ADFFE4 Offset: 0x3ADFFE4 VA: 0x3ADFFE4
	public void .ctor() { }

	// RVA: 0x3AE0138 Offset: 0x3AE0138 VA: 0x3AE0138
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AE0140 Offset: 0x3AE0140 VA: 0x3AE0140
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3AE0148 Offset: 0x3AE0148 VA: 0x3AE0148
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x3AE0150 Offset: 0x3AE0150 VA: 0x3AE0150
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DisplayType // TypeDefIndex: 22452
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardItemNewController.DisplayType PersonKills = 0;
	public const UILeaderBoardItemNewController.DisplayType PersonWins = 1;
	public const UILeaderBoardItemNewController.DisplayType PersonKD = 2;
	public const UILeaderBoardItemNewController.DisplayType PersonBagdges = 3;
	public const UILeaderBoardItemNewController.DisplayType GuildRegionHonor = 4;
	public const UILeaderBoardItemNewController.DisplayType GuildRegionHonorTotal = 5;
	public const UILeaderBoardItemNewController.DisplayType GuildGlobalHonor = 6;
	public const UILeaderBoardItemNewController.DisplayType CSPersonKills = 7;
	public const UILeaderBoardItemNewController.DisplayType CSPersonWins = 8;
	public const UILeaderBoardItemNewController.DisplayType CSPersonKD = 9;
	public const UILeaderBoardItemNewController.DisplayType PVEDamage = 10;
	public const UILeaderBoardItemNewController.DisplayType PVEPassTime = 11;
	public const UILeaderBoardItemNewController.DisplayType PVEInfiniteData = 12;
	public const UILeaderBoardItemNewController.DisplayType PVETotalScore = 13;
	public const UILeaderBoardItemNewController.DisplayType PVEHighestScore = 14;
	public const UILeaderBoardItemNewController.DisplayType GuildActivityRank = 15;
	public const UILeaderBoardItemNewController.DisplayType GuildActivityRankGlobal = 16;
	public const UILeaderBoardItemNewController.DisplayType GuildWarGuild = 17;
	public const UILeaderBoardItemNewController.DisplayType GuildWarIndividual = 18;
	public const UILeaderBoardItemNewController.DisplayType GuildWarChampionshipGuild = 19;
	public const UILeaderBoardItemNewController.DisplayType HCRank = 20;
	public const UILeaderBoardItemNewController.DisplayType HCWorth = 21;
	public const UILeaderBoardItemNewController.DisplayType HCProfit = 22;
	public const UILeaderBoardItemNewController.DisplayType PrimeMonthly = 23;
	public const UILeaderBoardItemNewController.DisplayType PrimeYearly = 24;
	public const UILeaderBoardItemNewController.DisplayType PrimeTotally = 25;
	public const UILeaderBoardItemNewController.DisplayType WishListRanking = 26;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TabType // TypeDefIndex: 22453
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardItemNewController.TabType BRRank = 0;
	public const UILeaderBoardItemNewController.TabType CSRank = 1;
	public const UILeaderBoardItemNewController.TabType Other = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RankFormat // TypeDefIndex: 22454
{

	// Fields
	public int value__; // 0x0
	public const UILeaderBoardItemNewController.RankFormat Normal = 0;
	public const UILeaderBoardItemNewController.RankFormat TopPercent = 1;
}
