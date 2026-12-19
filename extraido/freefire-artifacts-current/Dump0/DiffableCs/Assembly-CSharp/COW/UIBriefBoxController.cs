// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBriefBoxController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19900
{

	// Fields
	private UIModelProfile m_Model; // 0xF0
	private UIModelClan m_ModelClan; // 0xF8
	private UIModelGroup m_ModelGroup; // 0x100
	private UIModelProfileCustom m_ModelCustom; // 0x108
	private UIModelPrime m_ModelPrime; // 0x110
	private UIBriefBoxView m_View; // 0x118
	private LayoutTable m_Table; // 0x120
	private BaseTableItem m_ProfileContainerItem; // 0x128
	private float m_DefaultWidth; // 0x130
	private UIBaseProfileInfoController m_Control; // 0x138
	private GameObject m_EliteVFX; // 0x140
	private List<CommonPopMenuData> m_MenuDatas; // 0x148
	private List<CommonPopMenuData> m_SideDatas; // 0x150
	private Vector3 m_CheckWindowLeftOrRightPos; // 0x158
	private Vector3 m_WindowPos; // 0x164
	private BaseProfileInfo m_BaseProfileInfo; // 0x170
	private AccountBriefInfo m_Data; // 0x178
	private UIClickMask m_ClickMask; // 0x180
	private bool m_HasRequestData; // 0x188
	private bool m_HasRequestClan; // 0x189
	private ClanInfo m_ClanInfo; // 0x190
	private bool m_ShowSwitchButton; // 0x198
	private uint m_BriefBoxIndex; // 0x19C
	private EventLogger.BriefBoxClickData m_ClickData; // 0x1A0
	private UISprite m_BGBorder; // 0x1A8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x1B0
	private UIBriefBoxInteractionItemController m_BanDeleteFriendItemCtrl; // 0x1B8
	private List<GameObject> m_HistoryStarList; // 0x1C0
	private List<GameObject> m_HistoryBlackStarList; // 0x1C8
	private TweenPosition m_TweenPos; // 0x1D0
	private TweenScale m_TweenScale; // 0x1D8
	private Vector3 m_FromPos; // 0x1E0
	private UICommonSocialHighlightController m_SocialHighlightCtrl; // 0x1F0
	private UILeaderBoardTitleSingleController m_LeaderBoardTitleSingleCtrl; // 0x1F8
	private UISparkpetProfileTagController m_SparkPetProfileTagCtrl; // 0x200
	private UIHonorChallengeTitleController m_HonorChallengeTitleCtrl; // 0x208
	private UIModelLadderMatch m_ModelLadderBR; // 0x210
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x218
	private UIModelMatch m_ModelMatch; // 0x220
	private bool m_IsFirstGetPlayerBriefInfo; // 0x228
	private List<UIBriefBoxInteractionItemController> m_InteractionCtrls; // 0x230
	private List<UIBriefBoxSideItemController> m_SideItemCtrls; // 0x238
	private UIBRRankIconController m_BRRankIconController; // 0x240
	private UICSRankIconController m_CSRankIconController; // 0x248
	private UICSPeakTournamentRankIconController m_CSPeakTRankIconController; // 0x250
	private UILadderMatchSeasonCertificationMedalController m_SeasonCertificationMedalCtrl; // 0x258
	private UIProfileCustomCellGridController m_LeftGridCtrl; // 0x260
	private readonly uint MAX_100K_LIKE_NUM; // 0x268
	private readonly uint MAX_100M_LIKE_NUM; // 0x26C
	private Vector3 m_ToogleGroupTitlePosPrime; // 0x270
	private Vector3 m_ToogleGroupTitlePosNormal; // 0x27C
	private bool m_HasCreatedClanBriefBox; // 0x288
	private bool m_IsPendingDestory; // 0x289
	private bool m_IsBriefInfoReady; // 0x28A
	private bool m_IsCustomProfileReady; // 0x28B
	private bool m_IsLobbySocialBriefBoxVisible; // 0x28C
	private Action m_OnCloseAction; // 0x290
	private bool m_IsInGame; // 0x298
	private const float m_OverBoundAdjustOffset = 20;
	private string m_PrimeProfileBtnBg; // 0x2A0
	private UIHeroicMarkHistoryItemCtrl[] m_HistoryMarkCells; // 0x2A8
	private Vector3[] m_HistoryMarkScales; // 0x2B0
	private float m_HistoryMarkWidth; // 0x2B8
	private GameObject m_CacheHeroicBREffect; // 0x2C0
	private GameObject m_CacheHeroicCSEffect; // 0x2C8
	private const float SeasonCertOffsetX = -5;
	private UIModelOptionalDownload m_ModelDownload; // 0x2D0
	private UINewDownloadInfoController m_DownloadCtrl; // 0x2D8
	private float m_NextCheckTime; // 0x2E0

	// Properties
	public uint BriefBoxIndex { get; }

	// Methods

	// RVA: 0x2E163F0 Offset: 0x2E163F0 VA: 0x2E163F0
	public uint get_BriefBoxIndex() { }

	// RVA: 0x2E16450 Offset: 0x2E16450 VA: 0x2E16450
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E164FC Offset: 0x2E164FC VA: 0x2E164FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E17B14 Offset: 0x2E17B14 VA: 0x2E17B14 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E17EB4 Offset: 0x2E17EB4 VA: 0x2E17EB4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E180CC Offset: 0x2E180CC VA: 0x2E180CC
	public void AddMaskRegion(UiDetailtipsAddMaskContext ctx) { }

	// RVA: 0x2E18144 Offset: 0x2E18144 VA: 0x2E18144
	public void DelMaskRegion(UiDetailtipsDelMaskContext ctx) { }

	// RVA: 0x2E181BC Offset: 0x2E181BC VA: 0x2E181BC Slot: 39
	public override void Show() { }

	// RVA: 0x2E18250 Offset: 0x2E18250 VA: 0x2E18250
	public void ShowNoClearData() { }

	// RVA: 0x2E182DC Offset: 0x2E182DC VA: 0x2E182DC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2E17D64 Offset: 0x2E17D64 VA: 0x2E17D64
	private void NotifyLobbySocialBriefBoxVisible(bool visible) { }

	// RVA: 0x2E17F2C Offset: 0x2E17F2C VA: 0x2E17F2C
	private void Clear() { }

	// RVA: 0x2E18368 Offset: 0x2E18368 VA: 0x2E18368
	public void UpdateMenuData(List<CommonPopMenuData> list, BaseProfileInfo profileInfo, Vector3 checkWindowLeftOrRightPos, string region = "", Vector3 windowPos, bool showSwitchButton = true, Action OnCloseAction, EventLogger.BriefBoxClickData clickData) { }

	// RVA: 0x2E186CC Offset: 0x2E186CC VA: 0x2E186CC
	private void RefreshSideData() { }

	// RVA: 0x2E18B4C Offset: 0x2E18B4C VA: 0x2E18B4C
	private void UpdateMenuDataInternal(List<CommonPopMenuData> list, BaseProfileInfo profileInfo, Vector3 WindowPos) { }

	// RVA: 0x2E1C4E8 Offset: 0x2E1C4E8 VA: 0x2E1C4E8
	private void RefreshContainer(float width) { }

	// RVA: 0x2E1CC18 Offset: 0x2E1CC18 VA: 0x2E1CC18
	private void RefreshContainerByWindowPos(float width) { }

	// RVA: 0x2E1D200 Offset: 0x2E1D200 VA: 0x2E1D200
	private void AddMask() { }

	// RVA: 0x2E1D618 Offset: 0x2E1D618 VA: 0x2E1D618
	private UIWidget GetPhotoWallBtnMaskRegion() { }

	// RVA: 0x2E1D788 Offset: 0x2E1D788 VA: 0x2E1D788
	private int GetMaskExpandWidth(UIWidget widget) { }

	// RVA: 0x2E1D04C Offset: 0x2E1D04C VA: 0x2E1D04C
	private void ExpandMaskToIncludeSideBtns() { }

	// RVA: 0x2E1893C Offset: 0x2E1893C VA: 0x2E1893C
	private void RequestData() { }

	// RVA: 0x2E1A18C Offset: 0x2E1A18C VA: 0x2E1A18C
	private void RefreshItem() { }

	// RVA: 0x2E1D898 Offset: 0x2E1D898 VA: 0x2E1D898
	private void FilterMenuDataForBannedState() { }

	// RVA: 0x2E19814 Offset: 0x2E19814 VA: 0x2E19814
	private float RefreshProfile() { }

	// RVA: 0x2E1E468 Offset: 0x2E1E468 VA: 0x2E1E468
	private void RefreshSimulatorIcon() { }

	// RVA: 0x2E1E50C Offset: 0x2E1E50C VA: 0x2E1E50C
	private void OnSimulatorIconClick() { }

	// RVA: 0x2E19C30 Offset: 0x2E19C30 VA: 0x2E19C30
	private void RefreshHonorContainer() { }

	// RVA: 0x2E1F290 Offset: 0x2E1F290 VA: 0x2E1F290
	private void RefreshHonorItemVisibility(bool hasHonorChallengeTitle) { }

	// RVA: 0x2E1EF88 Offset: 0x2E1EF88 VA: 0x2E1EF88
	private bool RefreshHonorChallengeTitle() { }

	// RVA: 0x2E1E638 Offset: 0x2E1E638 VA: 0x2E1E638
	private void RefreshSocialHighlights() { }

	// RVA: 0x2E1E980 Offset: 0x2E1E980 VA: 0x2E1E980
	private void RefreshLeaderBoardTitle() { }

	// RVA: 0x2E1ECB8 Offset: 0x2E1ECB8 VA: 0x2E1ECB8
	private void RefreshSparkPetInfo() { }

	// RVA: 0x2E19AEC Offset: 0x2E19AEC VA: 0x2E19AEC
	private void RefreshRank() { }

	// RVA: 0x2E20654 Offset: 0x2E20654 VA: 0x2E20654
	private void ShowBrLadder(int rank, uint peakRankPos, int rankScore) { }

	// RVA: 0x2E1F7A4 Offset: 0x2E1F7A4 VA: 0x2E1F7A4
	private void ShowOccupationInfo(bool isBR) { }

	// RVA: 0x2E20948 Offset: 0x2E20948 VA: 0x2E20948
	private void OnOccupationGoposBtnClicked() { }

	// RVA: 0x2E1F490 Offset: 0x2E1F490 VA: 0x2E1F490
	private void ShowBrRankInfo() { }

	// RVA: 0x2E2019C Offset: 0x2E2019C VA: 0x2E2019C
	private void ShowCsCurrentRankInfo() { }

	// RVA: 0x2E20C90 Offset: 0x2E20C90 VA: 0x2E20C90
	private void OnHeroicMarkBRIconClick() { }

	// RVA: 0x2E20F2C Offset: 0x2E20F2C VA: 0x2E20F2C
	private void OnHeroicMarkCSIconClick() { }

	// RVA: 0x2E211C8 Offset: 0x2E211C8 VA: 0x2E211C8
	private void OnHistoryMarksClick() { }

	// RVA: 0x2E21254 Offset: 0x2E21254 VA: 0x2E21254
	private void RefreshHistoryMarks() { }

	// RVA: 0x2E215F4 Offset: 0x2E215F4 VA: 0x2E215F4
	private bool RefreshSeasonCertification(bool isBR) { }

	// RVA: 0x2E221BC Offset: 0x2E221BC VA: 0x2E221BC
	private void SetHistoryRankX(Transform rank, float x, float localOffsetX = 0) { }

	// RVA: 0x2E21888 Offset: 0x2E21888 VA: 0x2E21888
	private void RefreshHistoryMarkLayout(HeroicMarkSummarySnapshot snapshot, bool isBR, Transform rank, Transform secondRank) { }

	// RVA: 0x2E1AE2C Offset: 0x2E1AE2C VA: 0x2E1AE2C
	private void RefreshHeroicMarkInfo() { }

	// RVA: 0x2E1DC28 Offset: 0x2E1DC28 VA: 0x2E1DC28
	private void UpdateMenuDataWithFixedWidth() { }

	// RVA: 0x2E1BF18 Offset: 0x2E1BF18 VA: 0x2E1BF18
	private void RefreshGotoSocialLobby() { }

	// RVA: 0x2E222DC Offset: 0x2E222DC VA: 0x2E222DC
	private void OnGotoSocialLobbyBtnClick() { }

	// RVA: 0x2E2279C Offset: 0x2E2279C VA: 0x2E2279C
	private void OnPhotoWallBtnClick() { }

	// RVA: 0x2E1A360 Offset: 0x2E1A360 VA: 0x2E1A360
	private void RefreshUserLike(uint likeNum) { }

	// RVA: 0x2E22988 Offset: 0x2E22988 VA: 0x2E22988
	private void OnNoLikeIconClick() { }

	// RVA: 0x2E1A748 Offset: 0x2E1A748 VA: 0x2E1A748
	private void RefreshPrimeIcon() { }

	[IDTag(1)]
	// RVA: 0x2E1A4E8 Offset: 0x2E1A4E8 VA: 0x2E1A4E8
	private void RefreshLikeContainer() { }

	[IDTag(0)]
	// RVA: 0x2E22AD8 Offset: 0x2E22AD8 VA: 0x2E22AD8
	private void RefreshLikeContainer(uint likes, ulong accountId) { }

	// RVA: 0x2E22D74 Offset: 0x2E22D74 VA: 0x2E22D74 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E23174 Offset: 0x2E23174 VA: 0x2E23174 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E23290 Offset: 0x2E23290 VA: 0x2E23290
	private void OnClanInfoBtnClick() { }

	// RVA: 0x2E23634 Offset: 0x2E23634 VA: 0x2E23634
	private void UpdateBriefBoxState(UiClanBriefboxChangeContext ctx) { }

	// RVA: 0x2E23734 Offset: 0x2E23734 VA: 0x2E23734
	private void UpdateBriefBoxStateFromWishBrief(UiWishbriefboxStatechangeContext ctx) { }

	// RVA: 0x2E237F8 Offset: 0x2E237F8 VA: 0x2E237F8
	private void CloseFromWishBriefBox() { }

	// RVA: 0x2E23878 Offset: 0x2E23878 VA: 0x2E23878
	private void OnTweenFinish() { }

	// RVA: 0x2E1ACD0 Offset: 0x2E1ACD0 VA: 0x2E1ACD0
	private void TryGetClanInfo() { }

	// RVA: 0x2E1AAD8 Offset: 0x2E1AAD8 VA: 0x2E1AAD8
	private void RefreshClanSwitchButton() { }

	// RVA: 0x2E23924 Offset: 0x2E23924 VA: 0x2E23924
	public Vector3 GetContainerPosition() { }

	// RVA: 0x2E239A0 Offset: 0x2E239A0 VA: 0x2E239A0
	public ulong GetAccountId() { }

	// RVA: 0x2E1C3C4 Offset: 0x2E1C3C4 VA: 0x2E1C3C4
	public bool ChangePrimeSkin() { }

	// RVA: 0x2E1D388 Offset: 0x2E1D388 VA: 0x2E1D388
	private void CheckIsOverBound() { }

	// RVA: 0x2E19D70 Offset: 0x2E19D70 VA: 0x2E19D70
	private void RefreshCustomProfile() { }

	// RVA: 0x2E18A60 Offset: 0x2E18A60 VA: 0x2E18A60
	private void LogBriefBoxClick(bool isGuild = false) { }

	// RVA: 0x2E1C14C Offset: 0x2E1C14C VA: 0x2E1C14C
	private void UpdateBannedInfo() { }

	// RVA: 0x2E1C080 Offset: 0x2E1C080 VA: 0x2E1C080
	private bool GetBanState(ulong accountID) { }

	// RVA: 0x2E1ADC4 Offset: 0x2E1ADC4 VA: 0x2E1ADC4
	private void RefreshCSPeakTInfo(object[] data) { }

	// RVA: 0x2E23A18 Offset: 0x2E23A18 VA: 0x2E23A18
	private void ShowCSPeakTournamentCurrentRankInfo() { }

	// RVA: 0x2E23DB0 Offset: 0x2E23DB0 VA: 0x2E23DB0
	private void FixedUpdate() { }

	// RVA: 0x2E1763C Offset: 0x2E1763C VA: 0x2E1763C
	private void RefreshDownloadState() { }

	// RVA: 0x2E23F2C Offset: 0x2E23F2C VA: 0x2E23F2C
	private void OnDownloadStateChangeCallback() { }

	// RVA: 0x2E17530 Offset: 0x2E17530 VA: 0x2E17530
	private void SetDownloadContainerVisable(bool isShow) { }

	// RVA: 0x2E22728 Offset: 0x2E22728 VA: 0x2E22728
	private bool IsNinthResDownloadReady() { }

	// RVA: 0x2E23FC0 Offset: 0x2E23FC0 VA: 0x2E23FC0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E24154 Offset: 0x2E24154 VA: 0x2E24154
	private bool <RefreshLikeContainer>b__121_0(ulong id) { }

	[CompilerGenerated]
	// RVA: 0x2E24184 Offset: 0x2E24184 VA: 0x2E24184
	private bool <RefreshLikeContainer>b__122_0(ulong id) { }

	// RVA: 0x2E241B4 Offset: 0x2E241B4 VA: 0x2E241B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E241BC Offset: 0x2E241BC VA: 0x2E241BC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E241C4 Offset: 0x2E241C4 VA: 0x2E241C4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2E241CC Offset: 0x2E241CC VA: 0x2E241CC
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2E241D4 Offset: 0x2E241D4 VA: 0x2E241D4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 19899
{

	// Fields
	public UIBriefBoxController <>4__this; // 0x10
	public ulong targetAccountId; // 0x18

	// Methods

	// RVA: 0x2E241DC Offset: 0x2E241DC VA: 0x2E241DC
	public void .ctor() { }

	// RVA: 0x2E241E4 Offset: 0x2E241E4 VA: 0x2E241E4
	internal void <OnGotoSocialLobbyBtnClick>b__0() { }
}
