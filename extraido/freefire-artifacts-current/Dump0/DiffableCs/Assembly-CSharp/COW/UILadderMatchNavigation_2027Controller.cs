// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchNavigation_2027Controller : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 17309
{

	// Fields
	private string SeasonReplayGuideKEY_BR; // 0x150
	private string SeasonReplayGuideKEY_CS; // 0x158
	private LadderMatchNavigation_2027View m_View; // 0x160
	private UIModelLadderMatch m_ModelLadderBR; // 0x168
	private UIModelCSLadderMatch m_ModelLadderCS; // 0x170
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0x178
	private UIModelHippoCrisisLadderMatch m_ModelLadderHippoCrisis; // 0x180
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournament; // 0x188
	private UIModelInventory m_ModelInventory; // 0x190
	private UIModelWeaponPower m_ModelWeaponPower; // 0x198
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x1A0
	private UIModelAvatar m_ModelAvatar; // 0x1A8
	private UIModelBooyahPass m_ModelBooyahPass; // 0x1B0
	private UIModelUser m_ModelUser; // 0x1B8
	private UIModelSeasonYear m_ModelSeasonYear; // 0x1C0
	private GameObject m_MedalBgUIFX; // 0x1C8
	private ResourceID m_MedalBgUIFXRes; // 0x1D0
	private UILadderMatchRankMainController m_RankMainCtrl; // 0x1D8
	private UILadderMatchSpecialModeRankMainController m_SpecialModeRankMainCtrl; // 0x1E0
	private UILadderMatchLeaderboardController m_LadderBoardCtrl; // 0x1E8
	private UILadderMatchSeasonSwitch_2027Controller m_SeasonSwtichCtrl; // 0x1F0
	private UILadderMatchTopTab_2027Controller m_TabCtrl; // 0x1F8
	private List<StandardTopTabItemViewData> m_TopTabDataList; // 0x200
	private bool m_HideToggleButton; // 0x208
	private bool m_IsFirstOpen; // 0x209
	private UILadderMatchNavigation_2027Controller.RankTypeTab m_RankTypeTab; // 0x20C
	private bool m_HasPreviewAvatarCreated; // 0x210
	private UIWidget m_CurrentPreviewWidget; // 0x218
	private NDBAPALGBFN m_ChosenGameMode; // 0x220
	private JAOINJHFCPM m_ChosenMatchMode; // 0x224
	private bool isBRWinPassOpen; // 0x228
	private bool isCSWinPassOpen; // 0x229
	private bool m_IsModelAndViewInit; // 0x22A
	private UIPopMenuSmallControler m_PopMenu; // 0x230
	private UILadderMatchNavigation_2027Controller.EPageType m_PageType; // 0x238
	private UITipsNormalController m_HistoryTipsCtrl; // 0x240
	private UITipsNormalController m_SeasonYearTipsCtrl; // 0x248
	private UITipsNormalController m_RankExchangeMallTipsCtrl; // 0x250
	private UICSPeakTournamentController m_PeakCSRankCtrl; // 0x258
	private AutoPopup m_AutoPopup; // 0x260
	public static List<Type> InterestedModels; // 0x0

	// Methods

	// RVA: 0x21BBE60 Offset: 0x21BBE60 VA: 0x21BBE60
	public static ResourceID GetResourceID() { }

	// RVA: 0x21BBF14 Offset: 0x21BBF14 VA: 0x21BBF14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21BD960 Offset: 0x21BD960 VA: 0x21BD960
	public static void BeforeInit() { }

	// RVA: 0x21BDB68 Offset: 0x21BDB68 VA: 0x21BDB68 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x21BDCCC Offset: 0x21BDCCC VA: 0x21BDCCC Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x21BDD2C Offset: 0x21BDD2C VA: 0x21BDD2C Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x21BDD94 Offset: 0x21BDD94 VA: 0x21BDD94 Slot: 96
	protected override bool NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x21BCB50 Offset: 0x21BCB50 VA: 0x21BCB50
	private void InitRankTypeTab() { }

	// RVA: 0x21BDF10 Offset: 0x21BDF10 VA: 0x21BDF10
	private void OnBRTabClick() { }

	// RVA: 0x21BE07C Offset: 0x21BE07C VA: 0x21BE07C
	private void OnCSTabClick() { }

	// RVA: 0x21BDDF0 Offset: 0x21BDDF0 VA: 0x21BDDF0
	private void SelectRankTypeTab(UILadderMatchNavigation_2027Controller.RankTypeTab rankTypeTab) { }

	// RVA: 0x21BE0F0 Offset: 0x21BE0F0 VA: 0x21BE0F0
	private void RefreshRankTypeTab() { }

	// RVA: 0x21BE1A8 Offset: 0x21BE1A8 VA: 0x21BE1A8
	private StandardTopTabItemViewData CreateCSPeakRankTab() { }

	// RVA: 0x21BCCB4 Offset: 0x21BCCB4 VA: 0x21BCCB4
	private void CreateTopTap() { }

	// RVA: 0x21BE5C8 Offset: 0x21BE5C8 VA: 0x21BE5C8
	private void SelectTopTabByMatchMode(JAOINJHFCPM matchMode) { }

	// RVA: 0x21BE720 Offset: 0x21BE720 VA: 0x21BE720
	private bool IsMatchTopTab(StandardTopTabItemViewData tabData, JAOINJHFCPM matchMode) { }

	// RVA: 0x21BE80C Offset: 0x21BE80C VA: 0x21BE80C
	private void OnClickClose() { }

	[IteratorStateMachine]
	// RVA: 0x21BE8CC Offset: 0x21BE8CC VA: 0x21BE8CC
	private IEnumerator InitDelay() { }

	// RVA: 0x21BC68C Offset: 0x21BC68C VA: 0x21BC68C
	private void InitModelAndView() { }

	// RVA: 0x21BE980 Offset: 0x21BE980 VA: 0x21BE980
	private void ShowNewBieLadderGuide() { }

	// RVA: 0x21BEB7C Offset: 0x21BEB7C VA: 0x21BEB7C
	private void TryShowRankYearGuide() { }

	// RVA: 0x21BEDD0 Offset: 0x21BEDD0 VA: 0x21BEDD0
	private bool IsOtherRankPageGuideShowing() { }

	// RVA: 0x21BEEB8 Offset: 0x21BEEB8 VA: 0x21BEEB8
	public void OnBtnRankMissionClick() { }

	// RVA: 0x21BF124 Offset: 0x21BF124 VA: 0x21BF124 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x21BF66C Offset: 0x21BF66C VA: 0x21BF66C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x21BF714 Offset: 0x21BF714 VA: 0x21BF714
	private void OnLadderMatchLeaderboardBtnClick() { }

	// RVA: 0x21BDF84 Offset: 0x21BDF84 VA: 0x21BDF84
	private void SetData(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x21C0278 Offset: 0x21C0278 VA: 0x21C0278
	private void SetNormalData(JAOINJHFCPM matchMode) { }

	// RVA: 0x21C05CC Offset: 0x21C05CC VA: 0x21C05CC
	private void RefreshSeasonMiniInfoCtrlView() { }

	// RVA: 0x21C040C Offset: 0x21C040C VA: 0x21C040C
	private void RefreshNormalMainPageView() { }

	// RVA: 0x21C0DE4 Offset: 0x21C0DE4 VA: 0x21C0DE4
	private void RefreshRightBtnView() { }

	[IteratorStateMachine]
	// RVA: 0x21C166C Offset: 0x21C166C VA: 0x21C166C
	private IEnumerator ShowSeasonReplayGuide(JAOINJHFCPM matchMode) { }

	// RVA: 0x21C1738 Offset: 0x21C1738 VA: 0x21C1738
	private void OnBtnJmpToLeaderboardClick() { }

	// RVA: 0x21C1BE4 Offset: 0x21C1BE4 VA: 0x21C1BE4
	public void OnBtnHistoryClick() { }

	// RVA: 0x21C22D0 Offset: 0x21C22D0 VA: 0x21C22D0
	private void OnBtnSeasonYearClick() { }

	// RVA: 0x21C256C Offset: 0x21C256C VA: 0x21C256C
	private void SendNextGuide() { }

	// RVA: 0x21C2758 Offset: 0x21C2758 VA: 0x21C2758
	private void OnBtnShareEvent(object[] data) { }

	// RVA: 0x21C27C0 Offset: 0x21C27C0 VA: 0x21C27C0
	private void OnBtnShareClick() { }

	// RVA: 0x21C2DE4 Offset: 0x21C2DE4 VA: 0x21C2DE4
	private void OnBtnSeasonReplayClick() { }

	// RVA: 0x21C3080 Offset: 0x21C3080 VA: 0x21C3080 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x21C353C Offset: 0x21C353C VA: 0x21C353C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x21C0878 Offset: 0x21C0878 VA: 0x21C0878
	private void SetSeasonCdnBg() { }

	// RVA: 0x21C404C Offset: 0x21C404C VA: 0x21C404C
	private void RefreshCertificationSeasonBg() { }

	// RVA: 0x21C3CFC Offset: 0x21C3CFC VA: 0x21C3CFC
	private void RefreshMedalBgUIFX(string bgUrl) { }

	// RVA: 0x21C4360 Offset: 0x21C4360 VA: 0x21C4360
	private Transform GetMedalBgUIFXHolder(ResourceID fxRes) { }

	// RVA: 0x21C4184 Offset: 0x21C4184 VA: 0x21C4184
	private ResourceID GetMedalBgUIFXRes(string bgUrl) { }

	// RVA: 0x21C3A24 Offset: 0x21C3A24 VA: 0x21C3A24
	public static string GetSeasonBackgroundUrl(JAOINJHFCPM matchMode, bool isSeasonSwitchPage = false) { }

	// RVA: 0x21C4718 Offset: 0x21C4718 VA: 0x21C4718
	private void RefreshHistoryTips() { }

	// RVA: 0x21C47F8 Offset: 0x21C47F8 VA: 0x21C47F8
	private void RefreshSeasonYearRedPoint() { }

	// RVA: 0x21C09D0 Offset: 0x21C09D0 VA: 0x21C09D0
	private bool IsSpecialModeRankMainMode() { }

	// RVA: 0x21C4B04 Offset: 0x21C4B04 VA: 0x21C4B04
	private void EnsureCurrentRankMainController() { }

	// RVA: 0x21C144C Offset: 0x21C144C VA: 0x21C144C
	private void ShowCurrentRankMainController() { }

	// RVA: 0x21C4E34 Offset: 0x21C4E34 VA: 0x21C4E34
	private void HideAllRankMainControllers() { }

	// RVA: 0x21C4FA0 Offset: 0x21C4FA0 VA: 0x21C4FA0
	private void RefreshCurrentRankMainToggleAndStartBtnView() { }

	// RVA: 0x21C5134 Offset: 0x21C5134 VA: 0x21C5134
	private void RefreshCurrentRankMainPage() { }

	// RVA: 0x21C25CC Offset: 0x21C25CC VA: 0x21C25CC
	private void ShowCurrentRankMainGuide() { }

	// RVA: 0x21C2C60 Offset: 0x21C2C60 VA: 0x21C2C60
	private EShareLadderIconType GetCurrentShareLadderIconType() { }

	// RVA: 0x21C33A8 Offset: 0x21C33A8 VA: 0x21C33A8
	private void BeforeCurrentRankMainScreenshot() { }

	// RVA: 0x21C36DC Offset: 0x21C36DC VA: 0x21C36DC
	private void AfterCurrentRankMainScreenshot() { }

	// RVA: 0x21C53E8 Offset: 0x21C53E8 VA: 0x21C53E8
	private void ShowCurrentRankMainSeasonHeaderScreenshotState(bool value) { }

	// RVA: 0x21C559C Offset: 0x21C559C VA: 0x21C559C Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x21C56A0 Offset: 0x21C56A0 VA: 0x21C56A0
	private void ShowAvatarPreview(bool needShowAnim = false) { }

	// RVA: 0x21C2B24 Offset: 0x21C2B24 VA: 0x21C2B24
	private bool PrepareCurrentModePreviewForShare() { }

	// RVA: 0x21C3870 Offset: 0x21C3870 VA: 0x21C3870
	private bool EnsurePreviewReady(UIWidget previewWidget, bool keepVisible, bool needShowAnim) { }

	// RVA: 0x21C5350 Offset: 0x21C5350 VA: 0x21C5350
	private void OnPeriodicPreviewRequested(UIWidget previewWidget) { }

	// RVA: 0x21C5A50 Offset: 0x21C5A50 VA: 0x21C5A50
	private void MovePreviewToWidget(UIWidget previewWidget) { }

	// RVA: 0x21BF514 Offset: 0x21BF514 VA: 0x21BF514
	private void HideLazyPreview() { }

	// RVA: 0x21C31EC Offset: 0x21C31EC VA: 0x21C31EC
	private void ShowPreviewForScreenshot() { }

	// RVA: 0x21BD718 Offset: 0x21BD718 VA: 0x21BD718
	private void SetNewSeasonIconShowKey() { }

	// RVA: 0x21BD544 Offset: 0x21BD544 VA: 0x21BD544
	private void SetSeasonYearBtnView() { }

	// RVA: 0x21C5C44 Offset: 0x21C5C44 VA: 0x21C5C44
	private bool IsSeasonOpen() { }

	// RVA: 0x21C4598 Offset: 0x21C4598 VA: 0x21C4598
	private static string GetCdnUrlSeasonBg(JAOINJHFCPM matchMode) { }

	// RVA: 0x21C5D30 Offset: 0x21C5D30 VA: 0x21C5D30
	public void ShowScreenShotComponent(bool value) { }

	// RVA: 0x21C6760 Offset: 0x21C6760 VA: 0x21C6760
	private void OnScreenshotStart() { }

	// RVA: 0x21C67C4 Offset: 0x21C67C4 VA: 0x21C67C4
	private void OnScreenshotFinish() { }

	// RVA: 0x21C6828 Offset: 0x21C6828 VA: 0x21C6828
	private void OnExchangMallBtnClick() { }

	// RVA: 0x21C6AFC Offset: 0x21C6AFC VA: 0x21C6AFC
	private void OnExchangMallTokenClick() { }

	// RVA: 0x21C6928 Offset: 0x21C6928 VA: 0x21C6928
	private void OnGotoMallExchangeLadderReward() { }

	// RVA: 0x21C6BFC Offset: 0x21C6BFC VA: 0x21C6BFC
	private void OnClickSelectGameMode() { }

	// RVA: 0x21C7014 Offset: 0x21C7014 VA: 0x21C7014
	private void OnSelectBR() { }

	// RVA: 0x21C7168 Offset: 0x21C7168 VA: 0x21C7168
	private void OnSelectCS() { }

	// RVA: 0x21C72BC Offset: 0x21C72BC VA: 0x21C72BC
	private void OnSelectRank() { }

	// RVA: 0x21C7334 Offset: 0x21C7334 VA: 0x21C7334
	private void OnSelectHippoCrisis() { }

	// RVA: 0x21C7488 Offset: 0x21C7488 VA: 0x21C7488
	private void OnSelectPeakCSRank() { }

	// RVA: 0x21C0A3C Offset: 0x21C0A3C VA: 0x21C0A3C
	private void ShowCSPeakRankView() { }

	// RVA: 0x21C6520 Offset: 0x21C6520 VA: 0x21C6520
	private void RefreshCSPeakLeaderboardBtn() { }

	// RVA: 0x21BF9A4 Offset: 0x21BF9A4 VA: 0x21BF9A4
	private void HideCSPeakRewardView() { }

	// RVA: 0x21C75D4 Offset: 0x21C75D4 VA: 0x21C75D4
	private void OnSelectLW() { }

	// RVA: 0x21C7738 Offset: 0x21C7738 VA: 0x21C7738
	private void OnSelectGameMode(UiLaddermatchOnSelectGamemodeContext ctx) { }

	// RVA: 0x21C77A8 Offset: 0x21C77A8 VA: 0x21C77A8 Slot: 119
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21C7B2C Offset: 0x21C7B2C VA: 0x21C7B2C Slot: 120
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21BFB3C Offset: 0x21BFB3C VA: 0x21BFB3C
	private void CancelSeasonEndCountDown() { }

	// RVA: 0x21C7CA8 Offset: 0x21C7CA8 VA: 0x21C7CA8
	private void OnSeasonEndCountDownFinished(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x21BFCC8 Offset: 0x21BFCC8 VA: 0x21BFCC8
	private bool CheckIsSeasonSwitchState() { }

	// RVA: 0x21BFEC8 Offset: 0x21BFEC8 VA: 0x21BFEC8
	private void SetSeasonSwitchView(bool loadCtrl = true) { }

	// RVA: 0x21C7D30 Offset: 0x21C7D30 VA: 0x21C7D30
	public void .ctor() { }

	// RVA: 0x21C7E90 Offset: 0x21C7E90 VA: 0x21C7E90
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x21C8480 Offset: 0x21C8480 VA: 0x21C8480
	private void <CreateCSPeakRankTab>b__55_0() { }

	[CompilerGenerated]
	// RVA: 0x21C8484 Offset: 0x21C8484 VA: 0x21C8484
	private void <CreateTopTap>b__56_0() { }

	[CompilerGenerated]
	// RVA: 0x21C84FC Offset: 0x21C84FC VA: 0x21C84FC
	private void <CreateTopTap>b__56_1() { }

	[CompilerGenerated]
	// RVA: 0x21C8500 Offset: 0x21C8500 VA: 0x21C8500
	private void <CreateTopTap>b__56_2() { }

	[CompilerGenerated]
	// RVA: 0x21C8504 Offset: 0x21C8504 VA: 0x21C8504
	private void <ShowNewBieLadderGuide>b__62_0() { }

	// RVA: 0x21C8564 Offset: 0x21C8564 VA: 0x21C8564
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21C856C Offset: 0x21C856C VA: 0x21C856C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x21C8574 Offset: 0x21C8574 VA: 0x21C8574
	public bool <>iFixBaseProxy_NeedRecoverPreviewOnNavigationShowed() { }

	// RVA: 0x21C857C Offset: 0x21C857C VA: 0x21C857C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x21C8584 Offset: 0x21C8584 VA: 0x21C8584
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x21C858C Offset: 0x21C858C VA: 0x21C858C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21C8594 Offset: 0x21C8594 VA: 0x21C8594
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x21C859C Offset: 0x21C859C VA: 0x21C859C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPageType // TypeDefIndex: 17303
{

	// Fields
	public int value__; // 0x0
	public const UILadderMatchNavigation_2027Controller.EPageType Normal = 0;
	public const UILadderMatchNavigation_2027Controller.EPageType SeasonSwitch = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum RankTypeTab // TypeDefIndex: 17304
{

	// Fields
	public int value__; // 0x0
	public const UILadderMatchNavigation_2027Controller.RankTypeTab BR = 0;
	public const UILadderMatchNavigation_2027Controller.RankTypeTab CS = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17305
{

	// Fields
	public static readonly UILadderMatchNavigation_2027Controller.<>c <>9; // 0x0
	public static Action <>9__55_1; // 0x8

	// Methods

	// RVA: 0x21C85A4 Offset: 0x21C85A4 VA: 0x21C85A4
	private static void .cctor() { }

	// RVA: 0x21C8608 Offset: 0x21C8608 VA: 0x21C8608
	public void .ctor() { }

	// RVA: 0x21C8610 Offset: 0x21C8610 VA: 0x21C8610
	internal void <CreateCSPeakRankTab>b__55_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 17306
{

	// Fields
	public UILadderMatchNavigation_2027Controller <>4__this; // 0x10
	public JAOINJHFCPM matchMode; // 0x18

	// Methods

	// RVA: 0x21C86D0 Offset: 0x21C86D0 VA: 0x21C86D0
	public void .ctor() { }

	// RVA: 0x21C86D8 Offset: 0x21C86D8 VA: 0x21C86D8
	internal bool <SelectTopTabByMatchMode>b__0(StandardTopTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDelay>d__60 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17307
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILadderMatchNavigation_2027Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x21C86FC Offset: 0x21C86FC VA: 0x21C86FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x21C8728 Offset: 0x21C8728 VA: 0x21C8728 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21C872C Offset: 0x21C872C VA: 0x21C872C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21C899C Offset: 0x21C899C VA: 0x21C899C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21C89A4 Offset: 0x21C89A4 VA: 0x21C89A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21C89E4 Offset: 0x21C89E4 VA: 0x21C89E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSeasonReplayGuide>d__74 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17308
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public JAOINJHFCPM matchMode; // 0x20
	public UILadderMatchNavigation_2027Controller <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x21C89EC Offset: 0x21C89EC VA: 0x21C89EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x21C8A18 Offset: 0x21C8A18 VA: 0x21C8A18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21C8A1C Offset: 0x21C8A1C VA: 0x21C8A1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21C8D64 Offset: 0x21C8D64 VA: 0x21C8D64 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21C8D6C Offset: 0x21C8D6C VA: 0x21C8D6C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21C8DAC Offset: 0x21C8DAC VA: 0x21C8DAC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
