// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTeamBattleMatchResultController : UIHudMatchResultBaseController // TypeDefIndex: 17906
{

	// Fields
	protected UISprite m_LeftTeamInfoBG; // 0x498
	protected UISprite m_LeftTeamLine01; // 0x4A0
	protected UISprite m_LeftTeamLine02; // 0x4A8
	protected UISprite m_RightTeamInfoBG; // 0x4B0
	protected UISprite m_RightTeamLine01; // 0x4B8
	protected UISprite m_RightTeamLine02; // 0x4C0
	private const int SCORE_TO_DIVIDING_LINE_WIDTH = 10;
	protected UIHudTeamBattleMatchResultView m_View; // 0x4C8
	protected bool HideGradeInfo; // 0x4D0
	private Color m_ButtonBlackColor; // 0x4D4
	private Color m_ButtonWhiteColor; // 0x4E4
	protected bool m_CSTeamIconNewStyle; // 0x4F4
	protected const string ANIM_PARAM_TRIGGER_DATAPAGE = "dataPage";
	protected const string ANIM_PARAM_TRIGGER_NORMALPAGE = "normalPage";
	protected const string ANIM_PARAM_TRIGGER_AVATARPAGE = "avatarPage";
	private ulong m_WinMVPPlayerAccountID; // 0x4F8
	private ulong m_FailMVPPlayerAccountID; // 0x500
	private bool m_HasUpdateTeammateInfo; // 0x508
	protected List<TeammateStats> m_TeammatsStatsList; // 0x510
	protected List<TeammateStats> m_OpponentsStatsList; // 0x518
	private MacthAchievementItem.ReplayMatchAchievementItemData achievementData; // 0x520
	protected UIQuickMatchController m_QuickMatchController; // 0x528
	private UICommonGuideController m_CommonGuideCtrl; // 0x530
	private UIHudRankingTipsBubbleController m_RankingTipsCtrl; // 0x538
	private bool m_ShowHonorChallengeResult; // 0x540
	private bool m_HonorChallengeScreenshotStateSaved; // 0x541
	private bool m_CallSignContainerActiveBeforeHonorScreenshot; // 0x542
	private bool m_ShouldRestorePageAfterHonorScreenshot; // 0x543
	private EMatchResultPageType m_PageTypeBeforeHonorScreenshot; // 0x544

	// Properties
	protected ulong WinMVPPlayerAccountID { get; set; }
	protected ulong FailMVPPlayerAccountID { get; set; }

	// Methods

	// RVA: 0x24CEC4C Offset: 0x24CEC4C VA: 0x24CEC4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x24CECF8 Offset: 0x24CECF8 VA: 0x24CECF8
	protected ulong get_WinMVPPlayerAccountID() { }

	// RVA: 0x24CED58 Offset: 0x24CED58 VA: 0x24CED58
	protected void set_WinMVPPlayerAccountID(ulong value) { }

	// RVA: 0x24CEDB8 Offset: 0x24CEDB8 VA: 0x24CEDB8
	protected ulong get_FailMVPPlayerAccountID() { }

	// RVA: 0x24CEE18 Offset: 0x24CEE18 VA: 0x24CEE18
	protected void set_FailMVPPlayerAccountID(ulong value) { }

	// RVA: 0x24CEE78 Offset: 0x24CEE78 VA: 0x24CEE78
	protected void UpdateLeftTeamCustomIcon(ResourceID spriteID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x24CEF80 Offset: 0x24CEF80 VA: 0x24CEF80
	protected void UpdateRightTeamCustomIcon(ResourceID spriteID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x24CF088 Offset: 0x24CF088 VA: 0x24CF088
	protected void RepositionScoreWidth() { }

	// RVA: 0x24CF3AC Offset: 0x24CF3AC VA: 0x24CF3AC Slot: 136
	protected virtual bool UseLongTeamList() { }

	// RVA: 0x24CF4B0 Offset: 0x24CF4B0 VA: 0x24CF4B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24D0D20 Offset: 0x24D0D20 VA: 0x24D0D20 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x24D0D84 Offset: 0x24D0D84 VA: 0x24D0D84 Slot: 104
	protected override void ShowInFrontEndScene() { }

	// RVA: 0x24D0E24 Offset: 0x24D0E24 VA: 0x24D0E24 Slot: 128
	protected override void OnShowAvatarInfoUI() { }

	// RVA: 0x24D0F54 Offset: 0x24D0F54 VA: 0x24D0F54 Slot: 124
	protected override void OnChangePageType() { }

	// RVA: 0x24D1118 Offset: 0x24D1118 VA: 0x24D1118 Slot: 137
	protected virtual void SetItemOnChangePageType() { }

	// RVA: 0x24D12E8 Offset: 0x24D12E8 VA: 0x24D12E8
	private void UpdateFakeLikes(uint rank, uint kills) { }

	// RVA: 0x24D1390 Offset: 0x24D1390 VA: 0x24D1390 Slot: 138
	protected virtual void UpdateInfoTitles() { }

	[IteratorStateMachine]
	// RVA: 0x24D197C Offset: 0x24D197C VA: 0x24D197C
	private IEnumerator DelayCallUpdateBotGameFakeLike(List<TeammateStats> teammates, List<TeammateStats> enemies, MatchStats stats) { }

	// RVA: 0x24D1A88 Offset: 0x24D1A88 VA: 0x24D1A88
	private void UpdateBotGameFakeLike(List<TeammateStats> teammates, List<TeammateStats> enemies, MatchStats stats) { }

	// RVA: 0x24D1C00 Offset: 0x24D1C00 VA: 0x24D1C00
	private bool AlreadyHasTeammateLike(List<TeammateStats> teammates) { }

	// RVA: 0x24D1DDC Offset: 0x24D1DDC VA: 0x24D1DDC Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24D2B5C Offset: 0x24D2B5C VA: 0x24D2B5C
	private void RefreshHonorChallengeResultView(MatchStats stats) { }

	// RVA: 0x24D35D8 Offset: 0x24D35D8 VA: 0x24D35D8 Slot: 106
	protected override void OnMatchResultOpenAnimation() { }

	// RVA: 0x24D36F0 Offset: 0x24D36F0 VA: 0x24D36F0 Slot: 96
	protected override Transform GetHonorChallengeProfileCallSignContainer(UIHudResultShowBaseController.AvatarProfileInfo data, int index) { }

	// RVA: 0x24D337C Offset: 0x24D337C VA: 0x24D337C
	private void ResetProfileCallSignContainer() { }

	// RVA: 0x24D33F4 Offset: 0x24D33F4 VA: 0x24D33F4
	private void SetHonorChallengePlayerView(UIRoomBattleShareWinBigItemView playerView, UILabel killLabel, UILabel dmgLabel, UIRoomBattleShareWinPlayerData playerData, uint kills, uint damage) { }

	// RVA: 0x24D37EC Offset: 0x24D37EC VA: 0x24D37EC
	private void ShowHonorChallengeResultForScreenshot() { }

	// RVA: 0x24D39F4 Offset: 0x24D39F4 VA: 0x24D39F4
	private void HideHonorChallengeResultAfterScreenshot() { }

	// RVA: 0x24D3B70 Offset: 0x24D3B70 VA: 0x24D3B70
	protected List<UIHudTeamBattleMatchResultDataItemController> GetCurTeamBattleMatchResultDataItem() { }

	// RVA: 0x24D3E6C Offset: 0x24D3E6C VA: 0x24D3E6C Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x24D44FC Offset: 0x24D44FC VA: 0x24D44FC Slot: 139
	protected virtual void SetPageTypeAnim(bool show) { }

	// RVA: 0x24D46C0 Offset: 0x24D46C0 VA: 0x24D46C0 Slot: 105
	protected override void ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24D4A40 Offset: 0x24D4A40 VA: 0x24D4A40 Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24D4BBC Offset: 0x24D4BBC VA: 0x24D4BBC Slot: 123
	protected override int[] GetInfoTypesData() { }

	// RVA: 0x24D4C74 Offset: 0x24D4C74 VA: 0x24D4C74 Slot: 140
	protected virtual void UpdateMVPInfo(List<TeammateStats> players, bool win, bool needSetMVPPlayer, bool show = false) { }

	// RVA: 0x24D4E5C Offset: 0x24D4E5C VA: 0x24D4E5C Slot: 141
	protected virtual void RefreshDetailDataInfoUIView(List<TeammateStats> players, bool localTeam) { }

	// RVA: 0x24D5660 Offset: 0x24D5660 VA: 0x24D5660
	private void OnClickDataLeftTeamBtn() { }

	// RVA: 0x24D5868 Offset: 0x24D5868 VA: 0x24D5868
	private void OnClickDataRightTeamBtn() { }

	// RVA: 0x24D5798 Offset: 0x24D5798 VA: 0x24D5798
	public void SetDataTeamBtnView(bool isLeft) { }

	// RVA: 0x24D59A0 Offset: 0x24D59A0 VA: 0x24D59A0 Slot: 142
	protected virtual Transform GetItemTransform(bool localTeam, int index) { }

	// RVA: 0x24D5DBC Offset: 0x24D5DBC VA: 0x24D5DBC Slot: 143
	protected virtual Transform GetDataItemTransform(int index) { }

	// RVA: 0x24D5CB8 Offset: 0x24D5CB8 VA: 0x24D5CB8
	private MHDHIJFMCHE GetGroupMode() { }

	// RVA: 0x24D5E9C Offset: 0x24D5E9C VA: 0x24D5E9C Slot: 133
	protected override bool CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN playerID) { }

	// RVA: 0x24D2110 Offset: 0x24D2110 VA: 0x24D2110
	private void UpdateTeamInfo(MatchStats stats) { }

	// RVA: 0x24D6828 Offset: 0x24D6828 VA: 0x24D6828
	private void UpdateClanInfo(MatchStats state) { }

	// RVA: 0x24D7044 Offset: 0x24D7044 VA: 0x24D7044
	private BriefClanInfo GetOpTeamBriefClanInfo(MatchStats stats) { }

	// RVA: 0x24D722C Offset: 0x24D722C VA: 0x24D722C Slot: 144
	protected virtual UIHudTeamBattleMatchResultItemController OpenTeammateItemUI(Transform parent, TeammateStats player, bool single) { }

	// RVA: 0x24D72F4 Offset: 0x24D72F4 VA: 0x24D72F4 Slot: 145
	protected virtual void UpdateTeammateInfo(bool localTeam, List<TeammateStats> players) { }

	// RVA: 0x24D7914 Offset: 0x24D7914 VA: 0x24D7914 Slot: 146
	protected virtual bool IsSelfShowSreakWin() { }

	// RVA: 0x24D7974 Offset: 0x24D7974 VA: 0x24D7974 Slot: 147
	protected virtual bool IsOpponentShowSreakWin() { }

	// RVA: 0x24D79D4 Offset: 0x24D79D4 VA: 0x24D79D4 Slot: 148
	protected virtual bool IsShowBlockBtn() { }

	// RVA: 0x24D7A30 Offset: 0x24D7A30 VA: 0x24D7A30
	private void OnClickRatingTips() { }

	// RVA: 0x24D7BF4 Offset: 0x24D7BF4 VA: 0x24D7BF4
	private void OnClickReportBtn() { }

	// RVA: 0x24D8188 Offset: 0x24D8188 VA: 0x24D8188
	private void OnClickAddFriendBtn() { }

	// RVA: 0x24D8574 Offset: 0x24D8574 VA: 0x24D8574
	protected void OnClickLikeBtn() { }

	// RVA: 0x24D8840 Offset: 0x24D8840 VA: 0x24D8840
	private void OnClickBlockBtn() { }

	// RVA: 0x24D8B8C Offset: 0x24D8B8C VA: 0x24D8B8C
	private void OnGroupJoinNtf(GroupJoinNtfContext ctx) { }

	// RVA: 0x24D8D5C Offset: 0x24D8D5C VA: 0x24D8D5C
	private void OnGroupLeaveNtf(GroupLeaveNtfContext ctx) { }

	// RVA: 0x24D8BF4 Offset: 0x24D8BF4 VA: 0x24D8BF4
	private void RefreshInviteBtnVisibility() { }

	// RVA: 0x24D8DC4 Offset: 0x24D8DC4 VA: 0x24D8DC4
	private void OnClickInviteBtn() { }

	// RVA: 0x24D9094 Offset: 0x24D9094 VA: 0x24D9094
	private void SetInviteBtnIconState() { }

	// RVA: 0x24D426C Offset: 0x24D426C VA: 0x24D426C
	protected void InitRewardBtnGrid() { }

	// RVA: 0x24D48F0 Offset: 0x24D48F0 VA: 0x24D48F0
	private void SetBlockBtnActive(bool show) { }

	// RVA: 0x24D9140 Offset: 0x24D9140 VA: 0x24D9140
	private void ShowBlockGuideTips(UiReportCheatSentContext ctx) { }

	// RVA: 0x24D7FE0 Offset: 0x24D7FE0 VA: 0x24D7FE0
	private void ExchangeBtnIndex(Transform showBtn, Transform hideBtn) { }

	// RVA: 0x24D09AC Offset: 0x24D09AC VA: 0x24D09AC
	private void ResetHQPageSwtichIconState() { }

	// RVA: 0x24D60A8 Offset: 0x24D60A8 VA: 0x24D60A8
	private void SwapDefaultIcon() { }

	// RVA: 0x24D45B4 Offset: 0x24D45B4 VA: 0x24D45B4
	public void SetPageTypeValue(UIHudTeamBattleMatchResultController.AnimPageTypes pageType) { }

	[IteratorStateMachine]
	// RVA: 0x24D9354 Offset: 0x24D9354 VA: 0x24D9354 Slot: 111
	protected override IEnumerator PlayDataToNormalChangeAnim() { }

	[IteratorStateMachine]
	// RVA: 0x24D9408 Offset: 0x24D9408 VA: 0x24D9408 Slot: 112
	protected override IEnumerator PlayNormalToDataChangeAnim() { }

	// RVA: 0x24D94BC Offset: 0x24D94BC VA: 0x24D94BC Slot: 110
	protected override bool SaveReplay() { }

	// RVA: 0x24D95C8 Offset: 0x24D95C8 VA: 0x24D95C8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x24D9728 Offset: 0x24D9728 VA: 0x24D9728 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x24D967C Offset: 0x24D967C VA: 0x24D967C
	private void ShowAvatarPageForHonorScreenshot() { }

	// RVA: 0x24D97D0 Offset: 0x24D97D0 VA: 0x24D97D0
	private void RestorePageAfterHonorScreenshot() { }

	// RVA: 0x24D9888 Offset: 0x24D9888 VA: 0x24D9888
	private void SkipMatchResultPageAnimationToEnd() { }

	// RVA: 0x24D9A30 Offset: 0x24D9A30 VA: 0x24D9A30 Slot: 108
	protected override void OnClickNextBtn() { }

	// RVA: 0x24D9E10 Offset: 0x24D9E10 VA: 0x24D9E10
	private void OnPostMatchBtnSmallDropClick() { }

	// RVA: 0x24D9F50 Offset: 0x24D9F50 VA: 0x24D9F50
	private void ShowQuickMatchGuide() { }

	// RVA: 0x24DA2E4 Offset: 0x24DA2E4 VA: 0x24DA2E4
	private void OnMatchMakingHide() { }

	// RVA: 0x24DA3BC Offset: 0x24DA3BC VA: 0x24DA3BC Slot: 107
	protected override bool IsTrainingTipEntryAnimationState(AnimatorStateInfo state) { }

	// RVA: 0x24DA510 Offset: 0x24DA510 VA: 0x24DA510
	private void OnAnimEvent(string data) { }

	// RVA: 0x24DA5D4 Offset: 0x24DA5D4 VA: 0x24DA5D4
	private void ShowSelfBadgeVFX() { }

	// RVA: 0x24D3160 Offset: 0x24D3160 VA: 0x24D3160
	private void ShowGroupMedals(uint[] groupMedals) { }

	// RVA: 0x24DA6EC Offset: 0x24DA6EC VA: 0x24DA6EC
	private UIHUDFeedbackGroupItemController GetFeedBackItem() { }

	// RVA: 0x24DA7D8 Offset: 0x24DA7D8 VA: 0x24DA7D8
	private void OnShowFeedbackEndIcon() { }

	// RVA: 0x24D9B18 Offset: 0x24D9B18 VA: 0x24D9B18
	private void RefreshRankingTipsBubble() { }

	// RVA: 0x24DA96C Offset: 0x24DA96C VA: 0x24DA96C
	private void OnHideRankingTipsBubble() { }

	// RVA: 0x24D0AF4 Offset: 0x24D0AF4 VA: 0x24D0AF4
	private void UpdateButtonStateByRematchMode() { }

	// RVA: 0x24DAA44 Offset: 0x24DAA44 VA: 0x24DAA44
	private void OnSwitchToPostMatchMode() { }

	// RVA: 0x24DAAA4 Offset: 0x24DAAA4 VA: 0x24DAAA4
	private void OnSwitchToQuickMatchMode() { }

	// RVA: 0x24D08C4 Offset: 0x24D08C4 VA: 0x24D08C4
	private void CacheDefaultSkin() { }

	// RVA: 0x24DAB04 Offset: 0x24DAB04 VA: 0x24DAB04
	private void SetDefaultSkin() { }

	// RVA: 0x24DACD0 Offset: 0x24DACD0 VA: 0x24DACD0 Slot: 135
	public override void RefreshUISkinChange() { }

	// RVA: 0x24DB264 Offset: 0x24DB264 VA: 0x24DB264
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x24DB31C Offset: 0x24DB31C VA: 0x24DB31C
	private void <OnUIInit>b__41_0() { }

	[CompilerGenerated]
	// RVA: 0x24DB4A8 Offset: 0x24DB4A8 VA: 0x24DB4A8
	private void <OnShowDetailUI>b__61_0() { }

	// RVA: 0x24DB684 Offset: 0x24DB684 VA: 0x24DB684
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24DB68C Offset: 0x24DB68C VA: 0x24DB68C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24DB694 Offset: 0x24DB694 VA: 0x24DB694
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x24DB69C Offset: 0x24DB69C VA: 0x24DB69C
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x24DB6A4 Offset: 0x24DB6A4 VA: 0x24DB6A4
	public void <>iFixBaseProxy_ShowInFrontEndScene() { }

	// RVA: 0x24DB6AC Offset: 0x24DB6AC VA: 0x24DB6AC
	public void <>iFixBaseProxy_OnShowAvatarInfoUI() { }

	// RVA: 0x24DB6B4 Offset: 0x24DB6B4 VA: 0x24DB6B4
	public void <>iFixBaseProxy_OnChangePageType() { }

	// RVA: 0x24DB6BC Offset: 0x24DB6BC VA: 0x24DB6BC
	public void <>iFixBaseProxy_OnMatchResultOpenAnimation() { }

	// RVA: 0x24DB6C4 Offset: 0x24DB6C4 VA: 0x24DB6C4
	public Transform <>iFixBaseProxy_GetHonorChallengeProfileCallSignContainer(UIHudResultShowBaseController.AvatarProfileInfo P0, int P1) { }

	// RVA: 0x24DB6CC Offset: 0x24DB6CC VA: 0x24DB6CC
	public void <>iFixBaseProxy_ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24DB6D4 Offset: 0x24DB6D4 VA: 0x24DB6D4
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x24DB6DC Offset: 0x24DB6DC VA: 0x24DB6DC
	public int[] <>iFixBaseProxy_GetInfoTypesData() { }

	// RVA: 0x24DB6E4 Offset: 0x24DB6E4 VA: 0x24DB6E4
	public bool <>iFixBaseProxy_CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN P0) { }

	// RVA: 0x24DB718 Offset: 0x24DB718 VA: 0x24DB718
	public IEnumerator <>iFixBaseProxy_PlayDataToNormalChangeAnim() { }

	// RVA: 0x24DB720 Offset: 0x24DB720 VA: 0x24DB720
	public IEnumerator <>iFixBaseProxy_PlayNormalToDataChangeAnim() { }

	// RVA: 0x24DB728 Offset: 0x24DB728 VA: 0x24DB728
	public bool <>iFixBaseProxy_SaveReplay() { }

	// RVA: 0x24DB730 Offset: 0x24DB730 VA: 0x24DB730
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x24DB738 Offset: 0x24DB738 VA: 0x24DB738
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x24DB740 Offset: 0x24DB740 VA: 0x24DB740
	public void <>iFixBaseProxy_OnClickNextBtn() { }

	// RVA: 0x24DB748 Offset: 0x24DB748 VA: 0x24DB748
	public bool <>iFixBaseProxy_IsTrainingTipEntryAnimationState(AnimatorStateInfo P0) { }

	// RVA: 0x24DB77C Offset: 0x24DB77C VA: 0x24DB77C
	public void <>iFixBaseProxy_RefreshUISkinChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AnimPageTypes // TypeDefIndex: 17902
{

	// Fields
	public int value__; // 0x0
	public const UIHudTeamBattleMatchResultController.AnimPageTypes NormalPage = 0;
	public const UIHudTeamBattleMatchResultController.AnimPageTypes DataPage = 1;
	public const UIHudTeamBattleMatchResultController.AnimPageTypes AvatarPage = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCallUpdateBotGameFakeLike>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17903
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTeamBattleMatchResultController <>4__this; // 0x20
	public List<TeammateStats> teammates; // 0x28
	public List<TeammateStats> enemies; // 0x30
	public MatchStats stats; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24DB784 Offset: 0x24DB784 VA: 0x24DB784
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24DB7B0 Offset: 0x24DB7B0 VA: 0x24DB7B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24DB7B4 Offset: 0x24DB7B4 VA: 0x24DB7B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24DB88C Offset: 0x24DB88C VA: 0x24DB88C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24DB894 Offset: 0x24DB894 VA: 0x24DB894 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24DB8D4 Offset: 0x24DB8D4 VA: 0x24DB8D4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayDataToNormalChangeAnim>d__100 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17904
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTeamBattleMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24DB8DC Offset: 0x24DB8DC VA: 0x24DB8DC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24DB908 Offset: 0x24DB908 VA: 0x24DB908 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24DB90C Offset: 0x24DB90C VA: 0x24DB90C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24DBBFC Offset: 0x24DBBFC VA: 0x24DBBFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24DBC04 Offset: 0x24DBC04 VA: 0x24DBC04 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24DBC44 Offset: 0x24DBC44 VA: 0x24DBC44 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayNormalToDataChangeAnim>d__101 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17905
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTeamBattleMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24DBC4C Offset: 0x24DBC4C VA: 0x24DBC4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24DBC78 Offset: 0x24DBC78 VA: 0x24DBC78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24DBC7C Offset: 0x24DBC7C VA: 0x24DBC7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24DBF6C Offset: 0x24DBF6C VA: 0x24DBF6C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24DBF74 Offset: 0x24DBF74 VA: 0x24DBF74 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24DBFB4 Offset: 0x24DBFB4 VA: 0x24DBFB4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
