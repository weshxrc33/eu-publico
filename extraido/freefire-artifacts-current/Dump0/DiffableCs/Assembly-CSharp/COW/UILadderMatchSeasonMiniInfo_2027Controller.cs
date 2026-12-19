// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILadderMatchSeasonMiniInfo_2027Controller : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17333
{

	// Fields
	private JAOINJHFCPM m_ChooseLadderMatchType; // 0xAC
	private UILadderMatchSeasonMiniInfo_2027View m_View; // 0xB0
	private GameObject[] m_CSStarArray; // 0xB8
	private GameObject[] m_CSBlackStarArray; // 0xC0
	private GameObject[] m_BRStarArray; // 0xC8
	private Color32 m_LowPointColor; // 0xD0
	private Color32 m_HighPointColor; // 0xD4
	private bool m_hideToggleButton; // 0xD8
	private bool m_showToggle; // 0xD9
	private bool m_IsTakePhotoMode; // 0xDA
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xE0
	private UIModelLadderMatch m_ModelLadderBR; // 0xE8
	private UIModelInventory m_ModelInventory; // 0xF0
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xF8
	private UIModelWeaponPower m_ModelWeaponPower; // 0x100
	private const string BRLADDERMATCHSEASONTIPS = "BRLADDERMATCHSEASONTIPS_";
	private const string CSLADDERMATCHSEASONTIPS = "CSLADDERMATCHSEASONTIPS_";
	private RankCard m_SelectedRankCard; // 0x108
	private string m_RankCardContent; // 0x110
	private string m_RankCardTitle; // 0x118
	private EShareLadderIconType m_ShareLadderIconType; // 0x120
	private List<Item> m_RankCardTipItemList; // 0x128
	private string m_ProtectPointsTipStr; // 0x130
	private UIProtectionPointCircleController m_ProtectionPointCircleController; // 0x138
	private ResourceID m_BRRankIconUIFXRes; // 0x140
	private GameObject m_BRRankIconUIFX; // 0x148
	private ResourceID m_CSRankIconUIFXRes; // 0x150
	private GameObject m_CSRankIconUIFX; // 0x158
	private UILeaderBoardTitleIconController m_TitleIconCtrl; // 0x160
	private string m_TitleRegion; // 0x168
	private string m_TitleName; // 0x170
	private Action<NDBAPALGBFN, JAOINJHFCPM> m_OnSeasonEndCountDownFinished; // 0x178
	private string m_ToggleRankKey; // 0x180
	private uint m_HideToggleRankLabelDelayId; // 0x188
	private const float ToggleRankLabelShowDuration = 5;

	// Properties
	public EShareLadderIconType ShareLadderIconType { get; }

	// Methods

	// RVA: 0x21E6258 Offset: 0x21E6258 VA: 0x21E6258
	public EShareLadderIconType get_ShareLadderIconType() { }

	// RVA: 0x21E62B8 Offset: 0x21E62B8 VA: 0x21E62B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x21E636C Offset: 0x21E636C VA: 0x21E636C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21E7274 Offset: 0x21E7274 VA: 0x21E7274 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21E73D0 Offset: 0x21E73D0 VA: 0x21E73D0
	private void ReleaseRankIconUIFX(ref ResourceID uifxRes, ref GameObject uifx) { }

	// RVA: 0x21E757C Offset: 0x21E757C VA: 0x21E757C
	private void RefreshRankIconUIFX(ResourceID uifxRes, Transform container, ref ResourceID curUIFXRes, ref GameObject curUIFX) { }

	// RVA: 0x21E79B8 Offset: 0x21E79B8 VA: 0x21E79B8
	private void OnTweenFinish() { }

	// RVA: 0x21E7A98 Offset: 0x21E7A98 VA: 0x21E7A98
	public void SetViewData(JAOINJHFCPM ladderMatchType) { }

	// RVA: 0x21E90B0 Offset: 0x21E90B0 VA: 0x21E90B0
	public void SetTakePhotoMode(bool enabled) { }

	// RVA: 0x21E94E0 Offset: 0x21E94E0 VA: 0x21E94E0
	public void ShowLadderRankGuide() { }

	// RVA: 0x21E96E4 Offset: 0x21E96E4 VA: 0x21E96E4
	private void ShowLadderStartGameGuide() { }

	// RVA: 0x21E7114 Offset: 0x21E7114 VA: 0x21E7114
	private void SetWeaponPowerIconVisible(bool isVisible) { }

	// RVA: 0x21E8A6C Offset: 0x21E8A6C VA: 0x21E8A6C
	private void UpdateWeaponPowerIconController() { }

	// RVA: 0x21E9870 Offset: 0x21E9870 VA: 0x21E9870
	private void OnTitleIconClick() { }

	// RVA: 0x21E99A0 Offset: 0x21E99A0 VA: 0x21E99A0
	private void RefreshCSData(object[] data) { }

	// RVA: 0x21EA4E4 Offset: 0x21EA4E4 VA: 0x21EA4E4
	private void RefreshProtectPointIcon(uint rank, uint protectPoint, uint gamemode) { }

	// RVA: 0x21EA0A0 Offset: 0x21EA0A0 VA: 0x21EA0A0
	private void RefreshCSRankIconView(CSLadderRankInfo rankInfo) { }

	// RVA: 0x21EB6AC Offset: 0x21EB6AC VA: 0x21EB6AC
	private void TryRefreshCSCrossModeView() { }

	// RVA: 0x21EA6A0 Offset: 0x21EA6A0 VA: 0x21EA6A0
	private void RefreshCSAboveHeroicRank(CSLadderRankInfo userRankInfo) { }

	// RVA: 0x21EA70C Offset: 0x21EA70C VA: 0x21EA70C
	private void RefreshCSUnderHeroicRank(CSLadderRankInfo userRankInfo, CSRankData ldata) { }

	// RVA: 0x21EB708 Offset: 0x21EB708 VA: 0x21EB708
	private void RefreshMaxRankTxt(CSLadderRankInfo userRankInfo) { }

	// RVA: 0x21E9D3C Offset: 0x21E9D3C VA: 0x21E9D3C
	private void RefreshCSMasterTips(bool isSeasonClosed, uint rankStage) { }

	// RVA: 0x21EB824 Offset: 0x21EB824 VA: 0x21EB824
	private void RefreshBRData(bool playAni = true) { }

	// RVA: 0x21EBD64 Offset: 0x21EBD64 VA: 0x21EBD64
	private void RefreshBRSeasonOpeningView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21EBE30 Offset: 0x21EBE30 VA: 0x21EBE30
	private void RefreshBRSeasonClosedView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21EBFD4 Offset: 0x21EBFD4 VA: 0x21EBFD4
	private void RefreshBRSeasonOpeningRankIconView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21EC5E8 Offset: 0x21EC5E8 VA: 0x21EC5E8
	private void SetCurBRRankIconView() { }

	// RVA: 0x21EC9EC Offset: 0x21EC9EC VA: 0x21EC9EC
	private void RefreshBRStarView(int rank, int rankScore, bool isReachPeakRank) { }

	// RVA: 0x21ECDCC Offset: 0x21ECDCC VA: 0x21ECDCC
	private void TryRefreshBRCrossModeView() { }

	// RVA: 0x21EC140 Offset: 0x21EC140 VA: 0x21EC140
	private void RefreshBRSeasonOpeningScoreAndStarView(bool isReachPeakRank, LadderLevelData curLadderData) { }

	// RVA: 0x21EBA04 Offset: 0x21EBA04 VA: 0x21EBA04
	private void RefreshBRMasterTips(bool isSeasonClosed, LadderLevelData curLadderData) { }

	// RVA: 0x21ECE28 Offset: 0x21ECE28 VA: 0x21ECE28
	private void ResetScoreView() { }

	// RVA: 0x21E88B0 Offset: 0x21E88B0 VA: 0x21E88B0
	private void SetFlagBG() { }

	// RVA: 0x21E895C Offset: 0x21E895C VA: 0x21E895C
	private void SetScoreIcon() { }

	// RVA: 0x21ECF0C Offset: 0x21ECF0C VA: 0x21ECF0C
	public void SetSeasonEndCountDownCallback(Action<NDBAPALGBFN, JAOINJHFCPM> onFinished) { }

	// RVA: 0x21ECF7C Offset: 0x21ECF7C VA: 0x21ECF7C
	public void CancelSeasonEndCountDown() { }

	// RVA: 0x21EADE4 Offset: 0x21EADE4 VA: 0x21EADE4
	public void RefreshSeasonHeader() { }

	// RVA: 0x21ED1BC Offset: 0x21ED1BC VA: 0x21ED1BC
	public void ShowSeasonHeaderScreenshotState(bool value) { }

	// RVA: 0x21ECFEC Offset: 0x21ECFEC VA: 0x21ECFEC
	private void RefreshSeasonEndCountDownView(ulong endTime, NDBAPALGBFN gameMode, JAOINJHFCPM matchMode) { }

	// RVA: 0x21EAB5C Offset: 0x21EAB5C VA: 0x21EAB5C
	private void RefreshStartBtnView(bool isSeasonClosed) { }

	// RVA: 0x21E7D24 Offset: 0x21E7D24 VA: 0x21E7D24
	public void RefreshRankCardState() { }

	// RVA: 0x21ED448 Offset: 0x21ED448 VA: 0x21ED448
	private void SetRankCardContent() { }

	// RVA: 0x21EDD14 Offset: 0x21EDD14 VA: 0x21EDD14
	private void OnRankCardSelectedChange(int reSelectCardId) { }

	// RVA: 0x21EDF9C Offset: 0x21EDF9C VA: 0x21EDF9C
	private void OnRankCardTipsButtonClick() { }

	// RVA: 0x21EE264 Offset: 0x21EE264 VA: 0x21EE264
	private void OnQuickStartBtn() { }

	// RVA: 0x21EE820 Offset: 0x21EE820 VA: 0x21EE820
	private void OnBtnClickProtectTip() { }

	// RVA: 0x21EE94C Offset: 0x21EE94C VA: 0x21EE94C
	private void OnBRRuleButtonClick() { }

	// RVA: 0x21EEC00 Offset: 0x21EEC00 VA: 0x21EEC00
	private void OnCSRuleButtonClick() { }

	// RVA: 0x21EEEAC Offset: 0x21EEEAC VA: 0x21EEEAC
	private void OnBtnClickCSPoint() { }

	// RVA: 0x21EEF80 Offset: 0x21EEF80 VA: 0x21EEF80
	private void OnPhotoBtnClick() { }

	// RVA: 0x21EF124 Offset: 0x21EF124 VA: 0x21EF124 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x21EF3A8 Offset: 0x21EF3A8 VA: 0x21EF3A8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x21EF4D0 Offset: 0x21EF4D0 VA: 0x21EF4D0
	public void RefreshCurPage() { }

	// RVA: 0x21ED2F4 Offset: 0x21ED2F4 VA: 0x21ED2F4
	public void RefreshToggleAndStartBtnView(bool hideToggleButton) { }

	// RVA: 0x21EF598 Offset: 0x21EF598 VA: 0x21EF598
	public void RefreshToggleRankGroup() { }

	// RVA: 0x21EACC0 Offset: 0x21EACC0 VA: 0x21EACC0
	private void RefreshToggleView(bool isSeasonClosed) { }

	// RVA: 0x21EF6B4 Offset: 0x21EF6B4 VA: 0x21EF6B4
	private void OnToggleRankClick() { }

	// RVA: 0x21EF808 Offset: 0x21EF808 VA: 0x21EF808
	public void RefreshToggleRank() { }

	// RVA: 0x21EF8E4 Offset: 0x21EF8E4 VA: 0x21EF8E4
	private void ShowToggleRankLabelForSeconds() { }

	// RVA: 0x21E7368 Offset: 0x21E7368 VA: 0x21E7368
	private void InterruptToggleRankLabel() { }

	// RVA: 0x21EFB10 Offset: 0x21EFB10 VA: 0x21EFB10
	private void HideToggleRankLabel() { }

	// RVA: 0x21EFA54 Offset: 0x21EFA54 VA: 0x21EFA54
	private void CancelHideToggleRankLabel() { }

	// RVA: 0x21EB4BC Offset: 0x21EB4BC VA: 0x21EB4BC
	public void DelayRefreshTableUI() { }

	// RVA: 0x21E911C Offset: 0x21E911C VA: 0x21E911C
	private void InitTakePhotoModeView() { }

	// RVA: 0x21EFC54 Offset: 0x21EFC54 VA: 0x21EFC54 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21F00D8 Offset: 0x21F00D8 VA: 0x21F00D8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21F01F4 Offset: 0x21F01F4 VA: 0x21F01F4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21F02F0 Offset: 0x21F02F0 VA: 0x21F02F0
	private void <OnUIInit>b__38_0() { }

	[CompilerGenerated]
	// RVA: 0x21F031C Offset: 0x21F031C VA: 0x21F031C
	private void <ShowLadderRankGuide>b__45_0() { }

	// RVA: 0x21F0320 Offset: 0x21F0320 VA: 0x21F0320
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21F0328 Offset: 0x21F0328 VA: 0x21F0328
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x21F0330 Offset: 0x21F0330 VA: 0x21F0330
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21F0338 Offset: 0x21F0338 VA: 0x21F0338
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 17332
{

	// Fields
	public UILadderMatchSeasonMiniInfo_2027Controller <>4__this; // 0x10
	public NDBAPALGBFN gameMode; // 0x18
	public JAOINJHFCPM matchMode; // 0x1C

	// Methods

	// RVA: 0x21ED2EC Offset: 0x21ED2EC VA: 0x21ED2EC
	public void .ctor() { }

	// RVA: 0x21F0340 Offset: 0x21F0340 VA: 0x21F0340
	internal void <RefreshSeasonEndCountDownView>b__0() { }
}
