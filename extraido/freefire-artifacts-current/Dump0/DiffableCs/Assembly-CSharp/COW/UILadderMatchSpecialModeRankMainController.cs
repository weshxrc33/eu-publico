// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchSpecialModeRankMainController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17339
{

	// Fields
	private UILadderMatchSpecialModeRankMainView m_View; // 0xB0
	private UILadderMatchSeasonMiniInfoController m_SeasonMiniInfoCtrl; // 0xB8
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0xC0
	private UIModelHippoCrisisLadderMatch m_ModelLadderHippoCrisis; // 0xC8
	private UILadderMatchSpecialModeRankMainController.RewardExhitbitEasyList m_RewardEasyList; // 0xD0
	private UITipsNormalController m_RankRewardTipsCtrl; // 0xD8
	private JAOINJHFCPM m_CurrentMatchMode; // 0xE0
	private Action<UIWidget> m_OnRequestShowPreview; // 0xE8
	private Action m_OnRequestHidePreview; // 0xF0

	// Properties
	public EShareLadderIconType ShareLadderIconType { get; }
	public UIWidget PreviewWidget { get; }

	// Methods

	// RVA: 0x21F3300 Offset: 0x21F3300 VA: 0x21F3300
	public static ResourceID GetResourceID() { }

	// RVA: 0x21F33B4 Offset: 0x21F33B4 VA: 0x21F33B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21F38A0 Offset: 0x21F38A0 VA: 0x21F38A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21F39E0 Offset: 0x21F39E0 VA: 0x21F39E0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x21F3748 Offset: 0x21F3748 VA: 0x21F3748
	private void InitChildControllers() { }

	// RVA: 0x21F3B98 Offset: 0x21F3B98 VA: 0x21F3B98
	public EShareLadderIconType get_ShareLadderIconType() { }

	// RVA: 0x21F3C00 Offset: 0x21F3C00 VA: 0x21F3C00
	public UIWidget get_PreviewWidget() { }

	// RVA: 0x21F3C68 Offset: 0x21F3C68 VA: 0x21F3C68
	public void SetPreviewCallbacks(Action<UIWidget> onRequestShowPreview, Action onRequestHidePreview) { }

	// RVA: 0x21F3CFC Offset: 0x21F3CFC VA: 0x21F3CFC
	public void SetSeasonEndCountDownCallback(Action<NDBAPALGBFN, JAOINJHFCPM> onFinished) { }

	// RVA: 0x21F3D60 Offset: 0x21F3D60 VA: 0x21F3D60
	public void SetViewData(JAOINJHFCPM matchMode) { }

	// RVA: 0x21F3F08 Offset: 0x21F3F08 VA: 0x21F3F08
	public void RefreshSeasonHeader() { }

	// RVA: 0x21F4E54 Offset: 0x21F4E54 VA: 0x21F4E54
	public void RefreshToggleRank() { }

	// RVA: 0x21F4EBC Offset: 0x21F4EBC VA: 0x21F4EBC
	public void RefreshToggleAndStartBtnView(bool hideToggleButton) { }

	// RVA: 0x21F4F30 Offset: 0x21F4F30 VA: 0x21F4F30
	public void RefreshCurPage() { }

	// RVA: 0x21F4FA0 Offset: 0x21F4FA0 VA: 0x21F4FA0
	public void RefreshMainPageView() { }

	// RVA: 0x21F5000 Offset: 0x21F5000 VA: 0x21F5000
	public void ShowLadderRankGuide() { }

	// RVA: 0x21F5068 Offset: 0x21F5068 VA: 0x21F5068
	public void ShowSeasonHeaderScreenshotState(bool value) { }

	// RVA: 0x21F52DC Offset: 0x21F52DC VA: 0x21F52DC
	public void CancelSeasonEndCountDown() { }

	// RVA: 0x21F5338 Offset: 0x21F5338 VA: 0x21F5338 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x21F5428 Offset: 0x21F5428 VA: 0x21F5428 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x21F471C Offset: 0x21F471C VA: 0x21F471C
	private void RefreshRewardView() { }

	// RVA: 0x21F565C Offset: 0x21F565C VA: 0x21F565C
	private void RefreshRankRewardRedPoint() { }

	// RVA: 0x21F54AC Offset: 0x21F54AC VA: 0x21F54AC
	private bool IsReachRankThreshold() { }

	// RVA: 0x21F43D0 Offset: 0x21F43D0 VA: 0x21F43D0
	private void RefreshHippoCrisisSeasonHeader() { }

	// RVA: 0x21F5250 Offset: 0x21F5250 VA: 0x21F5250
	private bool IsSeasonOpen() { }

	// RVA: 0x21F58FC Offset: 0x21F58FC VA: 0x21F58FC
	private void OnViewAllBtnClicked() { }

	// RVA: 0x21F5BE4 Offset: 0x21F5BE4 VA: 0x21F5BE4
	private void OnClickBooyahPass() { }

	// RVA: 0x21F5530 Offset: 0x21F5530 VA: 0x21F5530
	private void UpdatePreviewReward() { }

	// RVA: 0x21F5FF0 Offset: 0x21F5FF0 VA: 0x21F5FF0
	private void UpdatePeriodicPreviewReward() { }

	// RVA: 0x21F5D98 Offset: 0x21F5D98 VA: 0x21F5D98
	private void UpdateHippoCrisisPreviewReward() { }

	// RVA: 0x21F64F4 Offset: 0x21F64F4 VA: 0x21F64F4
	private void SetRewardEasyList(List<LadderLevelData> datas, int scrollIndex) { }

	// RVA: 0x21F3B04 Offset: 0x21F3B04 VA: 0x21F3B04
	private void NotifyShowPreview() { }

	// RVA: 0x21F3964 Offset: 0x21F3964 VA: 0x21F3964
	private void NotifyHidePreview() { }

	// RVA: 0x21F4924 Offset: 0x21F4924 VA: 0x21F4924
	private void TrySetupSeasonThemeLabelGradientColor(PeriodicRankingSeasonInfoDesc seasonInfo) { }

	// RVA: 0x21F4B90 Offset: 0x21F4B90 VA: 0x21F4B90
	private void TrySetupSeasonThemeLabelBgTexture(PeriodicRankingSeasonInfoDesc seasonInfo) { }

	// RVA: 0x21F6630 Offset: 0x21F6630 VA: 0x21F6630 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21F66BC Offset: 0x21F66BC VA: 0x21F66BC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21F67BC Offset: 0x21F67BC VA: 0x21F67BC
	public void .ctor() { }

	// RVA: 0x21F6844 Offset: 0x21F6844 VA: 0x21F6844
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21F684C Offset: 0x21F684C VA: 0x21F684C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x21F6854 Offset: 0x21F6854 VA: 0x21F6854
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x21F685C Offset: 0x21F685C VA: 0x21F685C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21F6864 Offset: 0x21F6864 VA: 0x21F6864
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RewardExhitbitEasyList : IEasyList // TypeDefIndex: 17337
{

	// Fields
	private readonly UILadderMatchSpecialModeRankMainController m_Controller; // 0x10

	// Methods

	// RVA: 0x21F5D64 Offset: 0x21F5D64 VA: 0x21F5D64
	public void .ctor(UILadderMatchSpecialModeRankMainController controller) { }

	// RVA: 0x21F686C Offset: 0x21F686C VA: 0x21F686C Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x21F68DC Offset: 0x21F68DC VA: 0x21F68DC Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17338
{

	// Fields
	public static readonly UILadderMatchSpecialModeRankMainController.<>c <>9; // 0x0
	public static Predicate<LadderLevelData> <>9__40_0; // 0x8

	// Methods

	// RVA: 0x21F69C4 Offset: 0x21F69C4 VA: 0x21F69C4
	private static void .cctor() { }

	// RVA: 0x21F6A28 Offset: 0x21F6A28 VA: 0x21F6A28
	public void .ctor() { }

	// RVA: 0x21F6A30 Offset: 0x21F6A30 VA: 0x21F6A30
	internal bool <UpdatePeriodicPreviewReward>b__40_0(LadderLevelData item) { }
}
