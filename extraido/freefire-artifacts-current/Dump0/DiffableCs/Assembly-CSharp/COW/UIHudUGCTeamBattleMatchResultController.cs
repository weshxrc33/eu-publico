// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudUGCTeamBattleMatchResultController : UIHudMatchResultBaseController // TypeDefIndex: 17927
{

	// Fields
	private const int SCORE_TO_DIVIDING_LINE_WIDTH = 10;
	protected UIHudUGCTeamBattleMatchResultView m_View; // 0x498
	protected bool HideGradeInfo; // 0x4A0
	private Color m_ButtonBlackColor; // 0x4A4
	private Color m_ButtonWhiteColor; // 0x4B4
	protected bool m_CSTeamIconNewStyle; // 0x4C4
	private ulong m_WinMVPPlayerAccountID; // 0x4C8
	private ulong m_FailMVPPlayerAccountID; // 0x4D0
	private bool m_HasUpdateTeammateInfo; // 0x4D8
	protected List<TeammateStats> m_TeammatsStatsList; // 0x4E0
	protected List<TeammateStats> m_OpponentsStatsList; // 0x4E8
	private MacthAchievementItem.ReplayMatchAchievementItemData achievementData; // 0x4F0
	protected UIQuickMatchController m_QuickMatchController; // 0x4F8
	private UICommonGuideController m_CommonGuideCtrl; // 0x500
	private UIHudRankingTipsBubbleController m_RankingTipsCtrl; // 0x508

	// Properties
	protected ulong WinMVPPlayerAccountID { get; set; }
	protected ulong FailMVPPlayerAccountID { get; set; }

	// Methods

	// RVA: 0x24E9B10 Offset: 0x24E9B10 VA: 0x24E9B10
	public static ResourceID GetResourceID() { }

	// RVA: 0x24E9BBC Offset: 0x24E9BBC VA: 0x24E9BBC
	protected ulong get_WinMVPPlayerAccountID() { }

	// RVA: 0x24E9C1C Offset: 0x24E9C1C VA: 0x24E9C1C
	protected void set_WinMVPPlayerAccountID(ulong value) { }

	// RVA: 0x24E9C84 Offset: 0x24E9C84 VA: 0x24E9C84
	protected ulong get_FailMVPPlayerAccountID() { }

	// RVA: 0x24E9CE4 Offset: 0x24E9CE4 VA: 0x24E9CE4
	protected void set_FailMVPPlayerAccountID(ulong value) { }

	// RVA: 0x24E9D4C Offset: 0x24E9D4C VA: 0x24E9D4C
	protected void UpdateLeftTeamCustomIcon(ResourceID spriteID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x24E9E5C Offset: 0x24E9E5C VA: 0x24E9E5C
	protected void UpdateRightTeamCustomIcon(ResourceID spriteID, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x24E9F6C Offset: 0x24E9F6C VA: 0x24E9F6C
	protected void RepositionScoreWidth() { }

	// RVA: 0x24EA290 Offset: 0x24EA290 VA: 0x24EA290 Slot: 136
	protected virtual bool UseLongTeamList() { }

	// RVA: 0x24EA394 Offset: 0x24EA394 VA: 0x24EA394 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24EB1AC Offset: 0x24EB1AC VA: 0x24EB1AC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x24EB210 Offset: 0x24EB210 VA: 0x24EB210 Slot: 104
	protected override void ShowInFrontEndScene() { }

	// RVA: 0x24EB2B0 Offset: 0x24EB2B0 VA: 0x24EB2B0 Slot: 128
	protected override void OnShowAvatarInfoUI() { }

	// RVA: 0x24EB3E0 Offset: 0x24EB3E0 VA: 0x24EB3E0 Slot: 124
	protected override void OnChangePageType() { }

	// RVA: 0x24EB6F0 Offset: 0x24EB6F0 VA: 0x24EB6F0
	private void UpdateFakeLikes(uint rank, uint kills) { }

	// RVA: 0x24EB7A0 Offset: 0x24EB7A0 VA: 0x24EB7A0 Slot: 137
	protected virtual void UpdateInfoTitles() { }

	[IteratorStateMachine]
	// RVA: 0x24EBCB4 Offset: 0x24EBCB4 VA: 0x24EBCB4
	private IEnumerator DelayCallUpdateBotGameFakeLike(List<TeammateStats> teammates, List<TeammateStats> enemies, MatchStats stats) { }

	// RVA: 0x24EBDC8 Offset: 0x24EBDC8 VA: 0x24EBDC8
	private void UpdateBotGameFakeLike(List<TeammateStats> teammates, List<TeammateStats> enemies, MatchStats stats) { }

	// RVA: 0x24EBF48 Offset: 0x24EBF48 VA: 0x24EBF48
	private bool AlreadyHasTeammateLike(List<TeammateStats> teammates) { }

	// RVA: 0x24EC12C Offset: 0x24EC12C VA: 0x24EC12C Slot: 125
	protected override void RefreshDetailUI(MatchStats stats) { }

	// RVA: 0x24ECE78 Offset: 0x24ECE78 VA: 0x24ECE78 Slot: 126
	protected override void OnShowDetailUI(bool show) { }

	// RVA: 0x24ED384 Offset: 0x24ED384 VA: 0x24ED384 Slot: 138
	protected virtual void SetPageTypeAnim(bool show) { }

	// RVA: 0x24ED52C Offset: 0x24ED52C VA: 0x24ED52C Slot: 105
	protected override void ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24ED8AC Offset: 0x24ED8AC VA: 0x24ED8AC Slot: 122
	protected override int[] GetInfoTypes() { }

	// RVA: 0x24EDA28 Offset: 0x24EDA28 VA: 0x24EDA28 Slot: 123
	protected override int[] GetInfoTypesData() { }

	// RVA: 0x24EDAE0 Offset: 0x24EDAE0 VA: 0x24EDAE0 Slot: 139
	protected virtual void UpdateMVPInfo(List<TeammateStats> players, bool win, bool needSetMVPPlayer, bool show = false) { }

	// RVA: 0x24EDCE4 Offset: 0x24EDCE4 VA: 0x24EDCE4 Slot: 140
	protected virtual Transform GetItemTransform(bool localTeam, int index) { }

	// RVA: 0x24EDFFC Offset: 0x24EDFFC VA: 0x24EDFFC
	private MHDHIJFMCHE GetGroupMode() { }

	// RVA: 0x24EE100 Offset: 0x24EE100 VA: 0x24EE100 Slot: 133
	protected override bool CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN playerID) { }

	// RVA: 0x24EC464 Offset: 0x24EC464 VA: 0x24EC464
	private void UpdateTeamInfo(MatchStats stats) { }

	// RVA: 0x24EE8A4 Offset: 0x24EE8A4 VA: 0x24EE8A4
	private void UpdateClanInfo(MatchStats state) { }

	// RVA: 0x24EEEEC Offset: 0x24EEEEC VA: 0x24EEEEC
	private BriefClanInfo GetMyTeamBriefClanInfo(MatchStats stats) { }

	// RVA: 0x24EF0DC Offset: 0x24EF0DC VA: 0x24EF0DC
	private BriefClanInfo GetOpTeamBriefClanInfo(MatchStats stats) { }

	// RVA: 0x24EF2CC Offset: 0x24EF2CC VA: 0x24EF2CC Slot: 141
	protected virtual void UpdateTeammateInfo(bool localTeam, List<TeammateStats> players) { }

	// RVA: 0x24EF8E4 Offset: 0x24EF8E4 VA: 0x24EF8E4 Slot: 142
	protected virtual bool IsSelfShowSreakWin() { }

	// RVA: 0x24EF944 Offset: 0x24EF944 VA: 0x24EF944 Slot: 143
	protected virtual bool IsOpponentShowSreakWin() { }

	// RVA: 0x24EF9A4 Offset: 0x24EF9A4 VA: 0x24EF9A4 Slot: 144
	protected virtual bool IsShowBlockBtn() { }

	// RVA: 0x24EFA00 Offset: 0x24EFA00 VA: 0x24EFA00
	private void OnClickReportBtn() { }

	// RVA: 0x24EFF20 Offset: 0x24EFF20 VA: 0x24EFF20
	private void OnClickAddFriendBtn() { }

	// RVA: 0x24F0298 Offset: 0x24F0298 VA: 0x24F0298
	protected void OnClickLikeBtn() { }

	// RVA: 0x24F04F0 Offset: 0x24F04F0 VA: 0x24F04F0
	private void OnClickBlockBtn() { }

	// RVA: 0x24ED160 Offset: 0x24ED160 VA: 0x24ED160
	protected void InitRewardBtnGrid() { }

	// RVA: 0x24ED75C Offset: 0x24ED75C VA: 0x24ED75C
	private void SetBlockBtnActive(bool show) { }

	// RVA: 0x24F07C8 Offset: 0x24F07C8 VA: 0x24F07C8
	private void ShowBlockGuideTips(UiReportCheatSentContext ctx) { }

	// RVA: 0x24EFD78 Offset: 0x24EFD78 VA: 0x24EFD78
	private void ExchangeBtnIndex(Transform showBtn, Transform hideBtn) { }

	// RVA: 0x24EB064 Offset: 0x24EB064 VA: 0x24EB064
	private void ResetHQPageSwtichIconState() { }

	// RVA: 0x24EE30C Offset: 0x24EE30C VA: 0x24EE30C
	private void SwapDefaultIcon() { }

	// RVA: 0x24ED420 Offset: 0x24ED420 VA: 0x24ED420
	public void SetPageTypeValue(UIHudTeamBattleMatchResultController.AnimPageTypes pageType) { }

	[IteratorStateMachine]
	// RVA: 0x24F09DC Offset: 0x24F09DC VA: 0x24F09DC Slot: 111
	protected override IEnumerator PlayDataToNormalChangeAnim() { }

	[IteratorStateMachine]
	// RVA: 0x24F0A90 Offset: 0x24F0A90 VA: 0x24F0A90 Slot: 112
	protected override IEnumerator PlayNormalToDataChangeAnim() { }

	// RVA: 0x24F0B44 Offset: 0x24F0B44 VA: 0x24F0B44 Slot: 110
	protected override bool SaveReplay() { }

	// RVA: 0x24F0C50 Offset: 0x24F0C50 VA: 0x24F0C50 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x24F0CD0 Offset: 0x24F0CD0 VA: 0x24F0CD0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x24F0E60 Offset: 0x24F0E60 VA: 0x24F0E60 Slot: 108
	protected override void OnClickNextBtn() { }

	// RVA: 0x24F1240 Offset: 0x24F1240 VA: 0x24F1240
	private void ShowQuickMatchGuide() { }

	// RVA: 0x24F15D4 Offset: 0x24F15D4 VA: 0x24F15D4
	private void OnMatchMakingHide() { }

	// RVA: 0x24F16AC Offset: 0x24F16AC VA: 0x24F16AC
	private void OnAnimEvent(string data) { }

	// RVA: 0x24F1770 Offset: 0x24F1770 VA: 0x24F1770
	private void ShowSelfBadgeVFX() { }

	// RVA: 0x24ECC54 Offset: 0x24ECC54 VA: 0x24ECC54
	private void ShowGroupMedals(uint[] groupMedals) { }

	// RVA: 0x24F1888 Offset: 0x24F1888 VA: 0x24F1888
	private UIHUDFeedbackGroupItemController GetFeedBackItem() { }

	// RVA: 0x24F197C Offset: 0x24F197C VA: 0x24F197C
	private void OnShowFeedbackEndIcon() { }

	// RVA: 0x24F0F48 Offset: 0x24F0F48 VA: 0x24F0F48
	private void RefreshRankingTipsBubble() { }

	// RVA: 0x24F1B10 Offset: 0x24F1B10 VA: 0x24F1B10
	public void .ctor() { }

	// RVA: 0x24F1BC8 Offset: 0x24F1BC8 VA: 0x24F1BC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24F1BD0 Offset: 0x24F1BD0 VA: 0x24F1BD0
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x24F1BD8 Offset: 0x24F1BD8 VA: 0x24F1BD8
	public void <>iFixBaseProxy_ShowInFrontEndScene() { }

	// RVA: 0x24F1BE0 Offset: 0x24F1BE0 VA: 0x24F1BE0
	public void <>iFixBaseProxy_OnShowAvatarInfoUI() { }

	// RVA: 0x24F1BE8 Offset: 0x24F1BE8 VA: 0x24F1BE8
	public void <>iFixBaseProxy_OnChangePageType() { }

	// RVA: 0x24F1BF0 Offset: 0x24F1BF0 VA: 0x24F1BF0
	public void <>iFixBaseProxy_RefreshDetailUI(MatchStats P0) { }

	// RVA: 0x24F1BF8 Offset: 0x24F1BF8 VA: 0x24F1BF8
	public void <>iFixBaseProxy_OnShowDetailUI(bool P0) { }

	// RVA: 0x24F1C00 Offset: 0x24F1C00 VA: 0x24F1C00
	public void <>iFixBaseProxy_ShowInFrontEndUpdateBtn() { }

	// RVA: 0x24F1C08 Offset: 0x24F1C08 VA: 0x24F1C08
	public int[] <>iFixBaseProxy_GetInfoTypes() { }

	// RVA: 0x24F1C10 Offset: 0x24F1C10 VA: 0x24F1C10
	public int[] <>iFixBaseProxy_GetInfoTypesData() { }

	// RVA: 0x24F1C18 Offset: 0x24F1C18 VA: 0x24F1C18
	public bool <>iFixBaseProxy_CheckIsWinTeamPlayerForSpectator(HMGPJFPFGNN P0) { }

	// RVA: 0x24F1C4C Offset: 0x24F1C4C VA: 0x24F1C4C
	public IEnumerator <>iFixBaseProxy_PlayDataToNormalChangeAnim() { }

	// RVA: 0x24F1C54 Offset: 0x24F1C54 VA: 0x24F1C54
	public IEnumerator <>iFixBaseProxy_PlayNormalToDataChangeAnim() { }

	// RVA: 0x24F1C5C Offset: 0x24F1C5C VA: 0x24F1C5C
	public bool <>iFixBaseProxy_SaveReplay() { }

	// RVA: 0x24F1C64 Offset: 0x24F1C64 VA: 0x24F1C64
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x24F1C6C Offset: 0x24F1C6C VA: 0x24F1C6C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x24F1C74 Offset: 0x24F1C74 VA: 0x24F1C74
	public void <>iFixBaseProxy_OnClickNextBtn() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCallUpdateBotGameFakeLike>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17924
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUGCTeamBattleMatchResultController <>4__this; // 0x20
	public List<TeammateStats> teammates; // 0x28
	public List<TeammateStats> enemies; // 0x30
	public MatchStats stats; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24F1C7C Offset: 0x24F1C7C VA: 0x24F1C7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24F1CA8 Offset: 0x24F1CA8 VA: 0x24F1CA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24F1CAC Offset: 0x24F1CAC VA: 0x24F1CAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24F1D84 Offset: 0x24F1D84 VA: 0x24F1D84 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24F1D8C Offset: 0x24F1D8C VA: 0x24F1D8C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24F1DCC Offset: 0x24F1DCC VA: 0x24F1DCC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayDataToNormalChangeAnim>d__65 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17925
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUGCTeamBattleMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24F1DD4 Offset: 0x24F1DD4 VA: 0x24F1DD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24F1E00 Offset: 0x24F1E00 VA: 0x24F1E00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24F1E04 Offset: 0x24F1E04 VA: 0x24F1E04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24F20DC Offset: 0x24F20DC VA: 0x24F20DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24F20E4 Offset: 0x24F20E4 VA: 0x24F20E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24F2124 Offset: 0x24F2124 VA: 0x24F2124 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayNormalToDataChangeAnim>d__66 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17926
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUGCTeamBattleMatchResultController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24F212C Offset: 0x24F212C VA: 0x24F212C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24F2158 Offset: 0x24F2158 VA: 0x24F2158 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24F215C Offset: 0x24F215C VA: 0x24F215C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24F2434 Offset: 0x24F2434 VA: 0x24F2434 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24F243C Offset: 0x24F243C VA: 0x24F243C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24F247C Offset: 0x24F247C VA: 0x24F247C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
