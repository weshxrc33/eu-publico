// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfilePersonProfileInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23142
{

	// Fields
	private UIProfilePersonProfileInfoView m_View; // 0xB0
	private UIModelProfile m_Model; // 0xB8
	private UIModelClan m_ModelClan; // 0xC0
	private UIModelEvoPass m_ModelEvoPass; // 0xC8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xD0
	private UIModelUser m_ModelUser; // 0xD8
	private UIModelPrime m_ModelPrime; // 0xE0
	private UIModelRole m_ModelRole; // 0xE8
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xF0
	private UIBRRankIconController m_BRRankIconController; // 0xF8
	private UICSRankIconController m_CSRankIconController; // 0x100
	private UIProfilePlayerPreferenceSettingPopWndController m_UIProfilePlayerPreferenceSettingPopWndCtrl; // 0x108
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconController; // 0x110
	private UILadderMatchSeasonCertificationMedalController m_SeasonCertificationMedalCtrl; // 0x118
	private BaseItemInfo m_PinItemInfo; // 0x120
	private ClanInfo m_ClanInfo; // 0x128
	private bool m_IsUserSelf; // 0x130
	private bool m_IsFirstShowLevelUpBubble; // 0x131
	private bool m_IsInEditMode; // 0x132
	private bool m_IsCurrentBRModeShow; // 0x133
	private uint m_SetLikesLabelDelayCall; // 0x134
	private ulong m_AccountId; // 0x138
	private string m_SelectedOnLineTime; // 0x140
	private string m_SelectedActiveTime; // 0x148
	private string m_SelectedModePrefer; // 0x150
	private uint m_LikesNum; // 0x158
	private GameObject m_CacheHeroicBREffect; // 0x160
	private GameObject m_CacheHeroicCSEffect; // 0x168
	private GameObject m_LoadingPrefab; // 0x170
	private const uint MAX_100K_LIKE_NUM = 100000;
	private const uint MAX_100M_LIKE_NUM = 100000000;
	private const int CUSTOM_PROFILE_LINE_PREVIEW_LENGTH = 890;
	private const int CUSTOM_PROFILE_LINE_ORIGINAL_LENGTH = 430;
	private GameObject m_EliteVFX; // 0x178
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x180
	private GameObject m_PrimeAvatarFrame; // 0x188
	private ResourceID m_AvatarFrameRes; // 0x190
	private UIFFLogoController m_UIFFLogoCtrl; // 0x198
	private UIHeroicMarkHistoryItemCtrl[] m_HistoryMarkCells; // 0x1A0
	private Vector3[] m_HistoryMarkScales; // 0x1A8
	private float m_HistoryMarkWidth; // 0x1B0
	private const float SeasonCertOffsetX = -5;

	// Methods

	// RVA: 0x3E3AA20 Offset: 0x3E3AA20 VA: 0x3E3AA20
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E3AACC Offset: 0x3E3AACC VA: 0x3E3AACC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E3BC28 Offset: 0x3E3BC28 VA: 0x3E3BC28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E3C358 Offset: 0x3E3C358 VA: 0x3E3C358 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E3EEC4 Offset: 0x3E3EEC4 VA: 0x3E3EEC4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E3F044 Offset: 0x3E3F044 VA: 0x3E3F044
	public void SetViewData(ulong accountId, bool isUserSelf, bool isInEditMode) { }

	// RVA: 0x3E3F588 Offset: 0x3E3F588 VA: 0x3E3F588
	public void ShowPersonalBoard() { }

	// RVA: 0x3E41BE4 Offset: 0x3E41BE4 VA: 0x3E41BE4
	public void SetCustomProfilePreviewUIState(bool isPreview) { }

	// RVA: 0x3E41CBC Offset: 0x3E41CBC VA: 0x3E41CBC
	public void RefreshUserName() { }

	// RVA: 0x3E41DF0 Offset: 0x3E41DF0 VA: 0x3E41DF0
	private void OnPersonHeadBtnClick() { }

	// RVA: 0x3E41F24 Offset: 0x3E41F24 VA: 0x3E41F24
	private void OnBtnChangeNameClick() { }

	// RVA: 0x3E42070 Offset: 0x3E42070 VA: 0x3E42070
	private void OnCopyBtnClick() { }

	// RVA: 0x3E422A4 Offset: 0x3E422A4 VA: 0x3E422A4
	private void OnLevelGiftButtonClick() { }

	// RVA: 0x3E42448 Offset: 0x3E42448 VA: 0x3E42448
	private void OnHeroicMarkBRIconBtnClick() { }

	// RVA: 0x3E42740 Offset: 0x3E42740 VA: 0x3E42740
	private void OnHeroicMarkCSIconBtnClick() { }

	// RVA: 0x3E42A38 Offset: 0x3E42A38 VA: 0x3E42A38
	private void OnCSPeakTournamentRankIconBtnClick() { }

	// RVA: 0x3E42BB8 Offset: 0x3E42BB8 VA: 0x3E42BB8
	private void ShowPersonalSetting() { }

	// RVA: 0x3E42EBC Offset: 0x3E42EBC VA: 0x3E42EBC
	public void ShowPersonalSettingFromPrime() { }

	// RVA: 0x3E3E610 Offset: 0x3E3E610 VA: 0x3E3E610
	private void RefreshCsInfo(object[] data) { }

	// RVA: 0x3E43650 Offset: 0x3E43650 VA: 0x3E43650
	private void OnEnterProfileSettingTabLoadingInfo() { }

	// RVA: 0x3E3EAC8 Offset: 0x3E3EAC8 VA: 0x3E3EAC8
	private void RefreshCSPeakTInfo(object[] data) { }

	// RVA: 0x3E43A78 Offset: 0x3E43A78 VA: 0x3E43A78
	private void OnSeasonSwitchBtnClick() { }

	// RVA: 0x3E3F148 Offset: 0x3E3F148 VA: 0x3E3F148
	private void InitView() { }

	// RVA: 0x3E40664 Offset: 0x3E40664 VA: 0x3E40664
	private void SetDefaultLangr() { }

	// RVA: 0x3E40F44 Offset: 0x3E40F44 VA: 0x3E40F44
	private void RefreshBg() { }

	[IDTag(1)]
	// RVA: 0x3E4071C Offset: 0x3E4071C VA: 0x3E4071C
	private void UpdateHeadPic(uint iid, ulong accountId, string externalIcon, EAccount.ExternalIconStatus externalIconStatus, EAccount.ExternalIconShowType externalIconShowType) { }

	[IDTag(0)]
	// RVA: 0x3E43BB4 Offset: 0x3E43BB4 VA: 0x3E43BB4
	private void UpdateHeadPic(HeadPicData data) { }

	// RVA: 0x3E40DA8 Offset: 0x3E40DA8 VA: 0x3E40DA8
	private void UpdatePin(uint pinId) { }

	[IDTag(1)]
	// RVA: 0x3E40BF0 Offset: 0x3E40BF0 VA: 0x3E40BF0
	private void UpdateBanner(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x3E43CDC Offset: 0x3E43CDC VA: 0x3E43CDC
	private void UpdateBanner(BannerData bannerData) { }

	// RVA: 0x3E3B760 Offset: 0x3E3B760 VA: 0x3E3B760
	private void SetButtonHoverAction() { }

	// RVA: 0x3E420D4 Offset: 0x3E420D4 VA: 0x3E420D4
	private void CopyToClipBoard(ulong uid) { }

	// RVA: 0x3E3BD94 Offset: 0x3E3BD94 VA: 0x3E3BD94
	private void RequestSetRankShow() { }

	// RVA: 0x3E3F218 Offset: 0x3E3F218 VA: 0x3E3F218
	private void ShowPlatformHeadPicGuide() { }

	// RVA: 0x3E44090 Offset: 0x3E44090 VA: 0x3E44090
	private void OnNoLikeIconClick() { }

	[IDTag(0)]
	// RVA: 0x3E3DFC4 Offset: 0x3E3DFC4 VA: 0x3E3DFC4
	private void RefreshLikeContainer() { }

	// RVA: 0x3E441E4 Offset: 0x3E441E4 VA: 0x3E441E4
	private void SetLikesLabel() { }

	[IDTag(1)]
	// RVA: 0x3E44354 Offset: 0x3E44354 VA: 0x3E44354
	private void RefreshLikeContainer(uint likes, ulong accountId) { }

	// RVA: 0x3E41250 Offset: 0x3E41250 VA: 0x3E41250
	private void ShowBrRankInfo() { }

	// RVA: 0x3E445B8 Offset: 0x3E445B8 VA: 0x3E445B8
	private void ShowBrLadder(int rank, uint peakRankPos, int rankScore, bool isSelf, UILabel go) { }

	// RVA: 0x3E44A48 Offset: 0x3E44A48 VA: 0x3E44A48
	private void TryRefreshCSCrossModeView() { }

	// RVA: 0x3E3E678 Offset: 0x3E3E678 VA: 0x3E3E678
	private void TryRefreshBRCrossModeView() { }

	// RVA: 0x3E416A4 Offset: 0x3E416A4 VA: 0x3E416A4
	private void onSeasonBrBtnClick() { }

	// RVA: 0x3E4183C Offset: 0x3E4183C VA: 0x3E4183C
	private void onSeasonCSBtnClick() { }

	// RVA: 0x3E458F4 Offset: 0x3E458F4 VA: 0x3E458F4
	private void OnHistoryMarksClick() { }

	// RVA: 0x3E3EB30 Offset: 0x3E3EB30 VA: 0x3E3EB30
	private void RefreshHistoryMarks() { }

	// RVA: 0x3E4596C Offset: 0x3E4596C VA: 0x3E4596C
	private bool RefreshSeasonCertification(bool isBR) { }

	// RVA: 0x3E465AC Offset: 0x3E465AC VA: 0x3E465AC
	private void SetHistoryRankX(Transform rank, float x, float localOffsetX = 0) { }

	// RVA: 0x3E45C78 Offset: 0x3E45C78 VA: 0x3E45C78
	private void RefreshHistoryMarkLayout(HeroicMarkSummarySnapshot snapshot, bool isBR, Transform rank, Transform secondRank) { }

	// RVA: 0x3E3CE64 Offset: 0x3E3CE64 VA: 0x3E3CE64
	public void RefreshHeroicMarkInfo() { }

	// RVA: 0x3E44EB8 Offset: 0x3E44EB8 VA: 0x3E44EB8
	private void RefreshShowBoardOccupationInfo(bool isBr) { }

	// RVA: 0x3E42F2C Offset: 0x3E42F2C VA: 0x3E42F2C
	public void ShowCsCurrentRankInfo() { }

	// RVA: 0x3E44B70 Offset: 0x3E44B70 VA: 0x3E44B70
	private void RefreshSeasonInfo() { }

	// RVA: 0x3E43724 Offset: 0x3E43724 VA: 0x3E43724
	private void ShowCSPeakTournamentCurrentRankInfo() { }

	// RVA: 0x3E466CC Offset: 0x3E466CC VA: 0x3E466CC
	private void OnClanPopupBtnClick() { }

	// RVA: 0x3E3E79C Offset: 0x3E3E79C VA: 0x3E3E79C
	private void RefreshClanInfo(bool request = true) { }

	// RVA: 0x3E46978 Offset: 0x3E46978 VA: 0x3E46978
	private void UpdateClanIconAndName() { }

	// RVA: 0x3E3DE5C Offset: 0x3E3DE5C VA: 0x3E3DE5C
	public void RefreshLevelUpBubble() { }

	// RVA: 0x3E3BA1C Offset: 0x3E3BA1C VA: 0x3E3BA1C
	private void RefreshLogo() { }

	// RVA: 0x3E46BF0 Offset: 0x3E46BF0 VA: 0x3E46BF0
	public void ShowNetworkBlock(bool show) { }

	// RVA: 0x3E3C964 Offset: 0x3E3C964 VA: 0x3E3C964
	private void RefreshPrimeRelated() { }

	// RVA: 0x3E3C6C0 Offset: 0x3E3C6C0 VA: 0x3E3C6C0
	private void RefreshBadge() { }

	// RVA: 0x3E40878 Offset: 0x3E40878 VA: 0x3E40878
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3E46E70 Offset: 0x3E46E70 VA: 0x3E46E70
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E46F08 Offset: 0x3E46F08 VA: 0x3E46F08
	private void <SetButtonHoverAction>b__71_0(bool flag) { }

	[CompilerGenerated]
	// RVA: 0x3E46FC8 Offset: 0x3E46FC8 VA: 0x3E46FC8
	private void <SetButtonHoverAction>b__71_1(bool flag) { }

	[CompilerGenerated]
	// RVA: 0x3E47088 Offset: 0x3E47088 VA: 0x3E47088
	private void <SetButtonHoverAction>b__71_2(bool flag) { }

	[CompilerGenerated]
	// RVA: 0x3E47148 Offset: 0x3E47148 VA: 0x3E47148
	private void <SetButtonHoverAction>b__71_3(bool flag) { }

	[CompilerGenerated]
	// RVA: 0x3E471F8 Offset: 0x3E471F8 VA: 0x3E471F8
	private void <SetButtonHoverAction>b__71_4(bool flag) { }

	[CompilerGenerated]
	// RVA: 0x3E472A8 Offset: 0x3E472A8 VA: 0x3E472A8
	private void <SetButtonHoverAction>b__71_5(bool flag) { }

	[CompilerGenerated]
	// RVA: 0x3E47358 Offset: 0x3E47358 VA: 0x3E47358
	private void <SetButtonHoverAction>b__71_6(bool flag) { }

	[CompilerGenerated]
	// RVA: 0x3E475C4 Offset: 0x3E475C4 VA: 0x3E475C4
	private bool <RefreshLikeContainer>b__76_0(ulong id) { }

	[CompilerGenerated]
	// RVA: 0x3E475D4 Offset: 0x3E475D4 VA: 0x3E475D4
	private bool <RefreshLikeContainer>b__78_0(ulong id) { }

	// RVA: 0x3E475E4 Offset: 0x3E475E4 VA: 0x3E475E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E475EC Offset: 0x3E475EC VA: 0x3E475EC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
