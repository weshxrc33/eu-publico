// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBaseProfileInfoController : UIBaseController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 19847
{

	// Fields
	private bool IsVertical; // 0xAA
	private UIBaseProfileInfoView m_View; // 0xB0
	public Action BtnCallBack; // 0xB8
	private ESocial.Gender m_Gender; // 0xC0
	private ulong m_AccountID; // 0xC8
	[CompilerGenerated]
	private bool <MaskLiveTeammateName>k__BackingField; // 0xD0
	private string m_NickName; // 0xD8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xE0
	private UIModelLadderMatch m_ModelLadderBR; // 0xE8
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xF0
	private UIModelEvoPass m_ModelEvoPass; // 0xF8
	private UIModelPrime m_ModelPrime; // 0x100
	private UIModelRole m_ModelRole; // 0x108
	private UICommonGuideController m_GuideCtrl; // 0x110
	private const string GUIDECHANGEHEADPICKEY = "T_40_L_PLATFORMICON_GUIDE1";
	private const float GUIDECHANGEHEADPICTIME = 5;
	private const string CLAN_RECOMMEND_RECENT_TEAMMATE_LOC = "T_20_T_FRIENDTAG1";
	private const string CLAN_RECOMMEND_RECENT_PLAYED_LOC = "T_37_JH_WS_CATE5";
	private const string CLAN_RECOMMEND_REASON_KILL_LOC = "T_55_D_GUILD_INVITE_REASON1";
	private const string CLAN_RECOMMEND_REASON_RESCUE_LOC = "T_55_D_GUILD_INVITE_REASON2";
	private const string CLAN_RECOMMEND_REASON_REVIVE_LOC = "T_55_D_GUILD_INVITE_REASON3";
	private const string CLAN_RECOMMEND_GOLD_ICON_SPRITE = "FF_UI_Rating_Icon_01_Big";
	private const string CLAN_RECOMMEND_SILVER_ICON_SPRITE = "FF_UI_Rating_Icon_02_Big";
	private UIBRRankIconController m_BRRankIconController; // 0x118
	private UICSRankIconController m_CSRankIconController; // 0x120
	private UIHippoCrisisRankIconController m_HCRankIconCtrl; // 0x128
	private UISocialHighlightIconController m_SocialHighlightController; // 0x130
	private UILeaderBoardTitleIconController m_LeaderBoardTitleController; // 0x138
	private UILimitedTimeRankIconController m_LimitedTimeRankIconController; // 0x140
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x148
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconController; // 0x150
	private UILadderMatchSeasonCertificationMedalController m_CSCertMedalCtrl; // 0x158
	private UILadderMatchSeasonCertificationMedalController m_BRCertMedalCtrl; // 0x160
	private UITipsNormalController m_TipsCtrl; // 0x168
	private bool m_IsShowLobbyTip; // 0x170
	private bool m_IsCurShowBRRank; // 0x171
	private bool m_IsShowClanIcon; // 0x172
	private bool m_ShowRank; // 0x173
	private UIBaseProfileInfoController.ERankCarousel m_RankCarousel; // 0x174
	private bool m_CarouselShowCSRank; // 0x178
	private bool m_CarouselShowCSPeak; // 0x179
	private bool m_CarouselShowCert; // 0x17A
	private readonly List<GameObject> m_RankIconCarouselNodes; // 0x180
	private TweenAlpha m_TweenLogo; // 0x188
	private TweenAlpha m_TweenBRIcon; // 0x190
	private TweenAlpha m_TweenCSIcon; // 0x198
	private GameObject m_PrimeAvatarFrame; // 0x1A0
	private ResourceID m_AvatarFrameRes; // 0x1A8
	private ulong m_ClanId; // 0x1B0
	private UIModelClan m_ModelClan; // 0x1B8
	private UIModelGroup m_ModelGroup; // 0x1C0
	private BaseProfileInfo m_ProfileData; // 0x1C8
	private bool m_IsBannedState; // 0x1D0
	private bool m_MaskPanelDepthCalculated; // 0x1D1
	private bool m_ShowCallSign; // 0x1D2
	private bool m_IsUGCScene; // 0x1D3
	private bool m_EnableCreatorNameColor; // 0x1D4
	private bool m_LastGrayOffline; // 0x1D5

	// Properties
	public bool MaskLiveTeammateName { get; set; }
	public bool IsShowClanIcon { set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2DCC394 Offset: 0x2DCC394 VA: 0x2DCC394
	public bool get_MaskLiveTeammateName() { }

	[CompilerGenerated]
	// RVA: 0x2DCC39C Offset: 0x2DCC39C VA: 0x2DCC39C
	public void set_MaskLiveTeammateName(bool value) { }

	// RVA: 0x2DCC3A4 Offset: 0x2DCC3A4 VA: 0x2DCC3A4
	public void set_IsShowClanIcon(bool value) { }

	// RVA: 0x2DCC40C Offset: 0x2DCC40C VA: 0x2DCC40C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DCC4B8 Offset: 0x2DCC4B8 VA: 0x2DCC4B8
	private void SetMaskPanelDepth() { }

	// RVA: 0x2DCC6A8 Offset: 0x2DCC6A8 VA: 0x2DCC6A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DCD718 Offset: 0x2DCD718 VA: 0x2DCD718 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2DCD7C0 Offset: 0x2DCD7C0 VA: 0x2DCD7C0
	public void SetBoxColliderDisabled() { }

	// RVA: 0x2DCD86C Offset: 0x2DCD86C VA: 0x2DCD86C
	public void UpdateLevelRankUI(bool showLevel, bool showRank) { }

	// RVA: 0x2DCDA88 Offset: 0x2DCDA88 VA: 0x2DCDA88
	public void SetCSUIwithScore(uint rank, uint rankpoint, uint peakRankPos, bool isShowCSIcon = true, uint rankIconDisplayType = 1, ERankIconSpecialAdaptTypes adaptType = 1, uint brRank = 0, bool isShowCSPeakIcon = false, uint csPeakPoints = 0) { }

	// RVA: 0x2DCD9E8 Offset: 0x2DCD9E8 VA: 0x2DCD9E8
	private void SetRankCarousel(UIBaseProfileInfoController.ERankCarousel type, bool showCSRank = false, bool showCSPeak = false, bool showCert = true) { }

	// RVA: 0x2DCE264 Offset: 0x2DCE264 VA: 0x2DCE264
	private void RefreshRankCarousel() { }

	// RVA: 0x2DCE784 Offset: 0x2DCE784 VA: 0x2DCE784
	private void TryAddCertMedalNode(JAOINJHFCPM matchMode, Transform container, ref UILadderMatchSeasonCertificationMedalController ctrl) { }

	// RVA: 0x2DCE9F4 Offset: 0x2DCE9F4 VA: 0x2DCE9F4
	public void SetHCUIwithScore(uint rank, uint rankpoint, uint rankIconDisplayType = 1) { }

	// RVA: 0x2DCEE04 Offset: 0x2DCEE04 VA: 0x2DCEE04
	public void SetLimitedTimeRankWithScore(uint score) { }

	// RVA: 0x2DCF19C Offset: 0x2DCF19C VA: 0x2DCF19C
	public void CancelAnimation() { }

	// RVA: 0x2DCF254 Offset: 0x2DCF254 VA: 0x2DCF254
	public void SetPeriodicUIwithScore(uint rank, uint rankpoint) { }

	// RVA: 0x2DCF3E0 Offset: 0x2DCF3E0 VA: 0x2DCF3E0
	public void SetBRUIwithScore(uint rank, uint rankpoint, uint peakRankPos, bool isShowBRIcon = true, uint rankIconDisplayType = 1, uint csRank = 0) { }

	// RVA: 0x2DCE150 Offset: 0x2DCE150 VA: 0x2DCE150
	private void ShowBROrCSIcon(bool showBRIcon) { }

	// RVA: 0x2DCFB3C Offset: 0x2DCFB3C VA: 0x2DCFB3C
	public void SetGender(ESocial.Gender gender) { }

	// RVA: 0x2DCFBA8 Offset: 0x2DCFBA8 VA: 0x2DCFBA8
	private void UpdateGender() { }

	// RVA: 0x2DCFDBC Offset: 0x2DCFDBC VA: 0x2DCFDBC
	public void SetNameColorStyleOptions(bool isUGCScene, bool enableCreatorNameColor = false) { }

	// RVA: 0x2DCFE34 Offset: 0x2DCFE34 VA: 0x2DCFE34
	public void SetUIData(BaseProfileInfo data, uint showState = 0, ShowCallSignRank showCallsignRank = 0) { }

	// RVA: 0x2DD4BD0 Offset: 0x2DD4BD0 VA: 0x2DD4BD0
	private void HideRecruitOverlapContainersIfNeeded() { }

	// RVA: 0x2DD4CDC Offset: 0x2DD4CDC VA: 0x2DD4CDC
	public void SetOnlineText(string text, Color color) { }

	// RVA: 0x2DD2300 Offset: 0x2DD2300 VA: 0x2DD2300
	private void RefreshClanRecommendLabel(BaseProfileInfo data) { }

	// RVA: 0x2DD4E30 Offset: 0x2DD4E30 VA: 0x2DD4E30
	private string GetClanRecommendRecentPlayedLabel(BaseProfileInfo data) { }

	// RVA: 0x2DD2588 Offset: 0x2DD2588 VA: 0x2DD2588
	private void RefreshClanRecommendGrade(BaseProfileInfo data) { }

	// RVA: 0x2DCD5A4 Offset: 0x2DCD5A4 VA: 0x2DCD5A4
	private void HideClanRecommendGrade() { }

	// RVA: 0x2DD44E0 Offset: 0x2DD44E0 VA: 0x2DD44E0
	private void RefreshBannedState() { }

	// RVA: 0x2DD5140 Offset: 0x2DD5140 VA: 0x2DD5140
	public void SetBannedState() { }

	// RVA: 0x2DD51A4 Offset: 0x2DD51A4 VA: 0x2DD51A4
	public void SetSeasonReplayDesc(string desc) { }

	// RVA: 0x2DD29F0 Offset: 0x2DD29F0 VA: 0x2DD29F0
	public void UpdatePin(uint pinId) { }

	// RVA: 0x2DD5220 Offset: 0x2DD5220 VA: 0x2DD5220
	public void SetPinIconState(bool value, bool isBigIcon = false) { }

	[IDTag(1)]
	// RVA: 0x2DD2F84 Offset: 0x2DD2F84 VA: 0x2DD2F84
	public void UpdateBanner(uint bannerId) { }

	// RVA: 0x2DD5494 Offset: 0x2DD5494 VA: 0x2DD5494
	public void SetVertical() { }

	[IDTag(0)]
	// RVA: 0x2DD52D4 Offset: 0x2DD52D4 VA: 0x2DD52D4
	public void UpdateBanner(BannerData bannerdata) { }

	// RVA: 0x2DD54F8 Offset: 0x2DD54F8 VA: 0x2DD54F8
	public void UpdateHeadPic(HeadPicData data) { }

	// RVA: 0x2DD5620 Offset: 0x2DD5620 VA: 0x2DD5620
	public Vector3 GetCallsignFlyTargetWorldPos() { }

	// RVA: 0x2DD573C Offset: 0x2DD573C VA: 0x2DD573C
	public void ShowInfoContainer(bool v) { }

	// RVA: 0x2DD57B0 Offset: 0x2DD57B0 VA: 0x2DD57B0
	public void OnHeadBtnClick() { }

	// RVA: 0x2DD593C Offset: 0x2DD593C VA: 0x2DD593C
	private void OnNewVersionClick() { }

	// RVA: 0x2DD38E0 Offset: 0x2DD38E0 VA: 0x2DD38E0
	public void UpdateScrollText() { }

	[IDTag(0)]
	// RVA: 0x2DD31A0 Offset: 0x2DD31A0 VA: 0x2DD31A0
	public void UpdateRank(int rank, uint peakRankPos, bool isBr = true, int anotherRank = 0) { }

	[IDTag(1)]
	// RVA: 0x2DD3488 Offset: 0x2DD3488 VA: 0x2DD3488
	public void UpdateRank(BaseProfileInfo data) { }

	// RVA: 0x2DD59FC Offset: 0x2DD59FC VA: 0x2DD59FC
	public void EnableHeadClick(bool enabled) { }

	// RVA: 0x2DD5A70 Offset: 0x2DD5A70 VA: 0x2DD5A70
	private void UpdateNickNameAndAlias() { }

	// RVA: 0x2DD5CF8 Offset: 0x2DD5CF8 VA: 0x2DD5CF8
	public void ShowLadderRankChangeEffect() { }

	// RVA: 0x2DD3554 Offset: 0x2DD3554 VA: 0x2DD3554
	public void ShowRoomLimitation(uint level, ulong clanId) { }

	// RVA: 0x2DD5D88 Offset: 0x2DD5D88 VA: 0x2DD5D88 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2DD5F6C Offset: 0x2DD5F6C VA: 0x2DD5F6C Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2DD6C54 Offset: 0x2DD6C54 VA: 0x2DD6C54
	public void SetGuideVisable(bool show) { }

	// RVA: 0x2DD6D88 Offset: 0x2DD6D88 VA: 0x2DD6D88
	private void StartChangeHeadPicGuide() { }

	// RVA: 0x2DD7068 Offset: 0x2DD7068 VA: 0x2DD7068
	private void OnGuideMaskBtnClick() { }

	// RVA: 0x2DCE6B0 Offset: 0x2DCE6B0 VA: 0x2DCE6B0
	private bool IsClanIconCarouselEnabled() { }

	// RVA: 0x2DCF7E4 Offset: 0x2DCF7E4 VA: 0x2DCF7E4
	public void SetClanIconCarousel() { }

	// RVA: 0x2DD3960 Offset: 0x2DD3960 VA: 0x2DD3960
	private void RefreshClanIcon() { }

	// RVA: 0x2DD3C38 Offset: 0x2DD3C38 VA: 0x2DD3C38
	private void RefreshSocialHighlight(bool isShowSocialHighlight, bool isHideLeaderboardTitle) { }

	// RVA: 0x2DD42C4 Offset: 0x2DD42C4 VA: 0x2DD42C4
	private void RefreshSocialStatus(bool isShowSocialStatus) { }

	// RVA: 0x2DD21A0 Offset: 0x2DD21A0 VA: 0x2DD21A0 Slot: 58
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2DD7210 Offset: 0x2DD7210 VA: 0x2DD7210
	public void RefreshHeadpic() { }

	// RVA: 0x2DD72F0 Offset: 0x2DD72F0 VA: 0x2DD72F0
	public UIWidget ProfileWidget() { }

	// RVA: 0x2DD7358 Offset: 0x2DD7358 VA: 0x2DD7358
	public UIButton ProfileButton() { }

	// RVA: 0x2DD2B50 Offset: 0x2DD2B50 VA: 0x2DD2B50
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x2DD6398 Offset: 0x2DD6398 VA: 0x2DD6398
	private void RefreshAvatarFrame() { }

	// RVA: 0x2DD73C0 Offset: 0x2DD73C0 VA: 0x2DD73C0
	public void UpdateAvatarFrame(CollectionAvatarFrameData avatarFrameData) { }

	// RVA: 0x2DD694C Offset: 0x2DD694C VA: 0x2DD694C
	private void RefreshBadge() { }

	// RVA: 0x2DD7598 Offset: 0x2DD7598 VA: 0x2DD7598
	public void SetUIDataAnonymous() { }

	// RVA: 0x2DD36F0 Offset: 0x2DD36F0 VA: 0x2DD36F0
	public void ShowPrimeBadge(uint level) { }

	// RVA: 0x2DD7714 Offset: 0x2DD7714 VA: 0x2DD7714
	public void ShowAvatarFrame() { }

	// RVA: 0x2DD3088 Offset: 0x2DD3088 VA: 0x2DD3088
	private void ApplyNickNameColor(bool grayOffline) { }

	// RVA: 0x2DD79B8 Offset: 0x2DD79B8 VA: 0x2DD79B8
	public void .ctor() { }

	// RVA: 0x2DD7AB0 Offset: 0x2DD7AB0 VA: 0x2DD7AB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DD7AB8 Offset: 0x2DD7AB8 VA: 0x2DD7AB8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERankCarousel // TypeDefIndex: 19845
{

	// Fields
	public int value__; // 0x0
	public const UIBaseProfileInfoController.ERankCarousel None = 0;
	public const UIBaseProfileInfoController.ERankCarousel BR = 1;
	public const UIBaseProfileInfoController.ERankCarousel CS = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19846
{

	// Fields
	public static readonly UIBaseProfileInfoController.<>c <>9; // 0x0
	public static Action <>9__113_0; // 0x8

	// Methods

	// RVA: 0x2DD7AC0 Offset: 0x2DD7AC0 VA: 0x2DD7AC0
	private static void .cctor() { }

	// RVA: 0x2DD7B24 Offset: 0x2DD7B24 VA: 0x2DD7B24
	public void .ctor() { }

	// RVA: 0x2DD7B2C Offset: 0x2DD7B2C VA: 0x2DD7B2C
	internal void <StartChangeHeadPicGuide>b__113_0() { }
}
