// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchNavigationController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 17302
{

	// Fields
	private string SeasonReplayGuideKEY_BR; // 0x150
	private string SeasonReplayGuideKEY_CS; // 0x158
	private LadderMatchNavigationView m_View; // 0x160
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
	private UILadderMatchSeasonMiniInfoController m_SeasonMiniInfoCtrl; // 0x1C8
	private UILadderMatchLeaderboardController m_LadderBoardCtrl; // 0x1D0
	private UILadderMatchNavigationController.RewardExhitbitEasyList m_RewardEasyList; // 0x1D8
	private UILadderMatchSeasonSwitchController m_SeasonSwtichCtrl; // 0x1E0
	private UILadderMatchTopTabController m_TabCtrl; // 0x1E8
	private List<StandardTopTabItemViewData> m_TopTabDataList; // 0x1F0
	private bool m_HideToggleButton; // 0x1F8
	private bool m_IsFirstOpen; // 0x1F9
	private NDBAPALGBFN m_ChosenGameMode; // 0x1FC
	private JAOINJHFCPM m_ChosenMatchMode; // 0x200
	private bool isBRWinPassOpen; // 0x204
	private bool isCSWinPassOpen; // 0x205
	private bool m_IsModelAndViewInit; // 0x206
	private UIPopMenuSmallControler m_PopMenu; // 0x208
	private UILadderMatchNavigationController.EPageType m_PageType; // 0x210
	private UITipsNormalController m_HistoryTipsCtrl; // 0x218
	private UITipsNormalController m_RankRewardTipsCtrl; // 0x220
	private UITipsNormalController m_SeasonYearTipsCtrl; // 0x228
	private UITipsNormalController m_RankExchangeMallTipsCtrl; // 0x230
	private UICSPeakTournamentController m_PeakCSRankCtrl; // 0x238
	private AutoPopup m_AutoPopup; // 0x240
	private Vector3 m_BooyahpassBtnPos; // 0x248
	private const uint BOOYAHPASSICONOFFSET = 24;
	public static List<Type> InterestedModels; // 0x0

	// Methods

	// RVA: 0x21AE9FC Offset: 0x21AE9FC VA: 0x21AE9FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x21AEAA8 Offset: 0x21AEAA8 VA: 0x21AEAA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21B0618 Offset: 0x21B0618 VA: 0x21B0618
	public static void BeforeInit() { }

	// RVA: 0x21B0820 Offset: 0x21B0820 VA: 0x21B0820 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x21B0884 Offset: 0x21B0884 VA: 0x21B0884 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x21B08E4 Offset: 0x21B08E4 VA: 0x21B08E4 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x21B094C Offset: 0x21B094C VA: 0x21B094C
	private StandardTopTabItemViewData CreateCSPeakRankTab() { }

	// RVA: 0x21AF88C Offset: 0x21AF88C VA: 0x21AF88C
	private void CreateTopTap() { }

	// RVA: 0x21B0D6C Offset: 0x21B0D6C VA: 0x21B0D6C
	private void SelectTopTabByMatchMode(JAOINJHFCPM matchMode) { }

	// RVA: 0x21B0EBC Offset: 0x21B0EBC VA: 0x21B0EBC
	private void OnClickClose() { }

	// RVA: 0x21B0F7C Offset: 0x21B0F7C VA: 0x21B0F7C
	private void InitViewData() { }

	[IteratorStateMachine]
	// RVA: 0x21B10A0 Offset: 0x21B10A0 VA: 0x21B10A0
	private IEnumerator InitDelay() { }

	// RVA: 0x21AF3C8 Offset: 0x21AF3C8 VA: 0x21AF3C8
	private void InitModelAndView() { }

	// RVA: 0x21B117C Offset: 0x21B117C VA: 0x21B117C
	private void ShowNewBieLadderGuide() { }

	// RVA: 0x21B1430 Offset: 0x21B1430 VA: 0x21B1430
	public void OnBtnRankMissionClick() { }

	// RVA: 0x21B169C Offset: 0x21B169C VA: 0x21B169C
	private void TrySetupSeasonThemeLabelGradientColor(PeriodicRankingSeasonInfoDesc lwSeasonInfo) { }

	// RVA: 0x21B18F4 Offset: 0x21B18F4 VA: 0x21B18F4
	private void TrySetupSeasonThemeLabelBgTexture(PeriodicRankingSeasonInfoDesc lwSeasonInfo) { }

	// RVA: 0x21B1BB8 Offset: 0x21B1BB8 VA: 0x21B1BB8
	private void UpdateSeasonRankLabel() { }

	// RVA: 0x21B3464 Offset: 0x21B3464 VA: 0x21B3464 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x21B37F0 Offset: 0x21B37F0 VA: 0x21B37F0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x21B3898 Offset: 0x21B3898 VA: 0x21B3898
	private void OnLadderMatchLeaderboardBtnClick() { }

	// RVA: 0x21B3B28 Offset: 0x21B3B28 VA: 0x21B3B28
	private void SetData(NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x21B4000 Offset: 0x21B4000 VA: 0x21B4000
	private void SetNormalData(JAOINJHFCPM matchMode) { }

	// RVA: 0x21B4380 Offset: 0x21B4380 VA: 0x21B4380
	private void RefreshSeasonMiniInfoCtrlView() { }

	// RVA: 0x21B41B4 Offset: 0x21B41B4 VA: 0x21B41B4
	private void RefreshNormalMainPageView() { }

	// RVA: 0x21B58B4 Offset: 0x21B58B4 VA: 0x21B58B4
	private void RefreshRightBtnView() { }

	[IteratorStateMachine]
	// RVA: 0x21B5E9C Offset: 0x21B5E9C VA: 0x21B5E9C
	private IEnumerator ShowSeasonReplayGuide(JAOINJHFCPM matchMode) { }

	// RVA: 0x21B5F90 Offset: 0x21B5F90 VA: 0x21B5F90
	private void OnBtnJmpToLeaderboardClick() { }

	// RVA: 0x21B643C Offset: 0x21B643C VA: 0x21B643C
	public void OnBtnHistoryClick() { }

	// RVA: 0x21B6B28 Offset: 0x21B6B28 VA: 0x21B6B28
	private void OnBtnSeasonYearClick() { }

	// RVA: 0x21B6DC4 Offset: 0x21B6DC4 VA: 0x21B6DC4
	private void SendNextGuide() { }

	// RVA: 0x21B6E9C Offset: 0x21B6E9C VA: 0x21B6E9C
	private void OnBtnShareClick() { }

	// RVA: 0x21B70A0 Offset: 0x21B70A0 VA: 0x21B70A0
	private void OnBtnSeasonReplayClick() { }

	// RVA: 0x21B733C Offset: 0x21B733C VA: 0x21B733C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x21B7464 Offset: 0x21B7464 VA: 0x21B7464 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x21B5488 Offset: 0x21B5488 VA: 0x21B5488
	private void SetSeasonCdnBg() { }

	// RVA: 0x21B7674 Offset: 0x21B7674 VA: 0x21B7674
	private void RefreshCurrencyCount() { }

	// RVA: 0x21B776C Offset: 0x21B776C VA: 0x21B776C
	private void RefreshHistoryTips() { }

	// RVA: 0x21B784C Offset: 0x21B784C VA: 0x21B784C
	private void RefreshRankRewardRedPoint() { }

	// RVA: 0x21B7AB4 Offset: 0x21B7AB4 VA: 0x21B7AB4
	private void RefreshSeasonYearRedPoint() { }

	// RVA: 0x21B7DC0 Offset: 0x21B7DC0 VA: 0x21B7DC0
	private void RefeshRankExchangeMallRedPoint() { }

	// RVA: 0x21B8008 Offset: 0x21B8008 VA: 0x21B8008 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x21B50B4 Offset: 0x21B50B4 VA: 0x21B50B4
	private void ShowAvatarPreview() { }

	// RVA: 0x21B03D0 Offset: 0x21B03D0 VA: 0x21B03D0
	private void SetNewSeasonIconShowKey() { }

	// RVA: 0x21B01FC Offset: 0x21B01FC VA: 0x21B01FC
	private void SetSeasonYearBtnView() { }

	// RVA: 0x21B5DD8 Offset: 0x21B5DD8 VA: 0x21B5DD8
	private bool IsReachRankThreshold() { }

	// RVA: 0x21B57C8 Offset: 0x21B57C8 VA: 0x21B57C8
	private bool IsSeasonOpen() { }

	// RVA: 0x21B7580 Offset: 0x21B7580 VA: 0x21B7580
	private string GetCdnUrlSeasonBg() { }

	// RVA: 0x21B810C Offset: 0x21B810C VA: 0x21B810C
	private void OnViewAllBtnClicked() { }

	// RVA: 0x21B8584 Offset: 0x21B8584 VA: 0x21B8584
	public void ShowScreenShotComponent(bool value) { }

	// RVA: 0x21B9118 Offset: 0x21B9118 VA: 0x21B9118
	private void OnScreenshotStart() { }

	// RVA: 0x21B917C Offset: 0x21B917C VA: 0x21B917C
	private void OnScreenshotFinish() { }

	// RVA: 0x21B91E0 Offset: 0x21B91E0 VA: 0x21B91E0
	private void OnExchangMallBtnClick() { }

	// RVA: 0x21B94B4 Offset: 0x21B94B4 VA: 0x21B94B4
	private void OnExchangMallTokenClick() { }

	// RVA: 0x21B92E0 Offset: 0x21B92E0 VA: 0x21B92E0
	private void OnGotoMallExchangeLadderReward() { }

	// RVA: 0x21B95B4 Offset: 0x21B95B4 VA: 0x21B95B4
	private void OnClickSelectGameMode() { }

	// RVA: 0x21B4770 Offset: 0x21B4770 VA: 0x21B4770
	private void UpdatePreviewReward(JAOINJHFCPM matchMode) { }

	// RVA: 0x21B9A00 Offset: 0x21B9A00 VA: 0x21B9A00
	private void SetRewardEasyList(List<LadderLevelData> datas, int scrollIndex) { }

	// RVA: 0x21B9B3C Offset: 0x21B9B3C VA: 0x21B9B3C
	private void OnSelectBR() { }

	// RVA: 0x21B9C90 Offset: 0x21B9C90 VA: 0x21B9C90
	private void OnSelectCS() { }

	// RVA: 0x21B9DE4 Offset: 0x21B9DE4 VA: 0x21B9DE4
	private void OnSelectHippoCrisis() { }

	// RVA: 0x21B9F38 Offset: 0x21B9F38 VA: 0x21B9F38
	private void OnSelectPeakCSRank() { }

	// RVA: 0x21B8ED8 Offset: 0x21B8ED8 VA: 0x21B8ED8
	private void RefreshCSPeakLeaderboardBtn() { }

	// RVA: 0x21B3C74 Offset: 0x21B3C74 VA: 0x21B3C74
	private void HideCSPeakRewardView() { }

	// RVA: 0x21B446C Offset: 0x21B446C VA: 0x21B446C
	private void SetNextFirstRankRewardView(JAOINJHFCPM matchMode) { }

	// RVA: 0x21BA390 Offset: 0x21BA390 VA: 0x21BA390
	private void OnClickBooyahPass() { }

	// RVA: 0x21BA55C Offset: 0x21BA55C VA: 0x21BA55C
	private void OnSelectLW() { }

	// RVA: 0x21BA6C0 Offset: 0x21BA6C0 VA: 0x21BA6C0
	private void OnSelectGameMode(UiLaddermatchOnSelectGamemodeContext ctx) { }

	// RVA: 0x21BA730 Offset: 0x21BA730 VA: 0x21BA730 Slot: 119
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21BAACC Offset: 0x21BAACC VA: 0x21BAACC Slot: 120
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21B3294 Offset: 0x21B3294 VA: 0x21B3294
	private void RefreshSeasonEndCountDownView(ulong endTime, NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x21B3E00 Offset: 0x21B3E00 VA: 0x21B3E00
	private bool CheckIsSeasonSwitchState() { }

	// RVA: 0x21B2FC4 Offset: 0x21B2FC4 VA: 0x21B2FC4
	private void SetSeasonSwitchView(bool loadCtrl = true) { }

	// RVA: 0x21BAC50 Offset: 0x21BAC50 VA: 0x21BAC50
	public void .ctor() { }

	// RVA: 0x21BAD7C Offset: 0x21BAD7C VA: 0x21BAD7C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x21BB36C Offset: 0x21BB36C VA: 0x21BB36C
	private void <CreateCSPeakRankTab>b__47_0() { }

	[CompilerGenerated]
	// RVA: 0x21BB370 Offset: 0x21BB370 VA: 0x21BB370
	private void <CreateTopTap>b__48_0() { }

	[CompilerGenerated]
	// RVA: 0x21BB374 Offset: 0x21BB374 VA: 0x21BB374
	private void <CreateTopTap>b__48_1() { }

	[CompilerGenerated]
	// RVA: 0x21BB378 Offset: 0x21BB378 VA: 0x21BB378
	private void <CreateTopTap>b__48_2() { }

	[CompilerGenerated]
	// RVA: 0x21BB37C Offset: 0x21BB37C VA: 0x21BB37C
	private void <CreateTopTap>b__48_3() { }

	[CompilerGenerated]
	// RVA: 0x21BB380 Offset: 0x21BB380 VA: 0x21BB380
	private void <ShowNewBieLadderGuide>b__54_0() { }

	// RVA: 0x21BB384 Offset: 0x21BB384 VA: 0x21BB384
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21BB38C Offset: 0x21BB38C VA: 0x21BB38C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x21BB394 Offset: 0x21BB394 VA: 0x21BB394
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x21BB39C Offset: 0x21BB39C VA: 0x21BB39C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x21BB3A4 Offset: 0x21BB3A4 VA: 0x21BB3A4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21BB3AC Offset: 0x21BB3AC VA: 0x21BB3AC
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x21BB3B4 Offset: 0x21BB3B4 VA: 0x21BB3B4
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPageType // TypeDefIndex: 17295
{

	// Fields
	public int value__; // 0x0
	public const UILadderMatchNavigationController.EPageType Normal = 0;
	public const UILadderMatchNavigationController.EPageType SeasonSwitch = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RewardExhitbitEasyList : IEasyList // TypeDefIndex: 17296
{

	// Fields
	private UILadderMatchNavigationController levelRwardListController; // 0x10

	// Methods

	// RVA: 0x21B99CC Offset: 0x21B99CC VA: 0x21B99CC
	public void .ctor(UILadderMatchNavigationController levelRwardListController) { }

	// RVA: 0x21BB3BC Offset: 0x21BB3BC VA: 0x21BB3BC Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x21BB42C Offset: 0x21BB42C VA: 0x21BB42C Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17297
{

	// Fields
	public static readonly UILadderMatchNavigationController.<>c <>9; // 0x0
	public static Action <>9__47_1; // 0x8

	// Methods

	// RVA: 0x21BB514 Offset: 0x21BB514 VA: 0x21BB514
	private static void .cctor() { }

	// RVA: 0x21BB578 Offset: 0x21BB578 VA: 0x21BB578
	public void .ctor() { }

	// RVA: 0x21BB580 Offset: 0x21BB580 VA: 0x21BB580
	internal void <CreateCSPeakRankTab>b__47_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 17298
{

	// Fields
	public UILadderMatchNavigationController <>4__this; // 0x10
	public NDBAPALGBFN gameMode; // 0x18
	public JAOINJHFCPM matchMode; // 0x1C

	// Methods

	// RVA: 0x21BAC48 Offset: 0x21BAC48 VA: 0x21BAC48
	public void .ctor() { }

	// RVA: 0x21BB640 Offset: 0x21BB640 VA: 0x21BB640
	internal void <RefreshSeasonEndCountDownView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 17299
{

	// Fields
	public JAOINJHFCPM matchMode; // 0x10

	// Methods

	// RVA: 0x21B0EB4 Offset: 0x21B0EB4 VA: 0x21B0EB4
	public void .ctor() { }

	// RVA: 0x21BB664 Offset: 0x21BB664 VA: 0x21BB664
	internal bool <SelectTopTabByMatchMode>b__0(StandardTopTabItemViewData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDelay>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17300
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILadderMatchNavigationController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x21B1150 Offset: 0x21B1150 VA: 0x21B1150
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x21BB6F4 Offset: 0x21BB6F4 VA: 0x21BB6F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21BB6F8 Offset: 0x21BB6F8 VA: 0x21BB6F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21BBA74 Offset: 0x21BBA74 VA: 0x21BBA74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21BBA7C Offset: 0x21BBA7C VA: 0x21BBA7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21BBABC Offset: 0x21BBABC VA: 0x21BBABC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSeasonReplayGuide>d__67 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17301
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public JAOINJHFCPM matchMode; // 0x20
	public UILadderMatchNavigationController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x21B5F64 Offset: 0x21B5F64 VA: 0x21B5F64
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x21BBAC4 Offset: 0x21BBAC4 VA: 0x21BBAC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x21BBAC8 Offset: 0x21BBAC8 VA: 0x21BBAC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x21BBE10 Offset: 0x21BBE10 VA: 0x21BBE10 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x21BBE18 Offset: 0x21BBE18 VA: 0x21BBE18 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x21BBE58 Offset: 0x21BBE58 VA: 0x21BBE58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
